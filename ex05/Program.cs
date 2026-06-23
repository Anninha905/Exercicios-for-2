int votosSim = 0, votosNao = 0, abstencoes = 0, voto;

for (int i = 1; i <= 15; i++)
{
    Console.Write($"Digite o voto do vereador {i} (1-Sim, 2-Não, 3-Abstenção): ");
    voto = int.Parse(Console.ReadLine());

    if (voto == 1)
    {
        votosSim++;
    }
    else if (voto == 2)
    {
        votosNao++;
    }
    else if (voto == 3)
    {
        abstencoes++;
    }
}

Console.WriteLine("O placar final é:");
Console.WriteLine($"Votos Sim: {votosSim}");
Console.WriteLine($"Votos Não: {votosNao}");
Console.WriteLine($"Abstenções: {abstencoes}");

if (votosSim >= 8)
{
    Console.WriteLine("O projeto foi aprovado!");
}
else
{
    Console.WriteLine("O projeto foi rejeitado!");
}