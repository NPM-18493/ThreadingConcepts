namespace TaskParallelLibrary;

public static class ParallelForWithThreadLocalVariable
{
    public static int ArraySummationUsingParallelFor(int[] input)
    {
        int total = 0;
        // () => is used to initialize variable shared across threads, in our case subtotal 
        Parallel.For<int>(0, input.Length, () => 0,
            (j, loop, subtotal) =>
            {
                subtotal += input[j];
                return subtotal;
            },
            // Interlocked Provides atomic operations for variables that are shared by multiple threads.
            subtotal => Interlocked.Add(ref total, subtotal)
            );
        return total;
    }
}