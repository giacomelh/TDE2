using DesafioMatematico.Models;

namespace DesafioMatematico.Views;

public partial class ConfiguracaoPage : ContentPage
{
    public ConfiguracaoPage()
    {
        InitializeComponent();
    }

    private async void IniciarButton_Clicked(object sender, EventArgs e)
    {
        List<Operacao> operacoes = new List<Operacao>();

        if (AdicaoCheck.IsChecked)
        {
            operacoes.Add(Operacao.Adicao);
        }

        if (SubtracaoCheck.IsChecked)
        {
            operacoes.Add(Operacao.Subtracao);
        }

        if (MultiplicacaoCheck.IsChecked)
        {
            operacoes.Add(Operacao.Multiplicacao);
        }

        if (DivisaoCheck.IsChecked)
        {
            operacoes.Add(Operacao.Divisao);
        }

        if (operacoes.Count == 0)
        {
            AvisoLabel.Text = "Marque pelo menos uma operacao para jogar.";
            AvisoLabel.IsVisible = true;
            return;
        }

        AvisoLabel.IsVisible = false;

        Dificuldade dificuldade = Dificuldade.Facil;

        if (MedioRadio.IsChecked)
        {
            dificuldade = Dificuldade.Medio;
        }
        else if (DificilRadio.IsChecked)
        {
            dificuldade = Dificuldade.Dificil;
        }

        await Navigation.PushAsync(new JogoPage(operacoes, dificuldade));
    }
}
