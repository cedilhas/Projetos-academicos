using System.Diagnostics.Contracts;

namespace Atividades;
class Program
{
    public static void Main(string[] args)
    {
        bool continuar = true;
        while (continuar)
        {
            Console.WriteLine("\n=== MENU DE PROGRAMAS ===\n\n");
            Console.WriteLine("1. Soma de dois números");
            Console.WriteLine("2. Média de três números");
            Console.WriteLine("3. Conversor Celsius para Fahrenheit");
            Console.WriteLine("4. Calcular área do círculo");
            Console.WriteLine("5. Verificar maioridade");
            Console.WriteLine("6. Verificar par ou ímpar");
            Console.WriteLine("7. Calculadora simples");
            Console.WriteLine("8. Verificar ano bissexto");
            Console.WriteLine("9. Verificar aprovação");
            Console.WriteLine("10. Verificar número (positivo/negativo)");
            Console.WriteLine("11. Encontrar maior número");
            Console.WriteLine("12. Verificar número primo");
            Console.WriteLine("0. Sair");
            Console.WriteLine("\n=======================");

            Console.Write("\n Escolha uma opção: ");
            string? opcaoInput = Console.ReadLine();

            Console.Clear();

            switch (opcaoInput)
            {
                case "1":
                    Program1.Run();
                    break;
                case "2":
                    Program2.Run();
                    break;
                case "3":
                    Program3.Run();
                    break;
                case "4":
                    Program4.Run();
                    break;
                case "5":
                    Program5.Run();
                    break;
                case "6":
                    Program6.Run();
                    break;
                case "7":
                    Program7.Run();
                    break;
                case "8":
                    Program8.Run();
                    break;
                case "9":
                    Program9.Run();
                    break;
                case "10":
                    Program10.Run();
                    break;
                case "11":
                    Program11.Run();
                    break;
                case "12":
                    Program12.Run();
                    break;
                case "0":
                    continuar = false;
                    Console.WriteLine("Saindo do programa...");
                    break;
                default:
                    Console.WriteLine("Opção inválida. Tente novamente.");
                    break;
            }
        }
    }
}
class Program1 //01 - Crie uma aplicação console para solicitar ao usuário dois números inteiros e exibir a soma deles. 
{
    public static void Run()
    {
        Console.WriteLine("Insira o primeiro Número:");
        int num1 = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("Insira o segundo Número:");
        int num2 = Convert.ToInt32(Console.ReadLine());

        int soma = num1 + num2;

        Console.WriteLine($"A soma dos números é: {soma}");
    }
}

class Program2 //02 - Crie uma aplicação console que solicite ao usuário três números inteiros e calcule a média aritmética.
{
    public static void Run()
    {
        Console.WriteLine("Insira o primeiro Número:");
        int num1 = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("Insira o segundo Número:");
        int num2 = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("Insira o terceiro Número:");
        int num3 = Convert.ToInt32(Console.ReadLine());

        double media = (num1 + num2 + num3) / 3.0;

        Console.WriteLine($"A média aritmética dos números é: {media}");
    }
}

class Program3 //03 - Crie uma aplicação console que receba uma temperatura em Celsius e converta para Fahrenheit (F = C * 9/5 + 32).
{
    public static void Run()
    {
        Console.WriteLine("Insira a temperatura em Celsius:");
        double celsius = Convert.ToDouble(Console.ReadLine());

        double fahrenheit = (celsius * 9 / 5) + 32;

        Console.WriteLine($"A temperatura em Fahrenheit é: {fahrenheit}");
    }
}

class Program4 //04 - Crie uma aplicação console que receba o raio de um círculo e calcule a área (A = π * r²).
{
    public static void Run()
    {
        Console.WriteLine("Insira o raio do círculo:");
        double raio = Convert.ToDouble(Console.ReadLine());

        double area = Math.PI * Math.Pow(raio, 2);

        Console.WriteLine($"A área do círculo é: {area}");
    }
}

class Program5 //05 - Crie uma aplicação console que solicite a idade de uma pessoa e informe se ela é maior de idade (idade ≥ 18).
{
    public static void Run()
    {
        Console.WriteLine("Insira sua idade:");
        int idade = Convert.ToInt32(Console.ReadLine());

        if (idade >= 18)
        {
            Console.WriteLine("Você é maior de idade.");
        }
        else
        {
            Console.WriteLine("Você é menor de idade.");
        }
    }
}

