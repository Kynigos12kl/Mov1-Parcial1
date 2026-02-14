using Parcial1.Models;
namespace Parcial1.Pages;

public partial class NewsPage1 : ContentPage
{
    private List<NewsModel> _news = [new() { Title = "Se abre curso de automatización", 
        Summary = "El maestro xxx impartirá", FullContent = "Noticia Completa" }];
    public NewsPage1()
    {
        InitializeComponent();
        newsListView.ItemsSource = _news;
    }
}