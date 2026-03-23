// ============================================================================================
//arrays => colecoes de dados com tamanho fixo


// int[] numero = new int[5]; //inicia os valores com 0
// string[] nomes = new string[3]; //inicia com null(nulos)
// bool[] respostas = new bool[10]; //inicia com false

// int[] pares = new int[] { 2, 4, 6, 8 };
// string[] frutas = new string[] { "maçã", "banana", "uva" };

// frutas[1] = "laranja";

// int[] idades = { 12, 15, 18 };
// int primeira = idades[0];
// Console.WriteLine($"{primeira}");

// int ultima = idades[idades.Length -1];

// Console.WriteLine($"{ultima}");


// ============================================================================================
// percorrendo arrays

// int[] notas = {7, 8, 6, 9, 10};

// for (int i = 0; i < notas.Length; i++)
// {
//     Console.WriteLine($"nota {i}: {notas[i]} ");
// }

// foreach (var nota in notas)
// {
//     Console.WriteLine($"nota: {nota}");
// }
// ============================================================================================
//listas

// List<int> valores = new List<int>();

// List<string> cidades = new List<string> {"sao paulo",  "santos", "campinas"};

// var nomes = new List<string>();
// nomes.Add("ana");
// nomes.Add("bruna");

// nomes.Insert(1, "beatriz");

// nomes.RemoveAt(1);

// int qtd = nomes.Count; //semelhante ao ponto lenght dos arrays

// foreach (var item in nomes)
// {
//     Console.WriteLine($"{item}");
// }
// ============================================================================================

//exercicio 1

// Console.WriteLine($"digite o tamanho do array");
// int n = int.Parse(Console.ReadLine());
// int [] numeros = new int [n];

// for (int i = 0; i <  n; i++)
// {
//     Console.Write($"digite outro numero");
//     numeros [i] = int.Parse(Console.ReadLine());
// }

// for (int i = n -1; i >= 0; i--)
// {
//     Console.WriteLine(numeros[i]);

// }

//exercicio 2

// int[] notas = {7, 8, 6, 9, 10};

// for (int i = 0; i < notas.Length; i++)
// {
//     double notaAtual = notas[i];
//     if (notaAtual >7)

//     {
//        Console.WriteLine(notaAtual); 
//     }
// }

//exercicio 3

// List<int> valores = new List<int>() { 10, 15, 22, 30, 31, 40 };

// for (int i = valores.Count - 1; i >= 0; i--)
// {
//     if (valores[i] % 5 == 0)
//     {
//         valores.RemoveAt(i);
//     }
// }

// foreach (int numero in valores)
// {
//     Console.WriteLine(numero);
// }

//exercicio 4

// List<string> tarefas = new List<string> { "ler", "treinar", "programar", "estudar" };

// if (tarefas.Find(item => item == "estudar") == null)
// {
//     tarefas.Insert(0, "estudar");
// }
// else
// {
//     Console.WriteLine($"Encontrado na posição {tarefas.FindIndex(item => item == "estudar")}");
// }

// Console.WriteLine($"Itens da lista");
// foreach (var item in tarefas)
// {
//     Console.WriteLine($"{item}");
// }

//exerciicio 5

// int[] array1 = new int[6];
// int[] array2 = new int[6];
// List<int> intersecao = new List<int>();

// // Preenchendo o primeiro array
// Console.WriteLine("Digite 6 números para o primeiro array:");
// for (int i = 0; i < 6; i++)
// {
//     array1[i] = int.Parse(Console.ReadLine());
// }

// // Preenchendo o segundo array
// Console.WriteLine("Digite 6 números para o segundo array:");
// for (int i = 0; i < 6; i++)
// {
//     array2[i] = int.Parse(Console.ReadLine());
// }

// // Verificando interseção
// for (int i = 0; i < array1.Length; i++)
// {
//     for (int j = 0; j < array2.Length; j++)
//     {
//         if (array1[i] == array2[j])
//         {
//             // Evita repetidos
//             if (!intersecao.Contains(array1[i]))
//             {
//                 intersecao.Add(array1[i]);
//             }
//         }
//     }
// }

// // Exibindo resultado
// Console.WriteLine("Interseção:");
// foreach (int num in intersecao)
// {
//     Console.WriteLine(num);
// }

//exercicio 6


List<int> lista1 = new List<int>();
List<int> lista2 = new List<int>();
List<int> listaFinal = new List<int>();

// Preenchendo lista 1
Console.WriteLine("Digite 5 números para a lista 1:");
for (int i = 0; i < 5; i++)
{
    lista1.Add(int.Parse(Console.ReadLine()));
}

// Preenchendo lista 2
Console.WriteLine("Digite 5 números para a lista 2:");
for (int i = 0; i < 5; i++)
{
    lista2.Add(int.Parse(Console.ReadLine()));
}

// Mesclando as listas
listaFinal.AddRange(lista1);
listaFinal.AddRange(lista2);

// Removendo duplicados
for (int i = 0; i < listaFinal.Count; i++)
{
    for (int j = i + 1; j < listaFinal.Count; j++)
    {
        if (listaFinal[i] == listaFinal[j])
        {
            listaFinal.RemoveAt(j);
            j--; // importante para não pular elementos
        }
    }
}

// Ordenando
listaFinal.Sort();

// Exibindo resultado
Console.WriteLine("Lista final:");
foreach (int num in listaFinal)
{
    Console.WriteLine(num);
}