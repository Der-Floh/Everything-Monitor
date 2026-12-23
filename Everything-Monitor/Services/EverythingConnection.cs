namespace EverythingMonitor.Services;

/// <summary>Puts one question at a time to Everything, away from the UI thread.</summary>
internal sealed class EverythingConnection(EverythingSession session) : IDisposable
{
    private readonly SemaphoreSlim _turn = new(1);

    public Version Version => session.Version;

    public async Task<T> AskAsync<T>(Func<EverythingSession, T> question)
    {
        await _turn.WaitAsync();
        try
        {
            return await Task.Run(() => question(session));
        }
        catch (ObjectDisposedException)
        {
            throw new EverythingUnavailableException();
        }
        finally
        {
            _turn.Release();
        }
    }

    public void Dispose()
    {
        session.Stop();
        session.Dispose();
    }
}
