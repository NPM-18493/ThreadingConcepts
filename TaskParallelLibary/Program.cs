using System.Diagnostics;
using TaskParallelLibary;

void PrintNumberWithThread(int number)
{
    //Console.WriteLine("Number: {0}, Thread: {1}",number, Thread.CurrentThread.ManagedThreadId);
}

IEnumerable<int> numbers = Enumerable.Range(1, 1000000);

Stopwatch stopwatch = new Stopwatch();
stopwatch.Start();
Parallel.ForEach(numbers, number =>
{
    PrintNumberWithThread(number);
});
stopwatch.Stop();
Console.WriteLine("Elapsed time for parallel foreach: {0}",stopwatch.Elapsed); //Elapsed time: 00:00:00.0109422

stopwatch.Reset();

double[,] matrixA = new double[3,3]
{
    {1,2,3},
    {4,5,6},
    {7,8,9}
};
double[,] matrixB = new double[3,3]
{
    {1,2,3},
    {4,5,6},
    {7,8,9}
};
var result = ParallelMatrixMultiplication.MatrixMultiplication(matrixA, matrixB);
Console.ReadKey();
