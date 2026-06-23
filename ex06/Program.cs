double somaKwh = 0;
double consumo, mediaConsumo;

for (int i = 1; i <= 6; i++)
{
    Console.Write($"Digite o consumo do {i}º mês em kWh: ");
    consumo = double.Parse(Console.ReadLine());

    somaKwh += consumo;
}

mediaConsumo = somaKwh / 6;

if (mediaConsumo > 300)
{
    Console.WriteLine($"A média de consumo foi de: {mediaConsumo} kWh");
    Console.WriteLine("ALERTA | Alto Consumo!");
}
else
{
    Console.WriteLine($"A média de consumo foi de: {mediaConsumo} kWh");
    Console.WriteLine("Consumo Normal");
}