public static class AtividadesSistemas
{
    public static void Atividade19()
    {
        Console.WriteLine("Informe o saldo inicial:");
        float saldo = float.Parse(Console.ReadLine()!);

        int operacao;

        do
        {
            Console.WriteLine("Escolha a operação:");
            Console.WriteLine("1 - Entrada de dinheiro");
            Console.WriteLine("2 - Saída de dinheiro");
            Console.WriteLine("3 - Encerrar");

            operacao = int.Parse(Console.ReadLine()!);

            if (operacao == 1)
            {
                Console.WriteLine("Informe o valor da movimentação:");
                float valor = float.Parse(Console.ReadLine()!);

                saldo += valor;

                Console.WriteLine("Entrada registrada. Saldo atual: R$ " + saldo);
            }
            else if (operacao == 2)
            {
                Console.WriteLine("Informe o valor da movimentação:");
                float valor = float.Parse(Console.ReadLine()!);

                if (valor <= saldo)
                {
                    saldo -= valor;
                    Console.WriteLine("Saída registrada. Saldo atual: R$ " + saldo);
                }
                else
                {
                    Console.WriteLine("Saldo insuficiente.");
                }
            }

        } while (operacao != 3);

        Console.WriteLine("Saldo final: R$ " + saldo);
    }

    public static void Atividade20()
    {
        Console.WriteLine("Informe a quantidade inicial em estoque:");
        int estoque = int.Parse(Console.ReadLine()!);

        int operacao;

        do
        {
            Console.WriteLine("\nEscolha a operação:");
            Console.WriteLine("1 - Entrada de produtos");
            Console.WriteLine("2 - Saída de produtos");
            Console.WriteLine("3 - Consultar estoque");
            Console.WriteLine("4 - Encerrar");

            operacao = int.Parse(Console.ReadLine()!);

            if (operacao == 1)
            {
                Console.WriteLine("Informe a quantidade movimentada:");
                int quantidade = int.Parse(Console.ReadLine()!);

                estoque += quantidade;

                Console.WriteLine("Entrada registrada. Estoque atual: " + estoque);
            }
            else if (operacao == 2)
            {
                Console.WriteLine("Informe a quantidade movimentada:");
                int quantidade = int.Parse(Console.ReadLine()!);

                if (quantidade <= estoque)
                {
                    estoque -= quantidade;
                    Console.WriteLine("Saída registrada. Estoque atual: " + estoque);
                }
                else
                {
                    Console.WriteLine("Quantidade insuficiente em estoque.");
                }
            }
            else if (operacao == 3)
            {
                Console.WriteLine("Estoque atual: " + estoque);
            }
            else if (operacao != 4)
            {
                Console.WriteLine("Opção inválida!");
            }

        } while (operacao != 4);

        Console.WriteLine("Estoque final: " + estoque);
    }
}