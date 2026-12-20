using System.Diagnostics;
using TaskParallelLibary;

IEnumerable<int> numbers = Enumerable.Range(1, 1000000);

Stopwatch stopwatch = new Stopwatch();
stopwatch.Start();
ParallelForEachWithCancellation.PrintNumbersWithThread(numbers.ToArray());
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

int[] inputArray = Enumerable.Range(1, 300).ToArray();
int matrixSummationResult = ParallelForWithThreadLocalVariable.ArraySummationUsingParallelFor(inputArray);

Console.ReadKey();
