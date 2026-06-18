public static class AtividadesCondicionais
{
    public static void Atividade01()
    {
Console.WriteLine("Informe a idade do visitante: ");
int idade = int.Parse(Console.ReadLine()!);
if (idade >= 16)
{
    Console.WriteLine("Entrada permitida");
}
else
{
    Console.WriteLine("Entrada permitida somente acompanhado de um responsável.");
}
    }

    public static void Atividade02()
    {
Console.WriteLine("Informe a nota final do aluno: ");
int nota = int.Parse(Console.ReadLine()!);
if (nota >= 7)
{
    Console.WriteLine("Aprovado");
}
else if (nota >= 5 && nota < 7)
{
    Console.WriteLine("Em recuperação");
}
else
{
    Console.WriteLine("Reprovado");
}
    }

    public static void Atividade03()
    {
Console.WriteLine("Informe a temperatura atual: ");
int temperatura = int.Parse(Console.ReadLine()!);
if (temperatura < 18)
{
    Console.WriteLine("Ambiente frio.");
}
else if (temperatura >= 18 && temperatura <= 26)
{
    Console.WriteLine("Ambiente agradável.");
}
else
{
    Console.WriteLine("Ambiente quente.");
}
    }

    public static void Atividade04()
    {
double valorCompra, desconto, valorFinal; //cria variável

        Console.Write("Informe o valor total da compra: R$ ");
        valorCompra = double.Parse(Console.ReadLine()!);

        if (valorCompra >= 200)
        {
            desconto = (valorCompra * 10) / 100;
        }
        else
        {
            desconto = 0;
        }

        valorFinal = valorCompra - desconto;

        Console.WriteLine("\nValor original: R$ " + valorCompra);
        Console.WriteLine("Desconto aplicado: R$ " + desconto);
        Console.WriteLine("Valor final: R$ " + valorFinal);
    }

    public static void Atividade05()
    {
Console.WriteLine("Informe a quantidade de tarefas concluídas: ");
int tarefas = int.Parse(Console.ReadLine()!);
if (tarefas >= 50)
{
    Console.WriteLine("Meta atingida!");
}
else
{
    Console.WriteLine("Meta não atingida.");
    tarefas = 50 - tarefas;
    Console.WriteLine("Você precisa concluir mais {0} tarefas para atingir a meta.", tarefas);
}
    }

    public static void Atividade06()
    {
Console.WriteLine("Informe a idade: ");
int idade = int.Parse(Console.ReadLine()!);
if (idade <= 11)
{
    Console.WriteLine("criança");
}
else if (idade > 11 && idade <= 17)
{
    Console.WriteLine("adolescente");
}
else if (idade >= 18 && idade <= 59)
{
    Console.WriteLine("adulto");
}
else if (idade >= 60)
{
    Console.WriteLine("idoso");
}
else
{
    Console.WriteLine("");
}
    }

    public static void Atividade07()
    {
Console.WriteLine("Informe o primeiro número: ");
int num1 = int.Parse(Console.ReadLine()!);
Console.WriteLine("Informe o segundo número: ");
int num2 = int.Parse(Console.ReadLine()!);
if (num1 > num2)
{
    Console.WriteLine($"O primeiro número é maior");
}
else if (num2 > num1)
{
    Console.WriteLine($"O segundo número é maior");
}
else
{
    Console.WriteLine("Os números são iguais.");
}
    }

    public static void Atividade08()
    {
 Console.WriteLine("Informe a primeira pontuação: ");
    int pontuacao1 = int.Parse(Console.ReadLine()!);
    Console.WriteLine("Informe a segunda pontuação: ");
    int pontuacao2 = int.Parse(Console.ReadLine()!);
    Console.WriteLine("Informe a terceira pontuação: ");
    int pontuacao3 = int.Parse(Console.ReadLine()!);

    if (pontuacao1 > pontuacao2 && pontuacao1 > pontuacao3)
    {
 Console.WriteLine("A maior pontuação é: " + pontuacao1);
    }
    else if (pontuacao2 > pontuacao1 && pontuacao2 > pontuacao3)
    {
        Console.WriteLine("A maior pontuação é: " + pontuacao2);
    }
    else if (pontuacao3 > pontuacao1 && pontuacao3 > pontuacao2)
    {
        Console.WriteLine("A maior pontuação é: " + pontuacao3);
    }
    else
    {
        Console.WriteLine("As três pontuações são iguais.");
    }
    }

    public static void Atividade09()
    {
Console.WriteLine("Informe um número inteiro: ");
int numero = int.Parse(Console.ReadLine()!);
if (numero % 2 == 0)
{
    Console.WriteLine("O número é par.");
}
else
{
    Console.WriteLine("O número é ímpar.");
}
    }

    public static void Atividade10()
    {
Console.WriteLine("Informe a idade do passageiro: ");
int idade = int.Parse(Console.ReadLine()!);
Console.WriteLine("Informe o valor normal da passagem: ");
double valorPassagem = double.Parse(Console.ReadLine()!);
if (idade <= 5)
{
    Console.WriteLine("Valor a pagar: R$0,00.");
}
else if (idade >= 60) 
{
    double valorDesconto = valorPassagem * 0.5;
    double valorFinal = valorPassagem - valorDesconto;
    Console.WriteLine($"Valor a pagar: R${valorFinal:F2}.");
}
else
{
    Console.WriteLine($"Valor a pagar: R${valorPassagem:F2}.");
}
    }
}