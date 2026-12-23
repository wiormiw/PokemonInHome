using System.Globalization;
using System.Text;
using System.Text.Json;
using Android.Views;
using Android.Webkit;
using AWebView = Android.Webkit.WebView;

namespace PokemonInHome.Phone;

/// <summary>
/// The music, the sounds and the cards of the browser game, in a web view that nobody sees. The script is Resources/Raw/phone.js, made by `pnpm phone`.
/// It only gets the files of the app and the pictures of Pokémon, never another page.
/// </summary>
public sealed class Engine(SpriteFiles sprites)
{
    private const string Home = "https://game.local/";
    private const string Page = """
        <!doctype html><style>
        @font-face { font-family: 'Press Start 2P'; src: url('/PressStart2P.ttf'); }
        @font-face { font-family: 'DotGothic16'; src: url('/DotGothic16.ttf'); }
        </style><script src="/phone.js"></script>
        """;

    private readonly Dictionary<string, Task<byte[]?>> _faces = [];
    private TaskCompletionSource<AWebView>? _web;
    private string _tune = "{}";
    private string _place = "";

    public int Music { get; private set; } = Preferences.Get("music", 70);

    public int Effects { get; private set; } = Preferences.Get("effects", 70);

    /// <summary>From 0 to 100, the same as in the browser.</summary>
    public void SetVolume(int music, int effects)
    {
        (Music, Effects) = (music, effects);
        Preferences.Set("music", music);
        Preferences.Set("effects", effects);
        Do($"phone.set({Volume})");
    }

    private string Volume => string.Create(CultureInfo.InvariantCulture, $"{{music:{Music},effects:{Effects},isMuted:false}}");

    /// <summary>The app is on the screen.</summary>
    public void Play()
    {
        _ = OpenAsync();
        Do($"phone.at({_tune});phone.play({Volume})");
    }

    public void Stop() => Do("phone.stop()");

    public void Sound(string effect) => Do($"phone.sound('{effect}')");

    /// <summary>The song of a place, or of a legend that is near. It stays until something more important happens.</summary>
    /// <param name="isNow">False: after the song that plays now.</param>
    public void AtPlace(string place, bool isOmen = false, bool isNow = true)
    {
        _place = $"place:'{place}'{(isOmen ? ",isOmen:true" : "")}";
        if (isNow) Tune(_place);
    }

    public void AtPlaceAgain() => Tune(_place);

    public void Bump() => Tune($"{_place},isBumping:true");

    public void Caught() => Tune($"{_place},isCaught:true");

    public void Battle() => Tune("isInBattle:true");

    public void Meet(Species species, bool isShiny) =>
        Tune(string.Create(CultureInfo.InvariantCulture, $"{_place},foe:{{captureRate:{species.CaptureRate},isLegend:{(species.Place is null ? "true" : "false")},isShiny:{(isShiny ? "true" : "false")}}}"));

    private void Tune(string moment) => Do($"phone.at({_tune = $"{{{moment.TrimStart(',')}}}"})");

    public Task<byte[]?> CardAsync(string card) => DrawAsync("card", card);

    public Task<byte[]?> TrainerCardAsync(string trainer) => DrawAsync("trainer", trainer);

    /// <summary>The face of a trainer, for any picture on a screen.</summary>
    public ImageSource Face(int trainerId, JsonElement? look)
    {
        var text = $$"""{"trainerId":{{trainerId.ToString(CultureInfo.InvariantCulture)}},"look":{{look?.GetRawText() ?? "null"}}}""";
        return new StreamImageSource
        {
            Stream = async _ =>
            {
                var face = await MainThread.InvokeOnMainThreadAsync(async () =>
                {
                    if (!_faces.TryGetValue(text, out var known) || (known.IsCompleted && known.Result is null)) _faces[text] = known = DrawAsync("face", text);
                    return await known;
                });
                return face is null ? Stream.Null : new MemoryStream(face);
            },
        };
    }

    /// <summary>Null when it did not work.</summary>
    private async Task<byte[]?> DrawAsync(string what, string text)
    {
        try
        {
            return await DrawnAsync(what, text).WaitAsync(TimeSpan.FromSeconds(20));
        }
        catch (TimeoutException)
        {
            return null;
        }
    }

