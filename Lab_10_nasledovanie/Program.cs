//Базовый уровень 8 вариант
Console.WriteLine("Уже заданные значения: ");
Console.WriteLine();

RightTriangle triangleConst = new RightTriangle(3, 4);
triangleConst.Print();

Console.WriteLine();

RightTriangle triangleInput = new RightTriangle();
triangleInput.Print();

Console.WriteLine();

Console.WriteLine("Значения, заданные с клавы: ");
Console.WriteLine();
try
{
    Console.Write("Введите первый катет: ");
    triangleInput.Cathetus1 = Convert.ToDouble(Console.ReadLine());
    Console.Write("Введите второй катет: ");
    triangleInput.Cathetus2 = Convert.ToDouble(Console.ReadLine());
    Console.WriteLine();
    triangleInput.Print();
}
catch (Exception e)
{
    Console.WriteLine(e.Message);
}

Console.WriteLine();
Console.WriteLine("Заданная призма: ");
Console.WriteLine();
Prism prismConst = new Prism(3, 4, 5);
prismConst.Print();

Console.WriteLine();
Console.WriteLine("Заданная с клавы призма: ");
Console.WriteLine();
try
{
    Console.Write("Введите первый катет призмы: ");
    double a = Convert.ToDouble(Console.ReadLine());
    Console.Write("Введите второй катет призмы: ");
    double b = Convert.ToDouble(Console.ReadLine());
    Console.Write("Введите высоту призмы: ");
    double h = Convert.ToDouble(Console.ReadLine());
    Console.WriteLine();
    Console.WriteLine("Введённая призма: ");
    Console.WriteLine();
    Prism prismInput = new Prism(a, b, h);
    prismInput.Print();
}
catch (Exception e)
{
    Console.WriteLine(e.Message);
}
Console.WriteLine();
class RightTriangle
{
    private double cathetus1;
    public double Cathetus1
    {
        private get
        {
            return cathetus1;
        }
        set
        {
            if (value <= 0) Console.WriteLine("Ошибка!");
            else cathetus1 = value;
        }
    }

    private double cathetus2;
    public double Cathetus2
    {
        private get
        {
            return cathetus2;
        }
        set
        {
            if (value <= 0) Console.WriteLine("Ошибка!");
            else cathetus2 = value;
        }
    }

    public RightTriangle()
    {
        cathetus1 = 10;
        cathetus2 = 10;
    }

    public RightTriangle(double _cathetus1, double _cathetus2)
    {
        this.Cathetus1 = _cathetus1;
        this.Cathetus2 = _cathetus2;
    }

    protected double Area()
    {
        return 0.5 * cathetus1 * cathetus2;
    }

    public string GetInfo()
    {
        return $"Первый катет: {Cathetus1}, Второй катет: {Cathetus2}";
    }

    public void Print()
    {
        Console.WriteLine(GetInfo());
        Console.WriteLine("Площадь: " + Area());
    }
}

class Prism: RightTriangle
{
    private double height;
    public double Height
    {
        private get
        {
            return height;
        }
        set
        {
            if (value <= 0) Console.WriteLine("Ошибка!");
            else height = value;
        }
    }
    public Prism(double _cathetus1, double _cathetus2, double _height) : base(_cathetus1, _cathetus2)
    {
        this.Height = _height;
    }
    private double volume()
    {
        return Area() * height;
    }
    public string GetInfoPrism()
    {
        return $"Высота призмы: {Height}";
    }

    public new void Print()
    {
        base.Print();
        Console.WriteLine($"Высота призмы: {Height}");
        Console.WriteLine($"Объём призмы: {volume()}");
    }
}