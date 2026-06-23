int alunosMenores30 = 0;
int idade;
double porcentagem;

for (int i = 1; i <= 12; i++)
{
    Console.Write($"Digite a idade do {i}º aluno: ");
    idade = int.Parse(Console.ReadLine());

    if (idade < 30)
    {
        alunosMenores30++;
    }
}

porcentagem = (alunosMenores30 / 12.0) * 100;

Console.WriteLine($"O percentual total de alunos com menos de 30 anos é de: {porcentagem}%");