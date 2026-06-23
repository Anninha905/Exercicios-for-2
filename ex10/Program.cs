double totalReembolsado = 0.0;
double totalDoBolso = 0.0;
double gasto;

for (int i = 1; i <= 5; i++)
{
    Console.Write($"Digite o valor gasto pelo {i}º consultor: R$ ");
    gasto = double.Parse(Console.ReadLine());

    if (gasto <= 150.0)
    {
        totalReembolsado += gasto;
    }
    else
    {
        totalReembolsado += 150.0;
        totalDoBolso += (gasto - 150.0);
    }
}

Console.WriteLine("----- REEMBOLSO -----");
Console.WriteLine($"O total pago pela empresa é de: R$ {totalReembolsado}");
Console.WriteLine($"O total que os consultores pagarão do próprio bolso é: R$ {totalDoBolso}");