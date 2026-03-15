Console.Write("Digite a largura do retângulo");
double largura = double.Parse(Console.ReadLine());
Console.Write("Digite a altura do retângulo");
double altura = double.Parse(Console.ReadLine());
double area = largura * altura;
Console.WriteLine($"A área desse retângulo é: {area:F2}"); 