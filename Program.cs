public class Program
{
    private static volatile bool running = true;
    internal static Cache cache = new(3);

    public static async Task Main()
    {
        var server = new Server(4);
        Console.WriteLine("Server pokrenut.");
        Console.WriteLine($"http://localhost:8080/");
        Console.WriteLine("Shutdown: Press Q.");

        Thread graceful = new(() =>
        {
            while (running)
            {
                if (Console.KeyAvailable)
                {
                    var key = Console.ReadKey(true);
                    if (key.Key == ConsoleKey.Q)
                    {
                        running = false;
                        server.Stop();
                    }
                }
                Thread.Sleep(100);
            }
        })
        {
            IsBackground = true
        };
        graceful.Start();


        try
        {
            await server.StartAsync(() => running);
        }
        catch (Exception ex)
        {
            Logger.Log($"Greška servera: {ex.Message}");
        }
        finally
        {
            await cache.ShutdownAsync();
        }

        Console.WriteLine("Sistem je uspešno zaustavljen.");
    }
}