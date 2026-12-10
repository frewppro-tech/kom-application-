namespace APPLICATION_1;

public partial class MapPage : ContentPage
{
    // Цветове на бутона „Назад“ (нормален / при посочване с мишка)
    private static readonly Color BackNormal = Color.FromArgb("#F4FBF8");
    private static readonly Color BackHover = Color.FromArgb("#CDE8E1");

    public MapPage()
    {
        InitializeComponent();
    }

    // ---------- Бутон „Назад“ (горе вляво) ----------
    private void OnBackPointerEntered(object? sender, PointerEventArgs e)
        => BackButton.BackgroundColor = BackHover;

    private void OnBackPointerExited(object? sender, PointerEventArgs e)
        => BackButton.BackgroundColor = BackNormal;

    private async void OnBackTapped(object? sender, TappedEventArgs e)
        => await Navigation.PopAsync();

    private async void OnMapTapped(object? sender, TappedEventArgs e)
    {
        await DisplayAlertAsync("На карта", "Тук ще се отвори картата.", "OK");
    }

    private async void OnEventTapped(object? sender, TappedEventArgs e)
    {
        await DisplayAlertAsync(
            "Събитие",
            "Нощно бягане в Борисовата градина",
            "OK");
    }
}