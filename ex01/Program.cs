double soma = 0;
int defeituosas = 0;
double media, pecas;

for (int i = 1; i <= 10; i++)
{
    Console.WriteLine("Digite o diâmetro da peça...");
    pecas = double.Parse(Console.ReadLine());
    soma += pecas;
    if (pecas < 14.8 && pecas > 15.2)
    {
        defeituosas++;
    }
}

media = soma / 10;
Console.WriteLine($"O total de peças com defeito são de: {defeituosas}");
Console.WriteLine($"A média dos diâmetros das peças foi de: {media}");