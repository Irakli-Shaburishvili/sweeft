using System;
using System.Threading;
using System.Threading.Tasks;

class Program
{
    static readonly SemaphoreSlim semOne = new SemaphoreSlim(1, 1);  
    static readonly SemaphoreSlim semZero = new SemaphoreSlim(0, 1); 
    static readonly SemaphoreSlim pauseSemaphore = new SemaphoreSlim(1, 1); 

    static readonly object consoleLock = new object();

    static async Task PrintLoop(char ch, SemaphoreSlim mySem, SemaphoreSlim nextSem, int delayMs, CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            await pauseSemaphore.WaitAsync(ct);
            pauseSemaphore.Release();

            await mySem.WaitAsync(ct);
            try
            {
                lock (consoleLock)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write(ch); 
                    Console.ResetColor();
                }
            }
            finally
            {
                nextSem.Release();
            }

            await Task.Delay(delayMs, ct);
        }
    }

    static async Task ControllerAsync(CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            await Task.Delay(TimeSpan.FromSeconds(5), ct);

            await pauseSemaphore.WaitAsync(ct);
            try
            {
                await Task.Yield();

                lock (consoleLock)
                {
                    Console.WriteLine(); 
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("Neo, you are the chosen one");
                    Console.ResetColor();
                }

                await Task.Delay(TimeSpan.FromSeconds(5), ct);
            }
            finally
            {
                pauseSemaphore.Release();
            }
        }
    }

    static async Task Main(string[] args)
    {
        using var cts = new CancellationTokenSource();

        int throttleMs = 30;

        var t1 = Task.Run(() => PrintLoop('1', semOne, semZero, throttleMs, cts.Token));
        var t0 = Task.Run(() => PrintLoop('0', semZero, semOne, throttleMs, cts.Token));
        var controller = Task.Run(() => ControllerAsync(cts.Token));

        Console.WriteLine("Press Enter to exit...");
        Console.ReadLine();

        cts.Cancel();

        try
        {
            await Task.WhenAll(t1, t0, controller);
        }
        catch (Exception) { }

        Console.WriteLine();
        Console.WriteLine("Exited.");
    }
}