    private async Task<byte[]?> DrawnAsync(string what, string text)
    {
        // As text, and not as code: it comes from a server.
        var id = await AskAsync($"phone.{what}(\"{JsonEncodedText.Encode(text)}\")");
        while (id is not (null or "null"))
        {
            await Task.Delay(50);
            if (await AskAsync($"phone.take({id})") is not { } answer || answer == "null") continue;
            var picture = JsonSerializer.Deserialize(answer, GameJson.Default.String)!;
            var start = picture.IndexOf(',', StringComparison.Ordinal);
            return start < 0 ? null : Convert.FromBase64String(picture[(start + 1)..]);
        }
        return null;
    }

    private void Do(string script) => _ = MainThread.InvokeOnMainThreadAsync(() => AskAsync(script));

    private async Task<string?> AskAsync(string script)
    {
        if (_web is null) return null;
        var web = await _web.Task;
        var answer = new Answer();
        web.EvaluateJavascript(script, answer);
        return await answer.Text;
    }

    /// <summary>A web view only plays while it is in a window. After Back, Android makes a new window.</summary>
    private async Task OpenAsync()
    {
        if (Platform.CurrentActivity?.Window?.DecorView is not ViewGroup window) return;
        if (_web is null)
        {
            _web = new TaskCompletionSource<AWebView>();
            var fresh = new AWebView(Android.App.Application.Context);
            fresh.Settings.JavaScriptEnabled = true;
            fresh.Settings.MediaPlaybackRequiresUserGesture = false;
            fresh.Settings.AllowFileAccess = false;
            fresh.Settings.AllowContentAccess = false;
            fresh.ImportantForAccessibility = ImportantForAccessibility.NoHideDescendants;
            fresh.SetBackgroundColor(Android.Graphics.Color.Transparent);
            fresh.SetWebViewClient(new Door(this));
            window.AddView(fresh, new ViewGroup.LayoutParams(1, 1));
            fresh.LoadUrl(Home);
            return;
        }
        var web = await _web.Task;
        if (web.Parent == window) return;
        (web.Parent as ViewGroup)?.RemoveView(web);
        window.AddView(web, new ViewGroup.LayoutParams(1, 1));
    }

    private sealed class Answer : Java.Lang.Object, IValueCallback
    {
        private readonly TaskCompletionSource<string?> _text = new();

        public Task<string?> Text => _text.Task;

        public void OnReceiveValue(Java.Lang.Object? value) => _text.TrySetResult(value?.ToString());
    }

    private sealed class Door(Engine engine) : WebViewClient
    {
        /// <summary>Not on the thread of the screen, so it can wait for a picture.</summary>
        public override WebResourceResponse? ShouldInterceptRequest(AWebView? view, IWebResourceRequest? request)
        {
            var path = request?.Url?.Path ?? "";
            const string pictures = "/api/sprites/";
            if (path.StartsWith(pictures, StringComparison.Ordinal))
                return engine.ReadSprite(path[pictures.Length..]) is { } bytes ? new("image/png", null, new MemoryStream(bytes)) : Nothing();
            if (path == "/") return new("text/html", "utf-8", new MemoryStream(Encoding.UTF8.GetBytes(Page)));
            return path is "/phone.js" or "/PressStart2P.ttf" or "/DotGothic16.ttf"
                ? new(path == "/phone.js" ? "text/javascript" : "font/ttf", "utf-8", Android.App.Application.Context.Assets!.Open(path[1..]))
                : Nothing();
        }

        public override bool ShouldOverrideUrlLoading(AWebView? view, IWebResourceRequest? request) => true;

        public override void OnPageFinished(AWebView? view, string? url) => engine._web?.TrySetResult(view!);

        /// <summary>Android took its memory back. Without this answer the whole app would stop.</summary>
        public override bool OnRenderProcessGone(AWebView? view, RenderProcessGoneDetail? detail)
        {
            engine._web = null;
            (view?.Parent as ViewGroup)?.RemoveView(view);
            view?.Destroy();
            return true;
        }

        private static WebResourceResponse Nothing() => new("text/plain", "utf-8", 404, "Not found", new Dictionary<string, string>(), new MemoryStream());
    }

    private byte[]? ReadSprite(string name) => sprites.ReadAsync(name).GetAwaiter().GetResult();
}
