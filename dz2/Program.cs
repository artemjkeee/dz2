//1
//int[] A = new int[5];

//for (int i = 0; i < A.Length; i++)
//{
//    Console.Write($"Введіть A[{i}]: ");
//    A[i] = Convert.ToInt32(Console.ReadLine());
//}

//double[,] B = new double[3, 4];
//Random rand = new Random();
//for (int i = 0; i < 3; i++)
//{
//    for (int j = 0; j < 4; j++)
//    {
//        B[i, j] = Math.Round(rand.NextDouble() * 10, 2); 
//    }
//}

//Console.WriteLine("\nМасив A:");
//for (int i = 0; i < A.Length; i++)
//{
//    Console.Write(A[i] + " ");
//}

//Console.WriteLine("\n\nМасив B:");
//for (int i = 0; i < 3; i++)
//{
//    for (int j = 0; j < 4; j++)
//    {
//        Console.Write(B[i, j] + "\t");
//    }
//    Console.WriteLine();
//}

//double max = A[0];
//double min = A[0];
//double sum = 0;
//double product = 1;


//for (int i = 0; i < A.Length; i++)
//{
//    if (A[i] > max) max = A[i];
//    if (A[i] < min) min = A[i];
//    sum += A[i];
//    product *= A[i];
//}


//for (int i = 0; i < 3; i++)
//{
//    for (int j = 0; j < 4; j++)
//    {
//        if (B[i, j] > max) max = B[i, j];
//        if (B[i, j] < min) min = B[i, j];
//        sum += B[i, j];
//        product *= B[i, j];
//    }
//}

//Console.WriteLine($"\nmax: {max}");
//Console.WriteLine($"min: {min}");
//Console.WriteLine($"summ: {sum}");
//Console.WriteLine($"product: {product}");


//int sumEvenA = 0;
//for (int i = 0; i < A.Length; i++)
//{
//    if (A[i] % 2 == 0) sumEvenA += A[i];
//}
//Console.WriteLine($"summ  A: {sumEvenA}");


//double sumOddColsB = 0;
//for (int i = 0; i < 3; i++)
//{
//    for (int j = 0; j < 4; j++)
//    {
//        if (j % 2 == 1) sumOddColsB += B[i, j]; 
//    }
//}
//Console.WriteLine($"summ b: {sumOddColsB}");


//2

//int[,] array = new int[5, 5];
//Random rand = new Random();

//for (int i = 0; i < 5; i++)
//{
//    for (int j = 0; j < 5; j++)
//    {
//        array[i, j] = rand.Next(-100, 101);
//    }
//}

//Console.WriteLine("arr:");
//for (int i = 0; i < 5; i++)
//{
//    for (int j = 0; j < 5; j++)
//    {
//        Console.Write(array[i, j] + "\t");
//    }
//    Console.WriteLine();
//}

//int min = array[0, 0];
//int max = array[0, 0];
//int minIndex = 0; 
//int maxIndex = 0;

//int count = 0; 
//for (int i = 0; i < 5; i++)
//{
//    for (int j = 0; j < 5; j++)
//    {
//        if (array[i, j] < min)
//        {
//            min = array[i, j];
//            minIndex = count;
//        }
//        if (array[i, j] > max)
//        {
//            max = array[i, j];
//            maxIndex = count;
//        }
//        count++;
//    }
//}

//int s = Math.Min(minIndex, maxIndex) + 1;
//int e = Math.Max(minIndex, maxIndex) - 1;
//int sum = 0;
//count = 0;
//for (int i = 0; i < 5; i++)
//{
//    for (int j = 0; j < 5; j++)
//    {
//        if (count >= s && count <= e)
//        {
//            sum += array[i, j];
//        }
//        count++;
//    }
//}

//Console.WriteLine($"\nmin: {min}");
//Console.WriteLine($"max: {max}");
//Console.WriteLine($"summ: {sum}");

//3

