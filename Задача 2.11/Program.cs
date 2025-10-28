
Console.Write("Введите объём тела в кубических метрах: ");
double x = Convert.ToDouble(Console.ReadLine());
Console.Write("Введите массу тела в килограммах: ");
double y = Convert.ToDouble(Console.ReadLine());

double a1;
a1 = y/x;

Console.WriteLine($"При объёме тела равном {x} кубических метров и массе тела равной {y} килограммов, плотность материала тела равна {a1} килограммов на кубический метр");