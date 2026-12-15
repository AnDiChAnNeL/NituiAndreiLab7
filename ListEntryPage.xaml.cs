using NituiAndreiLab7.Data;
using NituiAndreiLab7.Models;

namespace NituiAndreiLab7;

public partial class ListEntryPage : ContentPage
{
    private readonly IShopListService service;
    private int loadVersion;

    public ListEntryPage(IShopListService service)
    {
        this.service = service;
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
        {
            await DisplayAlertAsync(
                "Fără conexiune",
                "Verificați conexiunea la internet.",
                "OK");
            return;
        }

        await LoadListsAsync();
    }

    private async void OnSearchTextChanged(object? sender, TextChangedEventArgs e)
    {
        if (collectionView is not null)
        {
            await LoadListsAsync();
        }
    }

    private async void OnListsRefreshing(object? sender, EventArgs e)
    {
        try
        {
            await LoadListsAsync();
        }
        finally
        {
            refreshView.IsRefreshing = false;
        }
    }

    private async Task LoadListsAsync()
    {
        int version = ++loadVersion;
        string text = searchBar.Text?.Trim() ?? string.Empty;

        try
        {
            var lists = text.Length == 0
                ? await service.GetShopListsAsync()
                : await service.SearchShopListsAsync(text);

            if (version == loadVersion)
            {
                collectionView.ItemsSource = lists;
            }
        }
        catch (HttpRequestException ex)
        {
            if (version == loadVersion)
            {
                await DisplayAlertAsync(
                    "Eroare",
                    $"Listele nu au putut fi încărcate: {ex.Message}",
                    "OK");
            }
        }
    }

    private async void OnShopListAddedClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(ListPage), new ShellNavigationQueryParameters
        {
            ["ShopList"] = new ShopList()
        });
    }

    private async void OnSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not ShopList slist)
        {
            return;
        }

        collectionView.SelectedItem = null;

        await Shell.Current.GoToAsync(nameof(ListPage), new ShellNavigationQueryParameters
        {
            ["ShopList"] = slist
        });
    }
}