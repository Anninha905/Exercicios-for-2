double maiorTemperatura, menorTemperatura, temperatura;

Console.Write("Digite a 1ª temperatura: ");
temperatura = double.Parse(Console.ReadLine());

maiorTemperatura = temperatura;
menorTemperatura = temperatura;

for (int i = 2; i <= 8; i++)
{
    Console.Write($"Digite a {i}ª temperatura: ");
    temperatura = double.Parse(Console.ReadLine());

    if (temperatura > maiorTemperatura)
    {
        maiorTemperatura = temperatura;
    }
    if (temperatura < menorTemperatura)
    {
        menorTemperatura = temperatura;
    }
}
Console.WriteLine($"A maior temperatura registrada: {maiorTemperatura}°C");
Console.WriteLine($"A menor temperatura registrada: {menorTemperatura}°C");