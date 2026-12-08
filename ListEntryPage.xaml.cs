using NituiAndreiLab7.Data;
using NituiAndreiLab7.Models;

namespace NituiAndreiLab7;

public partial class ListEntryPage : ContentPage
{
    private readonly ShoppingListDatabase database;

    public ListEntryPage(ShoppingListDatabase database)
    {
        InitializeComponent();
        this.database = database;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        collectionView.ItemsSource = await database.GetShopListsAsync();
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
            return;

        collectionView.SelectedItem = null;
        await Shell.Current.GoToAsync(nameof(ListPage), new ShellNavigationQueryParameters
        {
            ["ShopList"] = slist
        });
    }
}
