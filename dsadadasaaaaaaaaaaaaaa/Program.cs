using System.Text;

Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

string filePath = "book1.csv";

if (!File.Exists(filePath))
{
    Console.WriteLine("Файл не найден!");
    return;
}
string[] lines = File.ReadAllLines(filePath, Encoding.UTF8);

Console.WriteLine("Содержимое таблицы:\n");

foreach (string line in lines)
{

    string[] columns = line.Split(';');

    foreach (string col in columns)
    {
        Console.Write($"{col,-15} | ");
    }
    Console.WriteLine();
}
;
