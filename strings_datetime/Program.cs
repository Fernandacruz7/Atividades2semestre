// ============================================================================================
// funçoes e metodos de strings 

// string texto = "  C# é incrivel ";

// string t = texto.Trim();
// Console.WriteLine($"texto antes do trim: {texto}");
// Console.WriteLine($"texto apos o trim: {t}");

// string maius = texto.ToUpper(); // transforma cada caractere para caixa alta
// string minus = texto.ToLower(); // transforma cada caractere para caixa baixa

// Console.WriteLine($"maius: {maius}");
// Console.WriteLine($"minus: {minus}");

// string sub = texto.Substring(3, 4);
// Console.WriteLine($"sub: {sub}");

// int pos = texto.IndexOf("incrivel");
// Console.WriteLine($"pos: {pos}");

// bool contem = texto.Contains("C#"); //case-sensitive, ou seja: "C#" != "C#"
// Console.WriteLine($"contem: {contem}");

// string novoTexto = texto.Replace("incrivel", "fantastico");
// Console.WriteLine($"texto: {novoTexto}");

// // ============================================================================================
// // Datetime 
// // funciona como um tipo na linguagem c# 

// DateTime agora = DateTime.Now;
// Console.WriteLine($"agora {agora}");

// DateTime natal = new DateTime(2026, 12, 25);
// // DateTime evento = new DateTime(2026, 3, 14, 30, 00);

// DateTime data = new DateTime(2026, 3, 14, 30, 00);
// int ano = data.Year;
// int mes = data.Month;
// int dia = data.Day;
// int hora = data.Hour;
// int minuto = data.Minute;
// int segundo = data.Second;

// Console.WriteLine($"ano: {ano}");
// DayOfWeek diaSemana = data.DayOfWeek;
// Console.WriteLine($"dia da semana: {diaSemana}");

// string curto = agora.ToLongDateString();
// Console.WriteLine($"curto: {curto}");
// string longo = agora.ToLongDateString();
// Console.WriteLine($"longo: {longo}");

// string personalizada = agora.ToString("G");
// Console.WriteLine($"personalizada: {personalizada}");

// DateTime hoje = DateTime.Today;

// DateTime amanha = hoje.AddDays(1);
// Console.WriteLine($"amanha: {amanha}");

// DateTime mesQueVem = hoje.AddMonths(1);
// Console.WriteLine($"mesQueVem: {mesQueVem}");

// DateTime nascimento = new DateTime(1990, 5, 10);
// TimeSpan idade = hoje - nascimento;
// Console.WriteLine($"idade: {idade}");
// int anos = (int)(idade.TotalDays / 365);
// Console.WriteLine($"anos: {anos}");
// ============================================================================================


//exercicios 1

// string nome = "fernanda, gustavo";
// string rev = new string(nome.Reverse().ToArray());
// Console.WriteLine($"nome: {rev}");

//atividade 2 

// string frase = "frase esta curta";
// string[] palavras = frase.Split(" ");

// foreach (var item in palavras)
// {
//     Console.WriteLine($"{item}");
// }
// int contador = palavras.Length;
// Console.WriteLine($"{contador}");

//atividade 3 

// string nome = Console.ReadLine();
// string frase = "Gustavo é novo";
// string[] palavras = frase.Split(" ");

// foreach (var item in palavras)
// {
//     if (nome.Equals(item))
//     {
//         Console.WriteLine($"Existe");
//     }
// }

//atividade 4

// string frase = "gustavo é um lobo";
// string tudoMaiusculo = frase.ToUpper().Replace(" ", "");
// Console.WriteLine($"{tudoMaiusculo}");

//atividade 5

// string alimento = "Arroz, Feijão, Batata";
// string a = alimento.Replace(", ", " ");
// string[] ali = a.Split(" ");
// foreach (var item in ali)
// {
//     Console.WriteLine($"{item} ");
// }

//atividade 6

// Console.Write("Digite o dia: ");
// string diaStr = Console.ReadLine();

// Console.Write("Digite o mês: ");
// string mesStr = Console.ReadLine();

// Console.Write("Digite o ano: ");
// string anoStr = Console.ReadLine();

// int dia = int.Parse(diaStr);
// int mes = int.Parse(mesStr);
// int ano = int.Parse(anoStr);

// DateTime nascimento = new DateTime(ano, mes, dia);
// DateTime hoje = DateTime.Today;

// int idade = hoje.Year - nascimento.Year;

// if (hoje < nascimento.AddYears(idade))
// {
//     idade--;
// }

// Console.WriteLine($"Idade: {idade} anos");


//atividade 7

// Console.Write("Digite o dia: ");
// string diaStr = Console.ReadLine();

// Console.Write("Digite o mês: ");
// string mesStr = Console.ReadLine();

// Console.Write("Digite o ano: ");
// string anoStr = Console.ReadLine();

// // Convertendo para int
// int dia = int.Parse(diaStr);
// int mes = int.Parse(mesStr);
// int ano = int.Parse(anoStr);

// DateTime hoje = DateTime.Today;
// DateTime futuro = new DateTime(ano, mes, dia);

// int diasFaltando = (futuro - hoje).Days;

// Console.WriteLine($"Faltam {diasFaltando} dias");

//atividade 8

// Console.Write("Digite uma data (dd/mm/aaaa): ");
// string dataStr = Console.ReadLine();

// DateTime data = DateTime.Parse(dataStr);

// // Verifica o dia da semana
// if (data.DayOfWeek == DayOfWeek.Saturday || data.DayOfWeek == DayOfWeek.Sunday)
// {
//     Console.WriteLine("A data cai no fim de semana");
// }
// else
// {
//     Console.WriteLine("A data cai em dia útil");
// }

//atividade 9

// Console.Write("Digite uma data (dd/mm/aaaa): ");
// string dataStr = Console.ReadLine();

// // Convertendo a string para DateTime
// DateTime data = DateTime.Parse(dataStr);

// // Adicionando 3 meses e 10 dias
// DateTime novaData = data.AddMonths(3).AddDays(10);

// // Convertendo para string formatada
// string resultado = novaData.ToString("dd/MM/yyyy");

// Console.WriteLine($"Nova data: {resultado}");

//atividade 10 

// Console.Write("Digite a primeira data (dd/mm/aaaa HH:mm): ");
// string dataStr1 = Console.ReadLine();

// Console.Write("Digite a segunda data (dd/mm/aaaa HH:mm): ");
// string dataStr2 = Console.ReadLine();

// // Convertendo para DateTime
// DateTime data1 = DateTime.Parse(dataStr1);
// DateTime data2 = DateTime.Parse(dataStr2);

// // Diferença entre as datas
// TimeSpan diferenca = data2 - data1;

// // Pegando dias, horas e minutos
// int dias = diferenca.Days;
// int horas = diferenca.Hours;
// int minutos = diferenca.Minutes;

// Console.WriteLine($"Diferença: {dias} dias, {horas} horas e {minutos} minutos");

