//23 вариант высокий уровень
Console.Write("Введите список группы через запятую: ");
string stroka = Console.ReadLine()!;
char[] mas = stroka.ToArray();

int studentCount = 1;
for (int i = 0; i < mas.Length; i++)
{
    if (mas[i] == ',') studentCount++;
}

string[] students = new string[studentCount];
string[] surnames = new string[studentCount];

int current = 0;
bool isSurname = true;

for (int i = 0; i < mas.Length; i++)
{
    if (mas[i] == ',')
    {
        current++;
        isSurname = true;
        continue;
    }
    if (mas[i] == ' ' && students[current] == null)
    {
        continue;
    }

    students[current] += mas[i];
    if (mas[i] == ' ')
    {
        isSurname = false;
    }

    if (isSurname)
    {
        surnames[current] += mas[i];
    }
}

Console.WriteLine("Результат:");
for (int i = 0; i < studentCount; i++)
{
    int count = 0;
    for (int j = 0; j < studentCount; j++)
    {
        if (i != j && surnames[i] == surnames[j])
        {
            count++;
        }
    }
    Console.WriteLine($"{students[i]} — однофамильцев: {count}");
}