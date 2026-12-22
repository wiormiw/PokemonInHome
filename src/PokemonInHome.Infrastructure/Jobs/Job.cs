namespace PokemonInHome.Infrastructure.Jobs;

/// <summary>
/// Work that repeats in the background. A failed round never stops the app or the job: it is logged, and the next round tries again.
/// Every instance of the app runs every job, so a round must be safe next to itself: claim a row, take a lock, or do something that may happen two times.
/// What is left to do is in the database or the storage, never only in memory, so a crash loses nothing.
/// </summary>
internal abstract partial class Job(TimeProvider clock, ILogger logger) : BackgroundService
{
    protected TimeProvider Clock => clock;

    protected ILogger Logger => logger;

    protected virtual TimeSpan PauseAfterFailure => TimeSpan.FromSeconds(1);

    /// <summary>One round.</summary>
    /// <returns>The pause before the next round, or null when the job is done until the next start.</returns>
    protected abstract Task<TimeSpan?> RunAsync(CancellationToken cancellationToken);

    protected sealed override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            TimeSpan? pause;
            try
            {
                pause = await RunAsync(stoppingToken);
            }
            catch (Exception) when (stoppingToken.IsCancellationRequested)
            {
                return;
            }
            catch (Exception exception)
            {
                pause = PauseAfterFailure;
                Failed(logger, exception, GetType().Name, PauseAfterFailure);
            }
            if (pause is not { } wait) return;
            await Task.Delay(wait, clock, stoppingToken).ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing);
        }
    }

    [LoggerMessage(EventId = 300, Level = LogLevel.Error, Message = "A round of {Job} failed. The next one starts in {Pause}")]
    private static partial void Failed(ILogger logger, Exception exception, string job, TimeSpan pause);
}
