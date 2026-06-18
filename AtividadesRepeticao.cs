public static class AtividadesRepeticao
{
    public static void Atividade11()
    {
Console.WriteLine("Informe o número final da contagem: ");
int numeroFinal = int.Parse(Console.ReadLine()!);
Console.WriteLine("Contagem: ");
for (int i = 1; i <= numeroFinal; i++)
{
    Console.WriteLine(i);
}
    }

    public static void Atividade12()
    {
Console.WriteLine("Informe o número inicial da contagem regressiva:");
int numeroInicial = int.Parse(Console.ReadLine()!);
Console.WriteLine("Contagem regressiva:");
for (int i = numeroInicial; i >= 0; i--)
{
    Console.WriteLine(i);
}
    }

    public static void Atividade13()
    {
Console.WriteLine("Informe o número da tabuada: ");
int numero = int.Parse(Console.ReadLine()!);
for (int i = 1; i <= 10; i++)
{
    Console.WriteLine($"{numero} x {i} = {numero * i}");
}
    }
    public static void Atividade14()
    {
Console.WriteLine("Informe o primeiro valor: ");
double valor1 = Convert.ToDouble(Console.ReadLine()!);
Console.WriteLine("Informe o segundo valor: ");
double valor2 = Convert.ToDouble(Console.ReadLine()!);
Console.WriteLine("Informe o terceiro valor: ");
double valor3 = Convert.ToDouble(Console.ReadLine()!);
Console.WriteLine("Informe o quarto valor: ");
double valor4 = Convert.ToDouble(Console.ReadLine()!);
Console.WriteLine("Informe o quinto valor: ");
double valor5 = Convert.ToDouble(Console.ReadLine()!);
double media = (valor1 + valor2 + valor3 + valor4 + valor5) / 5;
Console.WriteLine("A média dos valores é: " + media);
double soma = valor1 + valor2 + valor3 + valor4 + valor5;
Console.WriteLine("A soma dos valores é: " + soma);
    }
    public static void Atividade15()
    {
int positivos = 0;
int negativos = 0;
int zeros = 0;

for (int i = 1; i <= 10; i++)
{
    Console.WriteLine("Informe um número: ");
    int numero = int.Parse(Console.ReadLine()!);

    if (numero > 0)
    {
        positivos++;
    }
    else if (numero < 0)
    {
        negativos++;
    }
    else
    {
        zeros++;
    }
}

Console.WriteLine("Quantidade de positivos: " + positivos);
Console.WriteLine("Quantidade de negativos: " + negativos);
Console.WriteLine("Quantidade de zeros: " + zeros);
    }
    public static void Atividade16()
    {
Console.WriteLine("Informe a senha: ");
int senha = int.Parse(Console.ReadLine()!);
while (senha != 1234)
{
    Console.WriteLine("Senha incorreta. Tente novamente.");
    Console.WriteLine("Informe a senha: ");
    senha = int.Parse(Console.ReadLine()!);
}
Console.WriteLine("Acesso permitido."); 
    }
    public static void Atividade17()
    {
float nota;

do
{
    Console.WriteLine("Informe uma nota de 0 a 10: ");
    nota = float.Parse(Console.ReadLine()!);

    if (nota < 0 || nota > 10)
    {
        Console.WriteLine("Nota inválida. Informe novamente.");
    }

} while (nota < 0 || nota > 10);

Console.WriteLine("Nota registrada = " + nota);
    }
    public static void Atividade18()
    {
Console.WriteLine("Informe a quantidade de clientes atendidos: ");
int clientes = int.Parse(Console.ReadLine()!);

int tempoTotal = 0;

for (int i = 1; i <= clientes; i++)
{
    Console.WriteLine("Informe o tempo do atendimento: ");
    int tempo = int.Parse(Console.ReadLine()!);

    tempoTotal = tempoTotal + tempo;
}

float tempoMedio = (float)tempoTotal / clientes;

Console.WriteLine("Tempo total de atendimento: " + tempoTotal + " minutos");
Console.WriteLine("Tempo médio por cliente: " + tempoMedio + " minutos");
    }
}