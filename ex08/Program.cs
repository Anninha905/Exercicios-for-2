for (int i = 1; i <= 8; i++)
{
    string nomeProduto;
    int quantidade;

    Console.Write($"Digite o nome do {i}º produto: ");
    nomeProduto = Console.ReadLine();

    Console.Write($"Digite a quantidade em estoque do produto {nomeProduto}: ");
    quantidade = int.Parse(Console.ReadLine());

    if (quantidade < 5)
    {
        Console.WriteLine($"ATENÇÃO: O produto {nomeProduto} está com estoque crítico!");
    }
}