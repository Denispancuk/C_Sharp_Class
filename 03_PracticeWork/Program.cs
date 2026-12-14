//First Task
string Row = Console.ReadLine();
int pos = int.Parse(Console.ReadLine());
string RowToInsert = Console.ReadLine();
string NewRow = Row.Insert(pos, RowToInsert);
Console.WriteLine(NewRow);
//Second Task
string Row1 = Console.ReadLine();
string Row1Reverse = new string(Row1.Reverse().ToArray());
if (Row1 == Row1Reverse)
{
    Console.WriteLine("Palindrome");
}
else
{
    Console.WriteLine("Not Palindrome");
}
//Third Task
string Row3 = "Helsadl";
int Row3Count = Row3.Length;
int CountSmall = 0;
int CountBig = 0;
foreach (var item in Row3)
{
    if (char.IsLower(item))
    {
        CountSmall++;
    }
    else if (char.IsUpper(item))
    {
        CountBig++;
    }
}
Console.WriteLine($"Count small: {((double)CountSmall / Row3Count) * 100:f2}%");
Console.WriteLine($"Count big: {((double)CountBig / Row3Count) * 100:f2}%");
