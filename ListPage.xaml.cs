using SQLite;
using System.Globalization;
using NituiAndreiLab7.Data;
using NituiAndreiLab7.Models;

namespace NituiAndreiLab7;

public partial class ListPage : ContentPage, IQueryAttributable
{
    private readonly ShoppingListDatabase database;

    public ListPage(ShoppingListDatabase database)
    {
        InitializeComponent();
        this.database = database;
        BindingContext = new ShopList();
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        BindingContext = query.TryGetValue("ShopList", out var value) && value is ShopList slist
            ? new ShopList { ID = slist.ID, Description = slist.Description, Date = slist.Date, Budget = slist.Budget }
            : new ShopList();
    }

    private async void OnSaveButtonClicked(object? sender, EventArgs e)
    {
        var slist = (ShopList)BindingContext;
        if (string.IsNullOrWhiteSpace(slist.Description))
        {
            await DisplayAlertAsync("Date incomplete", "Introduceți descrierea listei de cumpărături.", "OK");
            return;
        }

        if (!decimal.TryParse(budgetEntry.Text, NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign | NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite, CultureInfo.CurrentCulture, out decimal budget) || budget <= 0)
        {
            await DisplayAlertAsync("Buget invalid", "Introduceți un buget pozitiv.", "OK");
            return;
        }

        slist.Budget = budget;
        slist.Description = slist.Description.Trim();
        slist.Date = DateTime.Now;
        try
        {
            await database.SaveShopListAsync(slist);
            await Shell.Current.GoToAsync("..");
        }
        catch (SQLiteException ex) when (ex.Result == SQLite3.Result.Constraint)
        {
            await DisplayAlertAsync("Eroare", "Există deja o listă cu această descriere.", "OK");
        }
    }

    private async void OnDeleteButtonClicked(object? sender, EventArgs e)
    {
        var slist = (ShopList)BindingContext;
        if (slist.ID != 0)
        {
            bool confirm = await DisplayAlertAsync("Confirmare", $"Ștergeți lista „{slist.Description}”?", "Da", "Nu");
            if (!confirm)
                return;
            await database.DeleteShopListAsync(slist);
        }
        await Shell.Current.GoToAsync("..");
    }
}
