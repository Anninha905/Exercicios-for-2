double totalBruto = 0;
double totalDescontos = 0;
double totalFinal = 0;
double preco, desconto;

for (int i = 1; i <= 10; i++)
{
    Console.Write($"Digite o preço do {i}º item: R$ ");
    preco = double.Parse(Console.ReadLine());

    totalBruto += preco;

    if (preco > 100.0)
    {
        desconto = preco * 0.10;
    }
    else
    {
        desconto = preco * 0.05;
    }

    totalDescontos += desconto;
}

totalFinal = totalBruto - totalDescontos;

Console.WriteLine("----- NOTA FISCAL DA COMPRA -----");
Console.WriteLine($"Valor total bruto: R$ {totalBruto}");
Console.WriteLine($"Total de descontos: R$ {totalDescontos}");
Console.WriteLine($"Valor final da nota fiscal: R$ {totalFinal}");