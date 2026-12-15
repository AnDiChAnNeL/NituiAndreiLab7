using System.Globalization;
using NituiAndreiLab7.Data;
using NituiAndreiLab7.Models;

namespace NituiAndreiLab7;

public partial class ListPage : ContentPage, IQueryAttributable
{
    private readonly IShopListService service;

    public ListPage(IShopListService service)
    {
        InitializeComponent();
        this.service = service;
        BindingContext = new ShopList();
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        BindingContext = query.TryGetValue("ShopList", out var value) && value is ShopList slist
            ? new ShopList
            {
                ID = slist.ID,
                Description = slist.Description,
                Date = slist.Date,
                Budget = slist.Budget
            }
            : new ShopList();
    }

    private async void OnSaveButtonClicked(object? sender, EventArgs e)
    {
        var slist = (ShopList)BindingContext;

        if (string.IsNullOrWhiteSpace(slist.Description))
        {
            await DisplayAlertAsync(
                "Date incomplete",
                "Introduceți descrierea listei de cumpărături.",
                "OK");
            return;
        }

        const NumberStyles budgetStyles =
            NumberStyles.AllowDecimalPoint |
            NumberStyles.AllowLeadingSign |
            NumberStyles.AllowLeadingWhite |
            NumberStyles.AllowTrailingWhite;

        if (!decimal.TryParse(
                budgetEntry.Text, budgetStyles, CultureInfo.CurrentCulture, out decimal budget)
            || budget <= 0)
        {
            await DisplayAlertAsync("Buget invalid", "Introduceți un buget pozitiv.", "OK");
            return;
        }

        slist.Budget = budget;
        slist.Description = slist.Description.Trim();
        slist.Date = DateTime.Now;

        try
        {
            await service.SaveShopListAsync(slist);
            await Shell.Current.GoToAsync("..");
        }
        catch (HttpRequestException ex)
        {
            await DisplayAlertAsync(
                "Eroare",
                $"Lista nu a putut fi salvată: {ex.Message}",
                "OK");
        }
    }

    private async void OnDeleteButtonClicked(object? sender, EventArgs e)
    {
        var slist = (ShopList)BindingContext;

        if (slist.ID != 0)
        {
            bool confirm = await DisplayAlertAsync(
                "Confirmare",
                $"Ștergeți lista „{slist.Description}”?",
                "Da",
                "Nu");

            if (!confirm)
            {
                return;
            }

            try
            {
                await service.DeleteShopListAsync(slist);
            }
            catch (HttpRequestException ex)
            {
                await DisplayAlertAsync(
                    "Eroare",
                    $"Lista nu a putut fi ștearsă: {ex.Message}",
                    "OK");
                return;
            }
        }

        await Shell.Current.GoToAsync("..");
    }
}