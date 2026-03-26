using Microsoft.Maui.Controls;
using NewsApp.Models;
using NewsApp.Services;

namespace NewsApp.Pages;

public partial class NewsListPage : ContentPage
{
    private readonly string categoryName;
    private List<Article> articleList = new List<Article>();

    public NewsListPage(string categoryName)
    {
        InitializeComponent();

        this.categoryName = categoryName;
        Title = categoryName;
        CvNews.SelectionChanged += CvNews_SelectionChanged;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (articleList.Count == 0)
        {
            await LoadNews();
        }
    }

    private async Task LoadNews()
    {
        try
        {
            var apiService = new ApiService();
            var newsResult = await apiService.GetNews(categoryName);

            if (newsResult != null && newsResult.Articles != null)
            {
                articleList = newsResult.Articles;
                CvNews.ItemsSource = articleList;
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Unable to load news: {ex.Message}", "OK");
        }
    }

    private async void CvNews_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection == null || e.CurrentSelection.Count == 0)
            return;

        var selectedArticle = e.CurrentSelection[0] as Article;

        if (selectedArticle == null)
            return;

        await Navigation.PushAsync(new NewsDetailPage(selectedArticle));

        CvNews.SelectedItem = null;
    }
}