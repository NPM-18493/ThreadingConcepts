namespace TaskParallelLibrary;

public static class ParallelForeachWithAggExceptionHandling
{
    public static void ShowRecordsParallelly(IEnumerable<int> numbers)
    {
        List<Exception> ignoredExceptions = new List<Exception>();
        Parallel.ForEach(numbers,
            (number, _) =>
            {
                try
                {
                    if (number ==  0) throw new DivideByZeroException($"Number {number} is zero found in thread {Thread.CurrentThread.ManagedThreadId}");
                    if (number % 10000 == 0) Console.WriteLine("Number: {0}, Thread: {1}", number, Thread.CurrentThread.ManagedThreadId);
                    if (number % 10000 == 0) throw new ArgumentException($"Number {number} is divisible by 10000");
                }
                catch (Exception ex)
                {
                    ignoredExceptions.Add(ex);
                }
            });
        if (ignoredExceptions.Any())
            throw new AggregateException(ignoredExceptions);
    }
}