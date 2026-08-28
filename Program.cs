Console.WriteLine("====CALCULADORA DE IMC===");

Console.WriteLine("Digite seu nome: ");
string nome = Console.ReadLine()!;

Console.WriteLine("Digite seu peso: ");
double peso = double.Parse(Console.ReadLine()!);

Console.WriteLine("Digite sua altura: ");
double altura = double.Parse(Console.ReadLine()!);

double imc = peso / (altura * altura);

string status;

if (imc < 18.5)
{
    status = "abaixo do peso";
} else if (imc < 25.0)
{
    status = "o peso adequado";
} else if (imc < 30.0)
{
    status = "sobrepeso";
} else if (imc < 35.0)
{
    status = "obesidade grau 1";
} else if (imc < 40.0)
{
    status = "obesidade grau 2";
} else
{
    status = "obesidade grau 3";
}

Console.WriteLine($"{nome}, seu IMC é: {imc:F2}. Conforme seu peso e altura isso é {status}");