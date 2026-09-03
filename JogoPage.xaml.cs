using DesafioMatematico.Models;
using DesafioMatematico.Services;

namespace DesafioMatematico.Views;

public partial class JogoPage : ContentPage
{
    private const int TotalQuestoes = 10;
    private const int TempoPorQuestao = 30;

    private readonly GeradorQuestoes gerador;
    private readonly Dificuldade dificuldade;
    private readonly IDispatcherTimer timer;

    private Questao questao = new Questao("", 0);
    private int numeroQuestao = 0;
    private int tempoRestante = TempoPorQuestao;
    private int acertos = 0;
    private int erros = 0;
    private int pontuacao = 0;
    private int tempoGasto = 0;
    private bool respondeu = false;
    private bool comecou = false;

    public JogoPage(List<Operacao> operacoes, Dificuldade dificuldade)
    {
        InitializeComponent();

        this.dificuldade = dificuldade;
        gerador = new GeradorQuestoes(operacoes, dificuldade);

        timer = Dispatcher.CreateTimer();
        timer.Interval = TimeSpan.FromSeconds(1);
        timer.Tick += Timer_Tick;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        if (comecou)
        {
            return;
        }

        comecou = true;
        ProximaQuestao();
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        timer.Stop();
    }

    private void ProximaQuestao()
    {
        questao = gerador.Gerar();
        tempoRestante = TempoPorQuestao;
        respondeu = false;

        QuestaoLabel.Text = questao.Enunciado;
        RespostaEntry.Text = "";
        RespostaEntry.IsEnabled = true;
        ResponderButton.IsEnabled = true;
        FeedbackLabel.Text = "";

        ProgressoLabel.Text = "Questao " + (numeroQuestao + 1) + " de " + TotalQuestoes;
        ProgressoBar.Progress = (double)numeroQuestao / TotalQuestoes;
        PontuacaoLabel.Text = pontuacao + " pts";

        AtualizarTempo();
        RespostaEntry.Focus();
        timer.Start();
    }

    private async void Timer_Tick(object? sender, EventArgs e)
    {
        tempoRestante = tempoRestante - 1;
        AtualizarTempo();

        if (tempoRestante <= 0)
        {
            await Responder(null);
        }
    }

    private void AtualizarTempo()
    {
        int segundos = tempoRestante;

        if (segundos < 0)
        {
            segundos = 0;
        }

        TempoLabel.Text = segundos + "s";
        TempoBar.Progress = (double)segundos / TempoPorQuestao;

        if (segundos <= 5)
        {
            TempoLabel.TextColor = Colors.Red;
            TempoBar.ProgressColor = Colors.Red;
        }
        else if (segundos <= 15)
        {
            TempoLabel.TextColor = Colors.Orange;
            TempoBar.ProgressColor = Colors.Orange;
        }
        else
        {
            TempoLabel.TextColor = Colors.Green;
            TempoBar.ProgressColor = Colors.Green;
        }
    }

    private void RespostaEntry_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (string.IsNullOrEmpty(e.NewTextValue))
        {
            return;
        }

        string numeros = "";

        foreach (char c in e.NewTextValue)
        {
            if (char.IsDigit(c))
            {
                numeros = numeros + c;
            }
        }

        if (numeros != e.NewTextValue)
        {
            RespostaEntry.Text = numeros;
        }
    }

    private async void RespostaEntry_Completed(object sender, EventArgs e)
    {
        await ConferirResposta();
    }

    private async void ResponderButton_Clicked(object sender, EventArgs e)
    {
        await ConferirResposta();
    }

    private async Task ConferirResposta()
    {
        if (respondeu)
        {
            return;
        }

        int valor;

        if (!int.TryParse(RespostaEntry.Text, out valor))
        {
            FeedbackLabel.Text = "Digite um numero para responder.";
            FeedbackLabel.TextColor = Colors.Orange;
            return;
        }

        await Responder(valor);
    }

    private async Task Responder(int? resposta)
    {
        if (respondeu)
        {
            return;
        }

        respondeu = true;
        timer.Stop();

        if (tempoRestante < 0)
        {
            tempoRestante = 0;
        }

        tempoGasto = tempoGasto + (TempoPorQuestao - tempoRestante);

        if (resposta != null && resposta == questao.Resposta)
        {
            int pontos = PontosDaDificuldade() + (tempoRestante * 2);
            pontuacao = pontuacao + pontos;
            acertos = acertos + 1;

            FeedbackLabel.Text = "Correto! +" + pontos + " pontos";
            FeedbackLabel.TextColor = Colors.Green;
        }
        else
        {
            erros = erros + 1;

            if (resposta == null)
            {
                FeedbackLabel.Text = "Tempo esgotado. Resposta: " + questao.Resposta;
            }
            else
            {
                FeedbackLabel.Text = "Errou. Resposta: " + questao.Resposta;
            }

            FeedbackLabel.TextColor = Colors.Red;
        }

        RespostaEntry.IsEnabled = false;
        ResponderButton.IsEnabled = false;

        numeroQuestao = numeroQuestao + 1;
        PontuacaoLabel.Text = pontuacao + " pts";
        ProgressoBar.Progress = (double)numeroQuestao / TotalQuestoes;

        await Task.Delay(1200);

        if (numeroQuestao >= TotalQuestoes)
        {
            double media = (double)tempoGasto / TotalQuestoes;
            await Navigation.PushAsync(new ResultadoPage(acertos, erros, pontuacao, media, dificuldade));
            return;
        }

        ProximaQuestao();
    }

    private int PontosDaDificuldade()
    {
        if (dificuldade == Dificuldade.Facil)
        {
            return 10;
        }

        if (dificuldade == Dificuldade.Medio)
        {
            return 20;
        }

        return 30;
    }
}
