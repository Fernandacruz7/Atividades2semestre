// estruturas de decisao
// if / else


// int idade = 18;

// if (idade >= 18)
// {
//     Console.WriteLine($"voce é maior de idade.");

// }else
// {
//     Console.WriteLine($"voce é menor de idade.");
// }

// ============================================================================================
// if composto

// int nota = 90;

// if (nota >=60)
// {
//     Console.WriteLine($"aprovado.");

//     if (nota >= 90)
//     {
//         Console.WriteLine($"excelente desempenho");
//     }
// }else
// {
//     Console.WriteLine($"reprovado");
// }

// ============================================================================================
// else if

// int temperatura = 30;

// if (temperatura < 10)
// {
//     Console.WriteLine($"muito frio");
// }
// else if (temperatura < 25)
// {
//     Console.WriteLine($"temperatura agradavel");
// }
// else
// {
//     Console.WriteLine($"esta quente");
// }

// ============================================================================================
// switch case

// int opcao = 2;
// // string opcao = "senai"

// switch (opcao)
// {
//     case 1:
//     Console.WriteLine($"voce escolheu 1");
//     break;

//     case 2:
//     Console.WriteLine($"voce escolheu 2");
//     break;

//     case 3:
//     Console.WriteLine($"voce escolheu 3");
//     break;

//     default:
//     Console.WriteLine($"opcao invalida");
//     break;
// }

// ============================================================================================
//Exercicio 1

// int numero = 2;

// if (numero % 2 == 0)
//         {
//             Console.WriteLine("O número é PAR.");
//         }
//         else
//         {
//             Console.WriteLine("O número é ÍMPAR.");
//         }

//exercicio 2 

// Console.Write("Digite o nome de usuário: ");
// string nome = Console.ReadLine();

// Console.Write("Digite a senha: ");
// string senha = Console.ReadLine();

// if (nome == "admin" && senha == "1234")
// {
//     Console.WriteLine("Acesso permitido");
// }
// else
// {
//     Console.WriteLine("Acesso negado");
// }

//exercicio 3

// Console.WriteLine("digite um valor 1");
// int numero1 = int.Parse(Console.ReadLine());

// Console.WriteLine("digite um valor 2");
// int numero2 = int.Parse(Console.ReadLine());

// Console.WriteLine("digite um valor 3");
// int numero3 = int.Parse(Console.ReadLine());


// if (numero1 > numero2 && numero1 > numero3)
// {
//     Console.WriteLine($"O maior é numero é: {numero1}");
// }
// else if (numero2 > numero1 && numero2 > numero3)
// {

//     Console.WriteLine($"O maior é numero é: {numero2}");

// }
// else
// {
//     Console.WriteLine($"O maior é numero é: {numero3}");
// }

//exercicio 4

// Console.WriteLine("digite o grau");
// int c =  int.Parse(Console.ReadLine());

// if (c < 0 )
// {
//     Console.WriteLine("congelante");

// }

// else if (c < 15)
// {
//      Console.WriteLine("frio");
// }

// else if (c < 25)
// {
//      Console.WriteLine("agradavel");
// }

// else if (c < 35)
// {
//      Console.WriteLine("quente");
// }
// else  
// {
//      Console.WriteLine("muito quente");
// }


//exercicio 5

// Console.WriteLine("digite seu peso");
// double peso = double.Parse(Console.ReadLine());

// Console.WriteLine("digite sua altura");
// double altura = double.Parse(Console.ReadLine());

// double imc = 0;

// imc = peso / (altura * altura);

// if (imc < 18.5)
// {
//     Console.WriteLine("abaixo do peso");
// }

// else if (imc < 25)
// {
//     Console.WriteLine("normal");
// }

// else if (imc < 30)
// {
//     Console.WriteLine("sobrepeso");
// }

// else
// {
//     Console.WriteLine($"obesidade");
// }


//////////////////////////////////////////////////////////// Dia 16/03 /////////////////////////////////////////////////////////////////////

//exercicio 1 


/*int dia = 3;
switch (dia)
{
    case 1:
        Console.WriteLine("Segunda");
        break;
    case 2:
        Console.WriteLine("Terça");
        break;
        case 3:
        Console.WriteLine("Quarta");
        break;
    case 4:
        Console.WriteLine("Quinta");
        break;
        case 5:
        Console.WriteLine("Sexta");
        break;
    case 6:
        Console.WriteLine("Sabado");
        break;
        case 7:
        Console.WriteLine("Domingo");
        break;
    default:
    Console.WriteLine("Erro");
}*/


//exercicio 2

// Console.Write("Digite o primeiro número: ");
// int a = int.Parse(Console.ReadLine());

// Console.Write("Digite o segundo número: ");
// int b = int.Parse(Console.ReadLine());

