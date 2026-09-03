using DesafioMatematico.Models;

namespace DesafioMatematico.Services;

public class GeradorQuestoes
{
    private readonly Random random = new Random();
    private readonly List<Operacao> operacoes;
    private readonly Dificuldade dificuldade;

    public GeradorQuestoes(List<Operacao> operacoes, Dificuldade dificuldade)
    {
        this.operacoes = operacoes;
        this.dificuldade = dificuldade;
    }

    public Questao Gerar()
    {
        Operacao op = operacoes[random.Next(operacoes.Count)];
        int max = ValorMaximo();

        int a, b;

        switch (op)
        {
            case Operacao.Adicao:
                a = random.Next(1, max + 1);
                b = random.Next(1, max + 1);
                return new Questao(a + " + " + b, a + b);

            case Operacao.Subtracao:
                a = random.Next(1, max + 1);
                b = random.Next(1, max + 1);

                if (b > a)
                {
                    int aux = a;
                    a = b;
                    b = aux;
                }

                return new Questao(a + " - " + b, a - b);

            case Operacao.Multiplicacao:
                int limite = LimiteMultiplicacao();
                a = random.Next(2, limite + 1);
                b = random.Next(2, limite + 1);
                return new Questao(a + " x " + b, a * b);

            default:
                int divisor = random.Next(2, 11);
                int quociente = random.Next(1, LimiteQuociente() + 1);
                return new Questao((divisor * quociente) + " / " + divisor, quociente);
        }
    }

    private int ValorMaximo()
    {
        if (dificuldade == Dificuldade.Facil)
        {
            return 10;
        }

        if (dificuldade == Dificuldade.Medio)
        {
            return 50;
        }

        return 100;
    }

    private int LimiteMultiplicacao()
    {
        if (dificuldade == Dificuldade.Facil)
        {
            return 10;
        }

        if (dificuldade == Dificuldade.Medio)
        {
            return 15;
        }

        return 20;
    }

    private int LimiteQuociente()
    {
        if (dificuldade == Dificuldade.Facil)
        {
            return 10;
        }

        if (dificuldade == Dificuldade.Medio)
        {
            return 15;
        }

        return 20;
    }
}
