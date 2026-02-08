// See https://aka.ms/new-console-template for more information

Console.WriteLine("What length is side A?");
double a = Convert.ToDouble(Console.ReadLine());
Console.WriteLine("What is length is side B?");
double b = Convert.ToDouble(Console.ReadLine());

double c = Math.Sqrt((Math.Pow(a, 2)) + (Math.Pow(b, 2)));

Console.WriteLine("The Hypotenuse is " + c);

Console.ReadKey();