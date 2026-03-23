//exercicio 1

// int numero = 2;
// for(int n = 2; n <= 10; n++)
// {
//     Console.WriteLine($"{numero} x {n} = {numero * n}");
// }


// exercicio 2

// int numero = 1;
// for(int n = 1; n <= 10; n++)
// {
//     Console.WriteLine($"{numero} x {n} = {numero * n}");
// }


//exercicio 3

// int maiorSequencia = 0;
// int sequenciaAtual = 0;

// for (int i = 0; i < 10; i++)
// {
//     Console.Write("Digite um número: ");
//     int num = int.Parse(Console.ReadLine());

//     if (num % 2 == 0)
//     {
//         sequenciaAtual++;

//         if (sequenciaAtual > maiorSequencia)
//         {
//             maiorSequencia = sequenciaAtual;
//         }
//     }
//     else
//     {
//         sequenciaAtual = 0;
//     }
// }

// Console.WriteLine("Maior sequência de números pares: " + maiorSequencia);

//exercicio 4

// for (int i = 0; i <= 100; i++)
// {


//     if (i % 3 == 0 && i % 5 == 0)
//     {
//         Console.WriteLine($" Multiplo de 3 e 5: ");

// }

// }


// exerciicio 1

// int i = 0;

//  while (i <= 50 )
//  {
//     Console.WriteLine($"{i}");
//     i += 5;

//  }

//exercicio 2

// int soma = 0;
// int num;

// Console.WriteLine("Digite um número:");
// num = int.Parse(Console.ReadLine());

// while (num != 0)
// {
//     soma += num;

//     Console.WriteLine("Digite um número:");
//     num = int.Parse(Console.ReadLine());
// }

// Console.WriteLine("Soma: " + soma);


//exercicio 3

/*double soma = 0;
int cont = 0;

while (cont < 5)

{
    Console.WriteLine("Digite um número:");
    double nota = double.Parse(Console.ReadLine());

    soma += nota;
    cont++;

}
soma = soma / cont;
Console.WriteLine("Média: " + soma);*/

//exercicio 4

int fixo = 34;
int num = 0;

while (num != fixo)
{
    Console.WriteLine("Digite um número:");
    num = int.Parse(Console.ReadLine());

    if (num < fixo)
    {
        Console.WriteLine($"Muito baixo");
    }

    else if (num > fixo)
    {
        Console.WriteLine($"Muito alto");
    }
    else
    {
        Console.WriteLine($"Ganhou");
    }
}