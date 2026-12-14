using System.Text;

namespace _01_Intro
{
    class Program
    {
        static void FormatString()
        {
            Console.OutputEncoding = Encoding.Unicode;
            Console.WriteLine();
        } 
        static void Main(string[] args)
        {
            string str = Console.ReadLine();
            int number = int.Parse(str);
            Console.WriteLine(str);
            Console.WriteLine(str + "!!!");
            Console.WriteLine(number + 123);
        }
    }
}