// Console.WriteLine("Escolha a operação:");
// Console.WriteLine("1 - Soma");
// Console.WriteLine("2 - Subtração");
// Console.WriteLine("3 - Divisão");
// Console.WriteLine("4 - Multiplicação");

// int opcao = int.Parse(Console.ReadLine());
// int resultado;

// switch (opcao)
// {
//     case 1:
//         resultado = a + b;
//         Console.WriteLine($"{a} + {b} = {resultado}");
//         break;

//     case 2:
//         resultado = a - b;
//         Console.WriteLine($"{a} - {b} = {resultado}");
//         break;

//     case 3:
//         resultado = a / b;
//         Console.WriteLine($"{a} / {b} = {resultado}");
//         break;

//     case 4:
//         resultado = a * b;
//         Console.WriteLine($"{a} * {b} = {resultado}");
//         break;

//     default:
//         Console.WriteLine("Erro");
//         break;
// }

//exercicio 1

// Console.Write("Digite o veiculo: ");
// string nome = Console.ReadLine();
// double res = 0;
// Console.Write("Digite o tempo: ");
// double tempo = double.Parse(Console.ReadLine());

// if (nome == "carro")

// {
//     if (tempo >= 600)
//     {
//         tempo = tempo / 60;
//         res = 5 * tempo;
//         res = res * 0.80;
//         Console.WriteLine($"valor acima de 10 horas: {res}");
//     }
//     else if (nome == "carro" & tempo >= 300)
//     {
//         tempo = tempo / 60;
//         res = 5 * tempo;
//         res = res * 0.90;
//         Console.WriteLine($"valor acima de 5 ate 10 horas:{res}");
//     }
//     else
//     {
//         tempo = tempo / 60;
//         res = 5 * tempo;
//         Console.WriteLine($"{res}");
//     }
// }

// if (nome == "moto")
// {
//     if (tempo >= 600)
//     {
//         tempo = tempo / 60;
//         res = 3 * tempo;
//         res = res * 0.90;
//         Console.WriteLine($"{res}");
//     }

//     else if (nome == "moto" & tempo >= 300)
//     {
//         tempo = tempo / 60;
//         res = 3 * tempo;
//         res = res * 0.80;
//         Console.WriteLine($"{res}");
//     }
//     else
//     {
//         tempo = tempo / 60;
//         res = 3 * tempo;
//         Console.WriteLine($"{res}");
//     }
// }

// if (nome == "caminhao")
// {
//     if (tempo >= 600)
//     {
//         tempo = tempo / 60;
//         res = 10 * tempo;
//         res = res * 0.90;
//         Console.WriteLine($"{res}");
//     }

//     else if (nome == "caminhao" & tempo >= 300)
//     {
//         tempo = tempo / 60;
//         res = 10 * tempo;
//         res = res * 0.80;
//         Console.WriteLine($"{res}");
//     }
//     else
//     {
//         tempo = tempo / 60;
//         res = 10 * tempo;
//         Console.WriteLine($"{res}");
//     }
// }

//exercicio2

// Console.WriteLine("Digite a profissão: ");
// string nome = Console.ReadLine();
// int Tempoo = 12;

// if (nome == "visitante")
// {
//     if (Tempoo >= 8 && Tempoo <= 18)
//     {
//         Console.WriteLine("Acesso permitido");
//     }
//     else
//     {
//         Console.WriteLine("Acesso negado");
//     }
// }


// if (nome == "funcionario")

// {
//     if (Tempoo >= 6 && Tempoo <= 22)
//     {



//         Console.WriteLine("Acesso permitido");
//     }
//     else
//     {
//         Console.WriteLine("Acesso negado");
//     }
// }


// if (nome == "administrador")
// {
//     Console.WriteLine("Acesso total");
// }

//exercicio 3

// Console.Write("Digite o lado A: ");
// double ladoA = double.Parse(Console.ReadLine());

// Console.Write("Digite o lado B: ");
// double ladoB = double.Parse(Console.ReadLine());

// Console.Write("Digite o lado C: ");
// double ladoC = double.Parse(Console.ReadLine());

// if (ladoA + ladoB > ladoC && ladoA + ladoC > ladoB && ladoB + ladoC > ladoA)
// {
//     Console.WriteLine("É possível formar um triângulo.");

    
//     if (ladoA == ladoB && ladoB == ladoC)
//     {
//         Console.WriteLine("Triângulo Equilátero");
//     }
//     else if (ladoA == ladoB || ladoA == ladoC || ladoB == ladoC)
//     {
//         Console.WriteLine("Triângulo Isósceles");
//     }
//     else
//     {
//         Console.WriteLine("Triângulo Escaleno");
//     }
// }
// else
// {
//     Console.WriteLine("Não é possível formar um triângulo.");
// }