try{
    double xn = 1.0;  
    double xk = 3.0; 
    double h = 0.2;  
    
    Console.WriteLine("   x   |    y   ");
    Console.WriteLine("----------------");
    
    for (double x = xn; x <= xk + 0.001; x += h)
    {
        double c = Math.Cos(Math.PI * x);
        double y = x * x - c * c;
    
        Console.WriteLine($"{x,6:F1} | {y,7:F4}");
    }
}
catch (Exception e)
{
    Console.WriteLine(e.Message);
}
