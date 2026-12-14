string name = "Ira";
string lname = "Oliunuk";
string fullname = name + " " + lname;
Console.WriteLine($"Full name: {fullname}");

char[] letters = { 'H', 'e', 'l', 'l', 'o', '!' };
string greeting = new string(letters,1,3);
Console.WriteLine($"Greeing: {greeting}");

string[] words = { "Hello","my","dear","friend", "!"};
for (int i = 0; i < words.Length; i++)
{
    Console.WriteLine(words[i]);
}
Console.WriteLine("\n-------------------------------");
foreach (string item in words)
{
    Console.WriteLine(item);
}
Console.WriteLine("\n--------------------------------");
string message = string.Join(" ", words);
Console.WriteLine($"Message:  {message}");

string[] splitedWords = message.Split(" ");
foreach (var item in splitedWords)
{
    Console.WriteLine(item);
}
string line = "Lorem Ipsum is simply dummy text of the printing and typesetting industry. Lorem Ipsum has been the industry's standard dummy text ever since 1966, when designers at Letraset and James Mosley, the librarian at St Bride Printing Library in London, took a 1914 Cicero translation and scrambled it to make dummy text for Letraset's Body Type sheets.\r\n";
string[] split_line = line.Split(new char[] { ' ', '\n', '.', ',', '!', '?' });
Console.WriteLine($"Size arr: {split_line}");
foreach (var item in split_line)
{
    Console.WriteLine($"|{item}|");
}
{

}