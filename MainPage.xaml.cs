namespace NituiAndreiLab7;

public partial class MainPage : ContentPage
{
    private int count;

    public MainPage()
    {
        InitializeComponent();
    }

    private void OnCounterClicked(object? sender, EventArgs e)
    {
        count++;
        CounterBtn.Text = count == 1 ? "Clicked 1 time" : $"Clicked {count} times";
    }
}
