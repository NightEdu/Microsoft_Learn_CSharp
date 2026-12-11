string texto = "texto" ; /*texto normal*/
char letra = 'a'; /*letra unica*/
bool verdadeiro = true; /*verdadeiro ou falso*/
int numero = 10; /* numero inteiro*/
decimal numero_decimal = 3.14m; /* numero com virgula, precisa ter m no final*/
Console.WriteLine($"string é {texto}, char é {letra}, bool é {verdadeiro}, int é {numero}, decimal é {numero_decimal}.");

Console.WriteLine("string");
Console.WriteLine(42);
Console.WriteLine(true);
/*e etc, nao precisa ter uma variavel, dependendo de como escreve ja atribui sozinha*/

Console.WriteLine("");

var cor_favorita = "azul claro";
var numero_favorito = 7;
var ceu_é_azul = true;

Console.WriteLine($"a minha cor favorita é {cor_favorita} e o numero favorito é {numero_favorito} e o ceu é azul ne? {ceu_é_azul}");

Console.WriteLine("");

/*matematica*/

Console.WriteLine(10 - 5);
Console.WriteLine(10 / 2);
Console.WriteLine(10 * 2);
Console.WriteLine(10 + 10);
Console.WriteLine(10 % 3); /*restante, 10 / 3 = 9...sobra 1 */

Console.WriteLine("");

int valor = 50;
valor = valor + 10; /*mudar variavel sem apagar a anterior*/
valor += 10; /*abreviação da de cima*/

Console.WriteLine("Que ano é hoje?");
string? ano_texto = Console.ReadLine();
int ano = Convert.ToInt32(ano_texto);
Console.WriteLine($"O proximo ano vai ser {ano + 1}");

/*tambem daria para fazer assim*/

Console.WriteLine("Que ano é hoje?");
string? ano_texto1 = Console.ReadLine();
int ano1 = Convert.ToInt32(ano_texto1);
int proximo_ano = ano1 + 1;
Console.WriteLine($"O proximo ano vai ser {proximo_ano}");

/* tem como converter para todas variaveis, decimal, int, double, string*/

int ano_parse = int.Parse(ano_texto1!);
Console.WriteLine($"ano q vem vai ser {ano_parse + 1}");

/* mesma coisa so q com comando diferente*/

/* a interrogacao depois da string é para ignorar q ele pode ser nulo no console.readline, e a ! é para garantir q nao vai ser nulo, pq o parse precisa*/

Console.WriteLine("");

int primeiro = 7;
int segundo = 2;
decimal resultado = (decimal) primeiro / (decimal) segundo;
Console.WriteLine(resultado);

Console.WriteLine("");

/*exercicio calculadora gorjeta*/

Console.WriteLine("Qual foi o valor da sua conta?");
string? valor1 = Console.ReadLine();
Console.WriteLine("Qual foi a taxa da gorjeta?");
string? taxa = Console.ReadLine();

decimal converter_valor = Convert.ToDecimal(valor1);
decimal converter_taxa = Convert.ToDecimal(taxa);

decimal taxa_calculada = converter_valor * (converter_taxa / 100);
decimal conta_final = converter_valor + taxa_calculada;

Console.WriteLine($"O valor da sua taxa foi R${taxa_calculada}");
Console.WriteLine($"O valor da conta fica R${conta_final}");

/*exercicio graus*/

Console.WriteLine("Digite o valor em Fahrenheit que você quer converter para Celsius");
string? GrausTexto = Console.ReadLine();
Decimal GrausFah = Convert.ToDecimal(GrausTexto);
decimal GrausCel = (GrausFah - 32) * 5 / 9;
Console.WriteLine($"{GrausFah}° Fahrenheit são {GrausCel}° Celsius  ");