class Program6 //06 - Crie uma aplicação console que solicite um número e informe se ele é par ou ímpar.
{
    public static void Run()
    {
        Console.WriteLine("Insira um número:");
        int numero = Convert.ToInt32(Console.ReadLine());
        if (numero % 2 == 0)
        {
            Console.WriteLine("O número é par.");
        }
        else
        {
            Console.WriteLine("O número é ímpar.");
        }
    }
}

class Program7 //07 - Crie uma aplicação console que solicite dois números e um operador (+, -, *, /), e exiba o resultado. 

{
    public static void Run()
    {
        Console.WriteLine("Insira o primeiro número:");
        double num1 = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Insira o segundo número:");
        double num2 = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Insira o operador (+, -, *, /):");
        string? operadorInput = Console.ReadLine();
        string operador = operadorInput ?? "";

        double resultado;

        switch (operador)
        {
            case "+":
                resultado = num1 + num2;
                break;
            case "-":
                resultado = num1 - num2;
                break;
            case "*":
                resultado = num1 * num2;
                break;
            case "/":
                if (num2 != 0)
                {
                    resultado = num1 / num2;
                }
                else
                {
                    Console.WriteLine("Erro: Divisão por zero não é permitida.");
                    return;
                }
                break;
            default:
                Console.WriteLine("Operador inválido.");
                return;
        }

        Console.WriteLine($"O resultado é: {resultado}");
    }

}

class Program8 //08 - Crie uma aplicação console que solicite um ano e determine se ele é bissexto.

{
    public static void Run()

    {
        Console.WriteLine("Insira um ano: ");
        int ano = Convert.ToInt32(Console.ReadLine());

        bool isBissexto = (ano % 4 == 0 && ano % 100 != 0) || (ano % 400 == 0);

        if (isBissexto)
        {
            Console.WriteLine($"{ano} é um ano bissexto.");
        }
        else
        {
            Console.WriteLine($"{ano} não é um ano bissexto.");
        }
    }
}

class Program9 // Crie uma aplicação console que receba uma nota de 0 a 100 e classifique como "Aprovado" (nota ≥ 60) ou "Reprovado".
{
    public static void Run()
    {
        Console.WriteLine("Insira a nota (0 a 100): ");
        int nota = Convert.ToInt32(Console.ReadLine());
        if (nota >= 60 && nota <= 100)
        {
            Console.WriteLine("Aprovado");
        }
        else
        {
            if (nota >= 0 && nota < 60)
            {
                Console.WriteLine("Reprovado");
            }
            else
            {
                Console.WriteLine("Nota inválida. Insira um valor entre 0 e 100.");
        }
        }
    }
}

class Program10 //10 - Crie uma aplicação console que receba um número e indique se ele é positivo, negativo ou zero.

{
    public static void Run()
    {
        Console.WriteLine("Insira um número: ");
        int numero = Convert.ToInt32(Console.ReadLine());
        
        if (numero > 0)
        {
            Console.WriteLine("O Número é positivo.");
        }
        else if (numero < 0)
        {
            Console.WriteLine("O Número é negativo.");
        }
        else
        {
            Console.WriteLine("O Número é zero.");
        }
    }
}

class Program11 //11 - Crie uma aplicação console que solicite 5 números e exiba o maior deles.
{
    public static void Run()
    {
        int maior = int.MinValue;
        for (int i = 1; i <= 5; i++)
        {
            Console.WriteLine($"Insira o {i}º número:");
            int numero = Convert.ToInt32(Console.ReadLine());
            if (numero > maior)
            {
                maior = numero;
            }
        }
        Console.WriteLine($"O maior número é: {maior}");
    }
}

class Program12 //Crie uma aplicação console que determine se um número informado é primo.
{
    public static void Run()
    {
        Console.WriteLine("Insira um número: ");
        int numero = Convert.ToInt32(Console.ReadLine()); 
        
        bool isPrimo = true;
        if (numero <= 1)
        {
            isPrimo = false;
        }
        else
        {
            for (int i = 2; i <= Math.Sqrt(numero); i++)
            {
                if (numero % i == 0)
                {
                    isPrimo = false;
                    break;
                }
            }
        }
        
        Console.WriteLine(isPrimo ? 
            $"{numero} é um número primo." : 
            $"{numero} não é um número primo.");
    }
}

