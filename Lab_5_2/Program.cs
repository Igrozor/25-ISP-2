//26 вариант средний уровень
using System.Text.RegularExpressions;

string pattern = "^[A-Za-zА-Яа-яЁё]$";
Console.WriteLine("Введите строку:");
string text = Console.ReadLine()!;

string result = "";
int count = 0;

for (int i = 0; i < text.Length; i++)
{
    if (Regex.IsMatch(text[i].ToString(), pattern))
    {
        count++;
        result += text[i];
    }
    else
    {
        if (count > 0)
        {
            result += count;
            count = 0;
        }
        result += text[i];
    }
}

if (count > 0)
{
    result += count;
}

Console.WriteLine(result);