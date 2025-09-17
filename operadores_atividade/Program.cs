//Atividade_01
double num, num2, num3, resultado1;
Console.WriteLine("\nInsira a primeira Nota:");
num = Convert.ToDouble(Console.ReadLine());

Console.WriteLine("\nInsira a segunda Nota:");
num2 = Convert.ToDouble(Console.ReadLine());

Console.WriteLine("\nInsira a terceira Nota:");
num3 = Convert.ToDouble(Console.ReadLine());

resultado1 = (num + num2 + num3) /3;
Console.WriteLine($"\nA média das notas é: {resultado1}");


//Atividade_02
double Celsius, resultado2;
Console.WriteLine("\nInsira a temperatura em Celsius:");
Celsius = Convert.ToDouble(Console.ReadLine());

resultado2 = (Celsius * 9 / 5) + 32;
Console.WriteLine($"\nA temperatura em Fahrenheit é: {resultado2}");


//Atividade_03
double lado, resultado3;
Console.WriteLine("\nInsira o valor de um lado do quadrado");
lado = Convert.ToDouble(Console.ReadLine());

resultado3 = lado * lado;
Console.WriteLine($"\nA área do quadrado é: {resultado3}");


//Atividade_04
double altura, baseQ, resultado4;
Console.WriteLine("\nInsira a altura do triângulo");
altura = Convert.ToDouble(Console.ReadLine());

Console.WriteLine("\nInsira a base do triângulo");
baseQ = Convert.ToDouble(Console.ReadLine());

resultado4 = (baseQ * altura) / 2;
Console.WriteLine($"\nA área do triângulo é: {resultado4}");


//Ativiade_05
const double pi = 3.14;
double raio, resultado5;

Console.WriteLine("\nInsira o valor do raio do círculo");
raio = Convert.ToDouble(Console.ReadLine());

resultado5 = (pi * raio * raio);
Console.WriteLine($"\nA área do círculo é: {resultado5}");


//Atividade_06
double  largura, alturaT, resultado6;
Console.WriteLine("\nInsira a largura do retângulo:");
largura = Convert.ToDouble(Console.ReadLine());

Console.WriteLine("\nInsiga a altura do retângulo:");
alturaT = Convert.ToDouble(Console.ReadLine());

resultado6 = 2 * (largura + alturaT);
Console.WriteLine($"\nO perímetro do retângulo é: {resultado6}");
