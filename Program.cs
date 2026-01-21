using System.Globalization;

namespace CalculadoraCSharp;

public class Calculator
{
    public double Somar(double a, double b) => a + b;
    public double Subtrair(double a, double b) => a - b;
    public double Multiplicar(double a, double b) => a * b;

    public double Dividir(double a, double b)
    {
        if (b == 0)
        {
            throw new DivideByZeroException("Não é possível dividir por zero.");
        }
        return a / b;
    }
}

public static class Program
{
    private static readonly Calculator Calc = new();

    public static void Main()
    {
        Console.WriteLine("=== Calculadora C# ===");
        while (true)
        {
            Console.WriteLine("\nEscolha uma operação:");
            Console.WriteLine("1. Soma");
            Console.WriteLine("2. Subtração");
            Console.WriteLine("3. Multiplicação");
            Console.WriteLine("4. Divisão");
            Console.WriteLine("0. Sair");

            var opcao = Console.ReadLine();
            if (opcao == "0") break;

            try
            {
                var a = LerNumero("Digite o primeiro número: ");
                var b = LerNumero("Digite o segundo número: ");
                var resultado = opcao switch
                {
                    "1" => Calc.Somar(a, b),
                    "2" => Calc.Subtrair(a, b),
                    "3" => Calc.Multiplicar(a, b),
                    "4" => Calc.Dividir(a, b),
                    _ => throw new InvalidOperationException("Opção inválida.")
                };

                Console.WriteLine($"Resultado: {resultado:F2}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro: {ex.Message}");
            }
        }

        Console.WriteLine("Até mais!");
    }

    private static double LerNumero(string mensagem)
    {
        while (true)
        {
            Console.Write(mensagem);
            var input = Console.ReadLine()?.Replace(",", ".");
            if (double.TryParse(input, NumberStyles.Any, CultureInfo.InvariantCulture, out var valor))
            {
                return valor;
            }
            Console.WriteLine("Entrada inválida. Tente novamente.");
        }
    }
}

