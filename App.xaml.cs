using DesafioMatematico.Views;

namespace DesafioMatematico;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();

        MainPage = new NavigationPage(new ConfiguracaoPage());
    }
}
