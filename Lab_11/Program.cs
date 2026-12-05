//8 вариант базовый уровень
Console.Write("Введите дисциплину:");
string sub = Console.ReadLine()!;
Console.Write("Введите число студентов:");
int cc = int.Parse(Console.ReadLine()!);
Console.Write("Введите продолжительность экзамена в часах:");
int el = int.Parse(Console.ReadLine()!);
Exam exam = new Exam(sub, cc, el);
Console.WriteLine(exam);

Console.Write("Введите дисциплину:");
sub = Console.ReadLine()!;
Console.Write("Введите число студентов:");
cc = int.Parse(Console.ReadLine()!);
Console.Write("Введите продолжительность экзамена в часах:");
el = int.Parse(Console.ReadLine()!);
Console.Write("Введите процент двоек:");
int pf = int.Parse(Console.ReadLine()!);
ExamF examF = new ExamF(sub, cc, el, pf);
Console.WriteLine(examF);

class Exam
{
    public string? Subject { get; set; }
    private int numberOfStudents;
    public int NumberOfStudents
    {
        get { return numberOfStudents; }
        set
        {
            if (value >= 0) numberOfStudents = value;
        }
    }
    private int length;
    public int Length
    {
        get { return length; }
        set
        {
            if (value > 0) length = value;
        }
    }
    public Exam(string subject, int _numberOfStudents,
        int _length)
    {
        Subject = subject;
        NumberOfStudents = _numberOfStudents;
        Length = _length;
    }
    protected virtual double Effect()
    {
        return (double)NumberOfStudents / Length;
    }

    public override string? ToString()
    {
        return $"Дисциплина:{Subject}, количество студентов:{NumberOfStudents}," +
            $" продолжительность: {Length}, эффективность {Effect():F2}";
    }
}

class ExamF : Exam
{
    private int percentF;
    public int PercentF
    {
        get { return percentF; }
        set
        {
            if (value >= 0 && value <= 100) percentF = value;
        }
    }
    public ExamF(string subject, int _numberOfStudents,
        int _length, int _percentF) :
        base(subject, _numberOfStudents, _length)
    {
        PercentF = _percentF;
    }

    public override string? ToString()
    {
        return $"Дисциплина:{Subject}, количество студентов:{NumberOfStudents}," +
            $" продолжительность: {Length}, процент двоек: {PercentF}, эффективность {Effect():F2}";
    }

    protected override double Effect()
    {
        return base.Effect() * (100-PercentF) / 100;
    }
}
