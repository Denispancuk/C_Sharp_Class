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
Console.WriteLine($"Count small: {((double)CountSmall / Row3Count)*100:f2}%");
Console.WriteLine($"Count big: {((double)CountBig / Row3Count)* 100:f2}%");

