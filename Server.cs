using System.Net;
using System.Net.Security;

public class Server
{
    private readonly HttpListener listener = new();
    private readonly SemaphoreSlim semaphore;

    public Server(int maxrad)
    {
        semaphore = new SemaphoreSlim(maxrad, maxrad);
    }

    public async Task StartAsync(Func<bool> running)
    {
        listener.Prefixes.Add("http://localhost:8080/");
        listener.Start();
        Logger.Log("Server pokrenut.");

        while (running())
        {
            try
            {

                HttpListenerContext ctx = await listener.GetContextAsync();

                _ = ProcessRequestWithThrottleAsync(ctx);
            }
            catch (Exception ex)
            {

                if (running())
                    Logger.Log($"Greška pri prihvatanju konekcije: {ex.Message}");
                break;
            }
        }

        Logger.Log("Server prestao da prima zahteve.");
    }
    private async Task ProcessRequestWithThrottleAsync(HttpListenerContext ctx)
    {
        try
        {

            await semaphore.WaitAsync();

            Worker worker = new();
            await worker.ProcessAsync(ctx);

            Logger.Log("Zahtev uspešno obrađen.");
        }
        catch (Exception ex)
        {
            Logger.Log("Greška u obradi zahteva: " + ex.GetBaseException().Message);
        }
        finally
        {

            semaphore.Release();
        }
    }
    public void Stop()
    {
        try
        {
            listener.Stop();
        }
        catch
        {
        }
    }
}