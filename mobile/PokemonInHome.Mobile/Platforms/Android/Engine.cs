using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using Android.Views;
using Android.Webkit;
using Android.Widget;
using AWebView = Android.Webkit.WebView;

namespace PokemonInHome.Phone;

/// <summary>
/// The music, the sounds and the cards of the browser game, in a web view that nobody sees, except on a trip to another region. The script is Resources/Raw/phone.js, made by `pnpm phone`.
/// It only gets the files of the app and the pictures of Pokémon, never another page.
/// </summary>
public sealed class Engine(SpriteFiles sprites)
{
    private const string Home = "https://game.local/";
    private const string Page = """
        <!doctype html><style>
        @font-face { font-family: 'Press Start 2P'; src: url('/PressStart2P.ttf'); }
        @font-face { font-family: 'DotGothic16'; src: url('/DotGothic16.ttf'); }
        body { margin: 0; overflow: hidden; }
        .trip { position: fixed; inset: 0; background: #0b0a12; }
        .trip canvas { display: block; width: 100%; height: 100%; image-rendering: pixelated; }
        .trip p { position: absolute; left: 50%; bottom: 72px; translate: -50% 0; margin: 0; padding: 8px 18px 10px; background: #f7faf2; color: #14281f; font: 16px/1.4 'DotGothic16'; text-align: center; white-space: nowrap; }
        .trip b { display: block; font: 14px/2 'Press Start 2P'; }
        </style><body><script src="/phone.js"></script>
        """;

    private readonly Dictionary<string, Task<byte[]?>> _faces = [];
    private TaskCompletionSource<AWebView>? _web;
    private string _tune = "{}";
    private string _place = "";

    /// <summary>The player is on the way to another region.</summary>
    public bool IsAway { get; private set; }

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

    /// <summary>On a trip only the boat or the plane makes a sound.</summary>
    public void Sound(string effect)
    {
        if (!IsAway) Do($"phone.sound('{effect}')");
    }

    /// <summary>The boat or the plane to another region, on the whole screen, until it arrives or the player taps.</summary>
    /// <param name="hidden">What the app does while nobody sees it.</param>
    public async Task TripAsync(string region, int trainerId, JsonElement? look, Func<Task> hidden)
    {
        IsAway = true;
        try
        {
            Grow(ViewGroup.LayoutParams.MatchParent);
            await AskSoonAsync($"phone.trip('{region}',\"{JsonEncodedText.Encode(TrainerOf(trainerId, look))}\")");
            await WhileAsync("opens");
            await hidden();
            await WhileAsync("covers");
        }
        finally
        {
            Grow(1);
            IsAway = false;
        }
    }

    private async Task WhileAsync(string stage)
    {
        for (var i = 0; i < 60 && await AskSoonAsync("phone.stage()") == $"\"{stage}\""; i++) await Task.Delay(100);
    }

    /// <summary>Null when the page does not answer. It opens together with the app.</summary>
    private async Task<string?> AskSoonAsync(string script)
    {
        try
        {
            return await AskAsync(script).WaitAsync(TimeSpan.FromSeconds(4));
        }
        catch (TimeoutException)
        {
            return null;
        }
    }

    private void Grow(int size)
    {
        if (_web is not { Task.IsCompletedSuccessfully: true } known) return;
        known.Task.Result.LayoutParameters = new FrameLayout.LayoutParams(size, size);
        known.Task.Result.BringToFront();
    }

    private static string TrainerOf(int trainerId, JsonElement? look) => $$"""{"trainerId":{{trainerId.ToString(CultureInfo.InvariantCulture)}},"look":{{look?.GetRawText() ?? "null"}}}""";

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

    /// <summary>What a trainer can wear. The list is the one of the browser game.</summary>
    public async Task<Wardrobe> WardrobeAsync(int trainerId, JsonElement? look) => await TellAsync($"phone.wardrobe(\"{JsonEncodedText.Encode(TrainerOf(trainerId, look))}\")", GameJson.Default.Wardrobe);

    public Task<Dictionary<string, int>> RandomLookAsync() => TellAsync("phone.randomLook()", GameJson.Default.DictionaryStringInt32);

    /// <summary>The trainer walks: 8 pictures side by side.</summary>
    public Task<byte[]?> MirrorAsync(Dictionary<string, int> look, string facing) => DrawAsync("mirror", $"{{\"look\":{TextOf(look)},\"facing\":\"{facing}\"}}");

    public Task<byte[]?> ChoiceAsync(Dictionary<string, int> look, string part, int at) => DrawAsync("choice", string.Create(CultureInfo.InvariantCulture, $"{{\"look\":{TextOf(look)},\"part\":\"{part}\",\"at\":{at}}}"));

    private static string TextOf(Dictionary<string, int> look) => JsonSerializer.Serialize(look, GameJson.Default.DictionaryStringInt32);

    private async Task<T> TellAsync<T>(string script, JsonTypeInfo<T> type) where T : class =>
        await AskSoonAsync(script) is { } text && JsonSerializer.Deserialize(text, type) is { } answer ? answer : throw new ApiException(0, "", "The mirror is not ready. Go back and try it again");

    /// <summary>The face of a trainer, for any picture on a screen.</summary>
    public ImageSource Face(int trainerId, JsonElement? look)
    {
        var text = TrainerOf(trainerId, look);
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
