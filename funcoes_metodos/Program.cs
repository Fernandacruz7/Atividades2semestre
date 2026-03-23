namespace funcoes_metodos;

// class Program
// {
//     static void Main(string[] args)
//     {
//         // int DizerOla() // assinatura da funçao /metodo
// {
//     return 1;
// }

// double peso = 65, altura = 1.75;
// double imc = peso / (altura * altura);
// Console.WriteLine($"IMC:{imc:F2}");

// Console.Write($"peso em kg:");
// double peso = double.Parse(Console.ReadLine()!);

// Console.Write($"altura (m):");
// double altura = double.Parse(Console.ReadLine()!);

// double imc = calcularIMC(peso, altura);

// Console.WriteLine($"imc: {imc:F2}");

// double calcularIMC(double peso, double altura)
// {
//     return peso / (altura * altura);
// }

// Console.WriteLine($"digite o tempo em minutos");
// int minutos = int.Parse(Console.ReadLine()!);

// int horas = minutos / 60;
// int resto = minutos % 60;

// Console.WriteLine($"{horas}h{resto:D2}");

// Console.Write("minutos: ");
// int minutos = int.Parse(Console.ReadLine()!);

// void converteMinutos(int minutos)
// {
//     // int horas = minutos / 60;
//     // int resto = minutos % 60;
//     // Console.WriteLine($"{horas}h{resto:D2}");
// }
//     converteMinutos(minutos);

//     double calcularIMC(double peso, double altura);

//     return peso / (altura * altura);

//     string classificarIMC(double imc)
//     {
//         if (imc < 18.5) return "abaixo do peso";
//         else if (imc < 25) return "peso normal";
//         else if (imc < 30) return "sobrepeso";
//         else return "obesidade";

//     }

//     Console.Write($"digite seu peso:");
//     double peso = double.Parse(Console.ReadLine()!);

//     Console.Write($"digite sua altura:");
//     double altura = double.Parse(Console.ReadLine()!);

//     double imc = calcularIMC(peso, altura);

//     string classificacao = classificarIMC(imc);
//     Console.WriteLine($"IMC:{imc:F2} - {classificacao}");

// 
//     }
// }


//exercicio 1 

class Program
{
    //     static bool EhPrimo(int numero)
    //     {
    //         if (numero < 2)
    //             return false;

    //         for (int i = 2; i * i <= numero; i++)
    //         {
    //             if (numero % i == 0)
    //                 return false;
    //         }

    //         return true;
    //     }

    //     static void Main()
    //     {
    //         Console.Write("Digite um número: ");
    //         int numero = int.Parse(Console.ReadLine());

    //         if (EhPrimo(numero))
    //             Console.WriteLine("O número é primo.");
    //         else
    //             Console.WriteLine("O número não é primo.");
    //     }
    // }


    //exercicio 2 

    // static double ConverterCelsiusParaFahrenheit(double c)
    // {
    //     return c * 1.8 + 32;
    // }

    // static void Main()
    // {
    //     double[] valores = { 0, 25, 30, 100 };

    //     foreach (double c in valores)
    //     {
    //         double f = ConverterCelsiusParaFahrenheit(c);
    //         Console.WriteLine($"{c}°C = {f:F1}°F");
    //     }
    // }

    //exercicio 3
    // static bool SenhaValida(string senha)
    // {
    //     if (string.IsNullOrEmpty(senha) || senha.Length < 6)
    //         return false;

    //     bool temDigito = false;

    //     foreach (char c in senha)
    //     {
    //         if (char.IsDigit(c))
    //         {
    //             temDigito = true;
    //             break;
    //         }
    //     }

    //     return temDigito;
    // }

    // static void Main()
    // {
    //     Console.Write("Digite uma senha: ");
    //     string senha = Console.ReadLine();

    //     if (SenhaValida(senha))
    //         Console.WriteLine("Senha válida");
    //     else
    //         Console.WriteLine("Senha inválida");
    // }

    //exercicio 4

    // Método com parâmetro opcional

    // static double AplicarDesconto(double preco, double percentual = 10)
    // {
    //     double desconto = preco * (percentual / 100);
    //     return preco - desconto;
    // }

    // static void Main()
    // {
    //     double precoOriginal = 100.0;

    //     // Teste usando o percentual padrão (10%)
    //     double precoComDescontoPadrao = AplicarDesconto(precoOriginal);

    //     // Teste informando outro percentual (20%)
    //     double precoComDescontoPersonalizado = AplicarDesconto(precoOriginal, 20);

    //     Console.WriteLine("Preço original: " + precoOriginal.ToString("C"));
    //     Console.WriteLine("Com desconto padrão (10%): " + precoComDescontoPadrao.ToString("C"));
    //     Console.WriteLine("Com desconto de 20%: " + precoComDescontoPersonalizado.ToString("C"));
    // }

    //exercicio 5

    // // Método para converter moeda

    // static double ConverterMoeda(double valor, double taxaCambio)
    // {
    //     return valor * taxaCambio;
    // }

    // static void Main()
    // {
    //     double valorEmReais = 100.0;
    //     double taxaDolar = 0.20; // Exemplo: 1 Real = 0.20 Dólar

    //     double valorConvertido = ConverterMoeda(valorEmReais, taxaDolar);

    //     Console.WriteLine("Valor em reais: " + valorEmReais.ToString("C"));
    //     Console.WriteLine("Valor convertido: " + valorConvertido.ToString("C"));
    // }
    
}




