using System;

class ArrayOperations
{
    // Implements bubble sort in-place (no library sorting functions)
    public static void BubbleSort(int[] arr)
    {
        int n = arr.Length;
        for (int i = 0; i < n - 1; i++)
        {
            bool swapped = false;
            for (int j = 0; j < n - 1 - i; j++)
            {
                if (arr[j] > arr[j + 1])
                {
                    int temp = arr[j];
                    arr[j] = arr[j + 1];
                    arr[j + 1] = temp;
                    swapped = true;
                }
            }
            if (!swapped) break; // already sorted
        }
    }

    // Flatten 2-D array into 1-D in row-major order
    public static int[] FlattenRowMajor(int[,] matrix)
    {
        int rows = matrix.GetLength(0);
        int cols = matrix.GetLength(1);
        int[] result = new int[rows * cols];
        int idx = 0;
        for (int i = 0; i < rows; i++)
            for (int j = 0; j < cols; j++)
                result[idx++] = matrix[i, j];
        return result;
    }

    // Flatten 2-D array into 1-D in column-major order
    public static int[] FlattenColumnMajor(int[,] matrix)
    {
        int rows = matrix.GetLength(0);
        int cols = matrix.GetLength(1);
        int[] result = new int[rows * cols];
        int idx = 0;
        for (int j = 0; j < cols; j++)
            for (int i = 0; i < rows; i++)
                result[idx++] = matrix[i, j];
        return result;
    }

    // Multiply matrices A (m x p) and B (p x n) => C (m x n)
    public static int[,] MultiplyMatrices(int[,] A, int[,] B)
    {
        int m = A.GetLength(0);
        int p = A.GetLength(1);
        int p2 = B.GetLength(0);
        int n = B.GetLength(1);
        if (p != p2)
            throw new ArgumentException("Inner dimensions must match for multiplication.");

        int[,] C = new int[m, n];
        for (int i = 0; i < m; i++)
        {
            for (int j = 0; j < n; j++)
            {
                int sum = 0;
                for (int k = 0; k < p; k++)
                {
                    sum += A[i, k] * B[k, j];
                }
                C[i, j] = sum;
            }
        }
        return C;
    }
}

class Printer
{
    public static void PrintArray(string title, int[] arr)
    {
        Console.WriteLine(title);
        Console.WriteLine(string.Join(" ", arr));
    }

    public static void PrintMatrix(string title, int[,] mat)
    {
        Console.WriteLine(title);
        int r = mat.GetLength(0);
        int c = mat.GetLength(1);
        for (int i = 0; i < r; i++)
        {
            for (int j = 0; j < c; j++)
                Console.Write(mat[i, j] + (j == c - 1 ? "" : " "));
            Console.WriteLine();
        }
    }
}

class Program
{
    static void Main()
    {
        // 1) Bubble sort on array3
        int[] array3 = { 64, 34, 25, 12, 22, 11, 90 };
        Printer.PrintArray("Original array3:", array3);
        ArrayOperations.BubbleSort(array3);
        Printer.PrintArray("Sorted array3 (bubble sort):", array3);
        Console.WriteLine();

        // 2) Store 2-D array into 1-D in row-major and column-major
        int[,] matrix2D = new int[,] { { 1, 2, 3 }, { 4, 5, 6 } }; // 2x3
        Printer.PrintMatrix("Original 2-D matrix:", matrix2D);

        int[] rowMajor = ArrayOperations.FlattenRowMajor(matrix2D);
        Printer.PrintArray("Row-major flattening:", rowMajor);

        int[] colMajor = ArrayOperations.FlattenColumnMajor(matrix2D);
        Printer.PrintArray("Column-major flattening:", colMajor);
        Console.WriteLine();

        // 3) Matrix multiplication
        int[,] A = new int[,] { { 1, 2, 3 }, { 4, 5, 6 } }; // 2x3
        int[,] B = new int[,] { { 7, 8 }, { 9, 10 }, { 11, 12 } }; // 3x2
        Printer.PrintMatrix("Matrix A:", A);
        Printer.PrintMatrix("Matrix B:", B);

        int[,] C = ArrayOperations.MultiplyMatrices(A, B); // should be 2x2
        Printer.PrintMatrix("Result matrix C = A x B:", C);
    }
}
