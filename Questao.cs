namespace DesafioMatematico.Models;

public class Questao
{
    public string Enunciado { get; set; }
    public int Resposta { get; set; }

    public Questao(string enunciado, int resposta)
    {
        Enunciado = enunciado;
        Resposta = resposta;
    }
}
