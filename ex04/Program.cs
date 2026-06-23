int totalVendas;
double faturamentoTotal = 0, maiorVenda = 0, valorVenda;

Console.Write("Quantas vendas foram realizadas no turno? ");
totalVendas = int.Parse(Console.ReadLine());

for (int i = 1; i <= totalVendas; i++)
{
    Console.Write($"Digite o valor da {i}ª venda: R$ ");
    valorVenda = double.Parse(Console.ReadLine());

    faturamentoTotal += valorVenda;

    if (valorVenda > maiorVenda)
    {
        maiorVenda = valorVenda;
    }
}

Console.WriteLine("----- RESULTADO -----");
Console.WriteLine($"O faturamento total é de: R$ {faturamentoTotal}");
Console.WriteLine($"A maior venda do dia é: R$ {maiorVenda}");