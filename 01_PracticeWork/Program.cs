namespace _01_PracticeWork
{
    internal class Program
    {
        static void Task1()
        {
            Console.WriteLine("It's easy to win forgiveness for being wrong;");
            Console.WriteLine("being right is what gets you into real trouble.");
            Console.WriteLine("Bjarne Stroustrup\n\n");
        }
        static void Task2()
        {
            int max = 0;
            int min = 0;
            int sum = 0;
            int dobutok = 1;
            for (int i = 1; i <= 5; i++)
            {
                int temp = int.Parse(Console.ReadLine());
                if (i == 1)
                {
                    max = temp;
                    min = temp;
                    sum = temp;
                    dobutok = temp;
                }
                else
                {
                    if (temp > max)
                    {
                        max = temp;
                    }
                    if (temp < min)
                    {
                        min = temp;
                    }
                    sum += temp;
                    dobutok *= temp;
                }
                
            }
            Console.WriteLine($"Max: {max}");
            Console.WriteLine($"Min: {min}");
            Console.WriteLine($"Sum: {sum}");
            Console.WriteLine($"Dobutok: {dobutok}\n\n");
        }
        static void Task3()
        {
            string temp = Console.ReadLine();
            Console.WriteLine(temp.Reverse());
            Console.WriteLine("\n");
        }
        static void Task4()
        {
            Console.Write("Enter first range: ");
            int FirstRange = int.Parse(Console.ReadLine());
            Console.Write("Enter second range: ");
            int SecondRange = int.Parse(Console.ReadLine());

            int FibonachiPrev = 0;
            int FibonachiNext = 1;

            if (FirstRange > SecondRange)
            {
                while (FibonachiPrev <= FirstRange)
                {
                    if (FibonachiPrev >= SecondRange)
                    {
                        Console.Write(FibonachiPrev + " ");
                    }
                    int temp = FibonachiPrev + FibonachiNext;
                    FibonachiPrev = FibonachiNext;
                    FibonachiNext = temp;
                }
            }
            else
            {
                while (FibonachiPrev <= SecondRange)
                {
                    if (FibonachiPrev >= FirstRange)
                    {
                        Console.Write(FibonachiPrev + " ");
                    }
                    int temp = FibonachiPrev + FibonachiNext;
                    FibonachiPrev = FibonachiNext;
                    FibonachiNext = temp;
                }
            }
            Console.WriteLine();
        }

        static void Task5()
        {
            int A = int.Parse(Console.ReadLine());
            int B = int.Parse(Console.ReadLine());

            if (A > B)
            {
                for (int i = B; i <= A; i++)
                {
                    for (int j = 1; j <= i; j++)
                    {
                        Console.Write(i + " ");
                    }
                    Console.WriteLine();
                }
            }
            else
            {
                for (int i = A; i <= B; i++)
                {
                    for (int j = 1; j <= i; j++)
                    {
                        Console.Write(i + " ");
                    }
                    Console.WriteLine();
                }
            }
        }

        static void Main(string[] args)
        {
            Task1();
            Task2();
            Task3();
            Task4();
            Task5();
        }
    }
}
