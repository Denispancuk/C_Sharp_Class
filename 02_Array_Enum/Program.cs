#region OneDementionArray
//int[]arr = new int[5];
//for (int i = 0; i < arr.Length; i++)
//{
//    Console.Write(arr[i] + " ");
//}
//Console.WriteLine();
//for (int i = 0; i < arr.Length; i++)
//{
//    arr[i] = i * 2;
//    Console.Write(arr[i] + " ");
//}
//Console.WriteLine();

//int[] arr3 = [1, 2, 3, 4, 5];
//for (int i = 0; i < arr3.Length; i++)
//{
//    Console.Write(arr3[i] + " ");
//}
//Console.WriteLine();

//int[] arr4 = [11, 12, 13, 14, 15];

//int[] arr5 = new int[5];
//arr5.SetValue(22, 1);
//arr5.SetValue(44, 2);
//foreach ( int item in arr5)
//{
//    Console.WriteLine(item + " ");
//}
//Console.WriteLine();


#endregion
#region TwoDementionArray
//int[,] tableau = new int[3, 3];
//Console.WriteLine($"Lenght tableau: {tableau.Length}");
//for (int i = 0;i < tableau.GetLength(0);i++)
//{
//    for (int j = 0; j < tableau.GetLength(1); j++)
//    {
//        tableau[i, j] = i * j + 1;
//        Console.Write(tableau[i,j] + " ");
//    }
//    Console.WriteLine();
//}
//Console.WriteLine();
//int[,,,] arr_8 = new int[3, 3, 3,3];
#endregion
#region Methods Array
int[] arr = [1, 2, 3, 4, 5, 6, 7, 8, 9];
PrintArr("Original array: ", arr);

int[] tempArr = (int[])arr.Clone();
PrintArr("Clone arr: ", tempArr);
Array.Reverse(tempArr);
PrintArr("Reverse array: ", arr);
                                                                                                                                                            
#endregion



void PrintArr(string text, int[]arr)
{
    Console.Write(text + " ");
    foreach (int item in arr)
    {
        Console.Write(item + " ");
    }
    Console.WriteLine();
}