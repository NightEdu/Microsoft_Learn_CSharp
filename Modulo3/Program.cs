using System.Reflection.Metadata;

Console.WriteLine("Digite um numero para comparar com o numero 5");
string? NumeroTexto = Console.ReadLine();
int numero = Convert.ToInt32(NumeroTexto);
Console.WriteLine($"o numero {numero} é igual a 5? {numero == 5}");
Console.WriteLine($"o numero {numero} é maior que 5? {numero > 5}");
Console.WriteLine($"o numero {numero} é menor que 5? {numero < 5}");
Console.WriteLine($"o numero {numero} não é igual a 5? {numero != 5}");

int valor = 10;

if (valor >= 20)
{
    Console.WriteLine("vc ganhou!");
}

else
{
     Console.WriteLine("Vc perdeu!");
}

Console.WriteLine("Digite um numero");
string? LoteriaTexto = Console.ReadLine();
int Loteria = Convert.ToInt32(LoteriaTexto);

if (Loteria >= 15)
{
    Console.WriteLine("Você ganhou um ps5");
}
else if (Loteria >= 12)
{
    Console.WriteLine("Você ganhou um ps4");
}
else if (Loteria >= 9)
{
    Console.WriteLine("Você ganhou um ps3");
}
else
{
    Console.WriteLine("Você ganhou um ps2");
}

/* entrada em festa*/

Console.WriteLine("você tem um ingresso? (Y/N)");
string? Ingresso = Console.ReadLine();
Console.WriteLine("Qual a sua idade?");
String? IdadeTexto = Console.ReadLine();
int Idade = int.Parse(IdadeTexto!);

if (Ingresso == "Y" || Ingresso == "y")
{
    if (Idade >= 18)
    {
        Console.WriteLine("Pode entrar!");
    }

    else
    {
        Console.WriteLine("Não pode entrar! Você é de menor.");
    }
}

else if (Ingresso == "N" || Ingresso == "n")
{
    Console.WriteLine("Você não tem ingresso!");
}

else
{
    Console.WriteLine("Comando errado");
}

/* ingresso outro jeito*/

int idade1 = 20;
bool ingresso1 = true;

if (idade1 >= 18 && ingresso1)
{
    Console.WriteLine("Pode entrar");
}
else
{
    Console.WriteLine("nao pode entrar");
}

/* quando pelo menos 1 serve */

bool fimdesemana = true;
bool feriado = false;

if (feriado || fimdesemana)
{
    Console.WriteLine("ta fechado o lugar");
}
else
{
    Console.WriteLine("ta aberto");
}

/* !variavel é igual variavel == true*/


/*exercicio dados*/

Random aleatorio = new Random();
int dado1 = aleatorio.Next(1,7);
int dado2 = aleatorio.Next(1,7);
int dado3 = aleatorio.Next(1,7);

Console.WriteLine($"O primeiro dado deu {dado1}");
Console.WriteLine($"O Segundo dado deu {dado2}");
Console.WriteLine($"O Terceiro dado deu {dado3}");

int soma = dado1 + dado2 + dado3;

Console.WriteLine($"A soma dos dados é {soma}");

if (dado1 == dado2 && dado2 == dado3)
{
   soma += 6;
   Console.WriteLine($"Os tres dados são iguais, bonus de 6, sua pontuação é: {soma}"); 
}
else if (dado1 == dado2 || dado1 == dado3 || dado2 == dado3)
{
    soma += 2;
    Console.WriteLine($"Dois dados são iguais, bonus de 2, sua pontuação é: {soma} ");
}
else
{
    Console.WriteLine($"Nenhum dos dados são iguais, sem bonus, sua pontuação é: {soma}");
}

if (soma >= 16)
{
    Console.WriteLine("parabens vc ganhou um carro");
}
else if (soma >= 12)
{
    Console.WriteLine("parabens vc ganhou uma moto");
}
else if (soma >= 9)
{
    Console.WriteLine("parabens vc ganhou uma bike");
}
else
{
    Console.WriteLine("parabens vc ganhou um abraço");
}

/*outro exercicio*/

Random DiasAleatorios = new Random();
int dias = DiasAleatorios.Next(0,12);
decimal bonus = 0;

if (dias > 10 )
{
    Console.WriteLine("Ta tudo certo!");
}
else if (dias > 5 )
{
    Console.WriteLine("Sua assinatura vai expirar em breve");
}
else if (dias > 1)
{
    bonus += 10; 
    Console.WriteLine($"faltam {dias} para sua assinatura expirar");
    Console.WriteLine($"De incentivo você recebeu {bonus}% de bonus");
}
else if (dias == 1)
{
    bonus += 20;
    Console.WriteLine($"Sua assinatura esta prestes a expirar! faltam {dias} para expirar ");
    Console.WriteLine($"De incentivo você recebeu {bonus}% de bonus");
}
else
{
    Console.WriteLine("sua assinatura expirou");
}

