using System;

namespace MatrixArrayOperations
{
    class ArrayOperations
    {
        public void BubbleSort(int[] array)
        {
            int n = array.Length;
            for (int i = 0; i < n - 1; i++)
            {
                for (int j = 0; j < n - i - 1; j++)
                {
                    if (array[j] > array[j + 1])
                    {
                        int temp = array[j];
                        array[j] = array[j + 1];
                        array[j + 1] = temp;
                    }
                }
            }
        }

        public int[] ToRowMajor(int[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            int[] rowMajorArray = new int[rows * cols];
            int index = 0;
            for (int i = 0; i < rows; i++)
                for (int j = 0; j < cols; j++)
                    rowMajorArray[index++] = matrix[i, j];
            return rowMajorArray;
        }

        public int[] ToColumnMajor(int[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            int[] colMajorArray = new int[rows * cols];
            int index = 0;
            for (int j = 0; j < cols; j++)
                for (int i = 0; i < rows; i++)
                    colMajorArray[index++] = matrix[i, j];
            return colMajorArray;
        }
    }

    class MatrixOperations
    {
        public int[,] Multiply(int[,] A, int[,] B)
        {
            int aRows = A.GetLength(0);
            int aCols = A.GetLength(1);
            int bRows = B.GetLength(0);
            int bCols = B.GetLength(1);

            if (aCols != bRows)
                throw new ArgumentException("Number of columns of matrix A must equal number of rows of matrix B");

            int[,] C = new int[aRows, bCols];

            for (int i = 0; i < aRows; i++)
                for (int j = 0; j < bCols; j++)
                {
                    C[i, j] = 0;
                    for (int k = 0; k < aCols; k++)
                        C[i, j] += A[i, k] * B[k, j];
                }
            return C;
        }

        public void PrintMatrix(int[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                    Console.Write(matrix[i, j] + "\t");
                Console.WriteLine();
            }
        }
    }

    class Program
    {
        static int[] ReadIntArrayFromUser(string prompt)
        {
            Console.WriteLine(prompt);
            string input = Console.ReadLine();
            string[] tokens = input.Split(new char[] { ' ', ',', ';' }, StringSplitOptions.RemoveEmptyEntries);
            int[] array = new int[tokens.Length];
            for (int i = 0; i < tokens.Length; i++)
            {
                array[i] = int.Parse(tokens[i]);
            }
            return array;
        }

        static int[,] Read2DArrayFromUser(int rows, int cols, string prompt)
        {
            int[,] matrix = new int[rows, cols];
            Console.WriteLine(prompt);
            for (int i = 0; i < rows; i++)
            {
                Console.WriteLine($"Enter row {i + 1} elements separated by space:");
                string rowInput = Console.ReadLine();
                string[] tokens = rowInput.Split(new char[] { ' ', ',', ';' }, StringSplitOptions.RemoveEmptyEntries);
                if (tokens.Length != cols)
                    throw new Exception("Incorrect number of elements in the row.");

                for (int j = 0; j < cols; j++)
                {
                    matrix[i, j] = int.Parse(tokens[j]);
                }
            }
            return matrix;
        }

        static void Main(string[] args)
        {
            ArrayOperations arrayOps = new ArrayOperations();
            MatrixOperations matrixOps = new MatrixOperations();

            // Bubble sort user input
            int[] array3 = ReadIntArrayFromUser("Enter elements of the array to be sorted separated by spaces:");
            Console.WriteLine("Original array:");
            Console.WriteLine(string.Join(", ", array3));
            arrayOps.BubbleSort(array3);
            Console.WriteLine("Sorted array using Bubble Sort:");
            Console.WriteLine(string.Join(", ", array3));

            // 2D array input for conversion to 1D
            Console.WriteLine("Enter number of rows for 2D array:");
            int rows = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter number of columns for 2D array:");
            int cols = int.Parse(Console.ReadLine());
            int[,] matrix2D = Read2DArrayFromUser(rows, cols, "Enter the elements of the 2D array:");

            // Row major order
            int[] rowMajor = arrayOps.ToRowMajor(matrix2D);
            Console.WriteLine("1D array in Row Major Order:");
            Console.WriteLine(string.Join(", ", rowMajor));

            // Column major order
            int[] colMajor = arrayOps.ToColumnMajor(matrix2D);
            Console.WriteLine("1D array in Column Major Order:");
            Console.WriteLine(string.Join(", ", colMajor));

            // Matrix multiplication input
            Console.WriteLine("Enter number of rows for matrix A:");
            int aRows = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter number of columns for matrix A:");
            int aCols = int.Parse(Console.ReadLine());
            int[,] A = Read2DArrayFromUser(aRows, aCols, "Enter the elements of matrix A:");

            Console.WriteLine("Enter number of rows for matrix B:");
            int bRows = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter number of columns for matrix B:");
            int bCols = int.Parse(Console.ReadLine());
            int[,] B = Read2DArrayFromUser(bRows, bCols, "Enter the elements of matrix B:");

            try
            {
                Console.WriteLine("Matrix A:");
                matrixOps.PrintMatrix(A);
                Console.WriteLine("Matrix B:");
                matrixOps.PrintMatrix(B);

                int[,] C = matrixOps.Multiply(A, B);
                Console.WriteLine("Resultant Matrix C after multiplication:");
                matrixOps.PrintMatrix(C);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error during matrix multiplication: " + ex.Message);
            }
        }
    }
}
