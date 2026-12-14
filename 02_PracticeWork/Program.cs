namespace _02_PracticeWork
{
    internal class Program
    {
        static void Task1()
        {
            int[]task1 = new int[5];
            Random random = new Random();
            for (int i = 0; i < task1.Length; i++)
            {
                task1[i] = random.Next(98, 100);
            }
            int Even = 0;
            int Odd = 0;
            int Unic = 0;
            int[] UnicArray = new int[task1.Length];
            int index = 0;
            for (int i = 0; i < task1.Length; i++)
            {
                if (task1[i] % 2 == 0)
                {
                    Even++;
                }
                else if (task1[i] % 2 != 0)
                {
                    Odd++;
                }

                if (Array.IndexOf(UnicArray, task1[i]) == -1){
                    Unic++;
                    UnicArray[index] = task1[i];
                    index++;
                }
            }
            Console.WriteLine("Count Even numbers: " + Even);   
            Console.WriteLine("Count Odd numbers: " + Odd);   
            Console.WriteLine("Count Unic numbers: " + Unic);
            foreach (int item in UnicArray)
            {
                Console.Write(item + " ");
            }   
        }
        static void Main(string[] args)
        {
            Task1();
        }
    }
}
