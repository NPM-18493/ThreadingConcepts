namespace TaskParallelLibrary;

public static class ParallelForEachWithCancellation
{
    static readonly CancellationTokenSource Cts = new CancellationTokenSource();
    static readonly ParallelOptions Options = new()
    {
        CancellationToken = Cts.Token,
        MaxDegreeOfParallelism = Environment.ProcessorCount
    };

    static ParallelForEachWithCancellation()
    {
        Cts.Token.Register(() => Console.WriteLine("Canceling PrintNumberWithThread.."));
        Task.Factory.StartNew(() =>
        {
            if(Console.ReadKey().Key == ConsoleKey.C)
                Cts.Cancel();
        });
    }
    
    public static void PrintNumbersWithThread(int[] numbers)
    {
        int counter = 0;
        Parallel.ForEach(numbers,Options, number =>
        {
            // Console.WriteLine("Number: {0}, Thread: {1}",number, Thread.CurrentThread.ManagedThreadId);
            Interlocked.Increment(ref counter);
            Console.Clear();
            Console.WriteLine("Numbers processed: {0}", counter);
        });
    }
}