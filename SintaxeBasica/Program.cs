//-ex1-//
Console.WriteLine("Digite a primeira nota:");
double nota1 = double.Parse(Console.ReadLine());

Console.WriteLine("Digite a segunda nota:");
double nota2 = double.Parse(Console.ReadLine());

Console.WriteLine("Digite a terceira nota:");
double nota3 = double.Parse(Console.ReadLine());

double resultado = nota1 + nota2 + nota3;
double media = resultado / 3;

Console.WriteLine($"A soma das notas é: {resultado}");
Console.WriteLine($"A média das notas é: {media:F2}");


//-ex2-//
Console.WriteLine("Digite a temperatura em Celsius:");
double celsius = double.Parse(Console.ReadLine());

double fahrenheit = (celsius * 9 / 5) + 32;

Console.WriteLine($"\nA temperatura de {celsius}°C equivale a {fahrenheit:F2}°F.");


//-ex3-//
Console.WriteLine("Digite o valor do lado do quadrado:");
double lado = double.Parse(Console.ReadLine());

double area = lado * lado;

Console.WriteLine($"\nA área do quadrado de lado {lado} é: {area}");


//-ex4-//
Console.WriteLine("Digite o valor da base do triângulo:");
double baset = double.Parse(Console.ReadLine());

Console.WriteLine("Digite o valor da altura do triângulo:");
double altura = double.Parse(Console.ReadLine());

double área = (baset * altura) / 2;

Console.WriteLine($"\nA área do triângulo é: {area}");


//-ex5-//
const double PI = 3.14159; 
Console.WriteLine("Digite o valor do raio do círculo:");
double raio = double.Parse(Console.ReadLine());

double areat = PI * raio * raio;

Console.WriteLine($"\nA área do círculo de raio {raio} é: {area:F2}");


//-ex6-//
Console.WriteLine("Digite a largura do retângulo:");
double largura = double.Parse(Console.ReadLine());

Console.WriteLine("Digite a altura do retângulo:");
double Altura = double.Parse(Console.ReadLine());

double perimetro = 2 * (largura + altura);

Console.WriteLine($"\nO perímetro do retângulo é: {perimetro}");