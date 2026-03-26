using Microsoft.Maui.Controls;
using NewsApp.Models;

namespace NewsApp.Pages;

public partial class NewsDetailPage : ContentPage
{
    public NewsDetailPage(Article article)
    {
        InitializeComponent();

        if (article != null)
        {
            ImgNews.Source = article.Image;
            LblTitle.Text = article.Title;

            if (!string.IsNullOrWhiteSpace(article.Content))
            {
                LblContent.Text = article.Content;
            }
            else if (!string.IsNullOrWhiteSpace(article.Description))
            {
                LblContent.Text = article.Description;
            }
            else
            {
                LblContent.Text = "No content available.";
            }
        }
    }
}