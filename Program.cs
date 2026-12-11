Console.WriteLine("Hello" + " " + "World!");
Console.WriteLine("time1\ntime2"); /* fazer pular uma linha*/
Console.WriteLine("eduardo:\t19 anos"); /* fazer um espaço grande entre as palavras*/
Console.WriteLine("Caminho: C:\\users"); /* fazer uma barra invertida */
Console.WriteLine("ela é \"idiota\""); /*fazer aspas duplas*/

Console.WriteLine(""); /*pular linhas */

Console.Write("eduardo");
Console.Write(" ");/* Faz tudo ficar na mesma linha, diferente do WriteLine que pula uma linha*/
Console.Write("Rodrigues");

Console.WriteLine("");

Console.WriteLine("Qual sua cor favorita?");
String? corfavorita = Console.ReadLine();
Console.WriteLine("Que legal," + corfavorita + " tambem é minha cor favorita");

string? nome1 = "eduardo"; /* dando valor para a string */
string? nome2 ="medrado";

Console.WriteLine($"opa {nome1}, vc é mo comedia, e o {nome2} tambem"); /* se usar o $ antes das "
e colocar a variavel entre {}, nao precisa usar + */

Console.WriteLine("");

Console.WriteLine("qual a idade do eduardo");
string? idade1 = Console.ReadLine();
Console.WriteLine($"opa, o eduardo tem {idade1} anos");

Console.WriteLine("");

/* exercicio simples */

Console.WriteLine("Qual o seu nome?");
string? nameex = Console.ReadLine();
Console.WriteLine($"Ola {nameex}, seja bem vindo");


Console.WriteLine("Qual o seu nome?");
string? nome3 = Console.ReadLine();
Console.WriteLine("E a sua idade?");
string? idade = Console.ReadLine();
Console.WriteLine($"seu nome é {nome3} e sua idade é {idade}");

