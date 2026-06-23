double saldoInicial;

Console.Write("Digite o valor do seu saldo: ");
saldoInicial = double.Parse(Console.ReadLine());

for (int mes = 1; mes <= 12;  mes++)
{
    saldoInicial = saldoInicial * 1.006;
    Console.WriteLine($"O saldo atualizado do mês {mes} é de: R$ {saldoInicial} ");
}