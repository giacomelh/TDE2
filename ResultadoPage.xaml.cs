using DesafioMatematico.Models;

namespace DesafioMatematico.Views;

public partial class ResultadoPage : ContentPage
{
    public ResultadoPage(int acertos, int erros, int pontuacao, double tempoMedio, Dificuldade dificuldade)
    {
        InitializeComponent();

        int total = acertos + erros;
        double aproveitamento = 0;

        if (total > 0)
        {
            aproveitamento = (double)acertos / total;
        }

        ClassificacaoLabel.Text = Classificar(aproveitamento);
        PontuacaoLabel.Text = pontuacao + " pts";
        AcertosLabel.Text = acertos + " de " + total;
        ErrosLabel.Text = erros.ToString();
        AproveitamentoLabel.Text = aproveitamento.ToString("P0");
        TempoMedioLabel.Text = tempoMedio.ToString("F1") + " s";
        DificuldadeLabel.Text = NomeDaDificuldade(dificuldade);
    }

    private string Classificar(double aproveitamento)
    {
        if (aproveitamento >= 0.9)
        {
            return "Excelente";
        }

        if (aproveitamento >= 0.7)
        {
            return "Muito bom";
        }

        if (aproveitamento >= 0.5)
        {
            return "Regular";
        }

        return "Precisa praticar";
    }

    private string NomeDaDificuldade(Dificuldade dificuldade)
    {
        if (dificuldade == Dificuldade.Facil)
        {
            return "Facil (1-10)";
        }

        if (dificuldade == Dificuldade.Medio)
        {
            return "Medio (1-50)";
        }

        return "Dificil (1-100)";
    }

    private async void JogarNovamenteButton_Clicked(object sender, EventArgs e)
    {
        await Navigation.PopToRootAsync();
    }

    protected override bool OnBackButtonPressed()
    {
        Dispatcher.Dispatch(async () => await Navigation.PopToRootAsync());
        return true;
    }
}
