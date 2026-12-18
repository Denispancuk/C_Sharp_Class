using _3D_object;
namespace _05_StructClassRefOut
{
    
    //struct Point
    //{
    //    public int X { get; set; }
    //    public int Y { get; set; }
    //}
    
    internal class Program
    {
        static void MethodsWihParams(string name,params int[] marks)
        {
            Console.WriteLine($"Name: {name}");
            Console.WriteLine($"Count: {marks.Length}");
            Console.Write($"Marks: ");
            foreach (var item in marks)
            {
                Console.Write(item + " ");
            }
            
        }
        static void Modify(ref int num,ref string str, ref Point p)
        {
            num++;
            str += "!!!";
            p.X++; p.Y++ ; p.Z++;  
        }
        static void GetCurrentTime(ref int hour,ref int minute,ref int seconds)
        {
            hour = DateTime.Now.Hour;
            minute = DateTime.Now.Minute;
            seconds = DateTime.Now.Second;
        }
        static void Main(string[] args)
        {+
            //------------------- Out    ------------------------
            int h = 0, m = 0, s = 0;
            Console.WriteLine($"{h}:{m}:{s}");
            GetCurrentTime(ref h, ref m, ref s);
            Console.WriteLine($"{h}:{m}:{s}");

            //------------------- Ref    ------------------------
            int num = 10;
            string str = "Hello academy";
            Point point = new Point() { X = 10, Y = 11,Z = 12};
            Console.WriteLine($"Number: {num}");
            Console.WriteLine($"Str: {str}");
            Console.WriteLine($"Point: {point.X}    {point.Y}     {point.Z} ");

            Modify(ref num,ref str,ref point);

            Console.WriteLine($"Number: {num}");
            Console.WriteLine($"Str: {str}");
            Console.WriteLine($"Point: {point.X}    {point.Y}     {point.Z} ");

            // ------------------ Params ------------------------
            int[] marks = new int[] { 1, 2, 3, 4, 5, 6, 12 };
            MethodsWihParams("Oleg", marks);

            MethodsWihParams("Vova", new int[] {7,8,6,5,4,2,3});

            MethodsWihParams("Ira", 11,12,2,3,4);

            MethodsWihParams("Petruk",12,1,1,1,1,1,1,1,1,1);
            MethodsWihParams("Yousup",7,7,7,7,7,7,7,7);





            //Point point = new Point();
            //point.X = 10; 
            //point.Y = 20;
            //_3D_object.Point p = new _3D_object.Point();
            Point p = new Point();
            p.X = 4;
            p.Y = 5;
            p.Z = 6;
        }
    }
}
namespace _3D_object{
    class Point
    {
        public int X { get; set; }
        public int Y { get; set; }
        public int Z { get; set; }
    }
}
