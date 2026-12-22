namespace TaskParallelLibrary;

public static class ParallelMatrixMultiplication
{
    public static double[,] MatrixMultiplication(double[,] firstMatrix, double[,] secondMatrix)
    {
        int firstMatrixRowsCount = firstMatrix.GetLength(0);
        int firstMatrixColsCount = firstMatrix.GetLength(1);
        int secondMatrixColumnCount = secondMatrix.GetLength(1);

        double[,] result = new double[firstMatrixRowsCount,secondMatrixColumnCount];
        
        Parallel.For(0, firstMatrixRowsCount, i =>
        {
            for (int j = 0; j < secondMatrixColumnCount; j++)
            {
                double temp = 0;
                for (int k = 0; k < firstMatrixColsCount; k++)
                {
                    temp += firstMatrix[i, k] * secondMatrix[k, j];
                }
                result[i, j] = temp;
            }
        });
        return result;
    }
}