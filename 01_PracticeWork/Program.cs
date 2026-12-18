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
            int[] Numbers = new int[5];
            int dobutok = 1;
            for (int i = 0; i < Numbers.Length; i++)
            {
                Console.Write("\nEnter number: ");
                Numbers[i] = int.Parse(Console.ReadLine());
                dobutok *= Numbers[i];
                
            }
            int max = Numbers.Max();
            int min = Numbers.Min();
            int sum = Numbers.Sum();
            Console.WriteLine($"Max: {max}");
            Console.WriteLine($"Min: {min}");
            Console.WriteLine($"Sum: {sum}");
            Console.WriteLine($"Dobutok: {dobutok}\n\n");
        }
        static void Task3()
        {
            Console.Write("Enter six-digit number: ");
            string temp = Console.ReadLine();
            Console.WriteLine(temp.Reverse().ToArray());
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
            int min = Math.Min(FirstRange, SecondRange);
            int max = Math.Max(FirstRange, SecondRange);
            while (FibonachiPrev <= max)
            {
                if (FibonachiPrev >= min)
                {
                    Console.Write(FibonachiPrev + " ");
                }

                int temp = FibonachiPrev + FibonachiNext;
                FibonachiPrev = FibonachiNext;
                FibonachiNext = temp;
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
        static void Task6()
        {
            Console.Write("Enter a length: ");
            int lenght = int.Parse(Console.ReadLine());
            Console.Write("Enter a symbol: ");
            char symbol = char.Parse(Console.ReadLine());
            Console.Write("1.horizontal\n2.vertical\nEnter you number[1-2]: ");
            int napryam = int.Parse(Console.ReadLine());
            for (int i = 0; i < lenght; i++)
            {
                if (napryam == 1)
                {
                    Console.Write(symbol);
                }
                else if (napryam == 2)
                {
                    Console.WriteLine(symbol);
                }
                else
                {
                    Console.WriteLine("Wrong napryam!");
                    break;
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
            Task6();
        }
    }
}
