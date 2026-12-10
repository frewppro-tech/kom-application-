using System.Collections.ObjectModel;
using APPLICATION_1.Services;

namespace APPLICATION_1;

public partial class MyRegistrationsPage : ContentPage
{
    // Името трябва да съвпада с {Binding Registrations} в XAML
    public ObservableCollection<EventItem> Registrations { get; } = new();

    // Цветове на бутона „Назад“ (нормален / при посочване с мишка)
    private static readonly Color BackNormal = Color.FromArgb("#F4FBF8");
    private static readonly Color BackHover = Color.FromArgb("#CDE8E1");

    public MyRegistrationsPage()
    {
        InitializeComponent();
        BindingContext = this;
    }

    // При всяко показване четем наново (записване/отписване в страницата на събитието)
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await EventStore.EnsureInitializedAsync();

        Registrations.Clear();
        foreach (var ev in EventStore.Events.Where(item => item.IsRegistered).OrderBy(item => item.Date))
            Registrations.Add(ev);

        EmptyLabel.IsVisible = Registrations.Count == 0;
    }

    // ---------- Бутон „Назад“ (горе вляво) ----------
    private void OnBackPointerEntered(object? sender, PointerEventArgs e)
        => BackButton.BackgroundColor = BackHover;

    private void OnBackPointerExited(object? sender, PointerEventArgs e)
        => BackButton.BackgroundColor = BackNormal;

    private async void OnBackTapped(object? sender, TappedEventArgs e)
        => await Navigation.PopAsync();

    private async void OnEventTapped(object? sender, TappedEventArgs e)
    {
        if ((sender as BindableObject)?.BindingContext is not EventItem ev)
            return;

        await Navigation.PushAsync(new EventDetailPage(ev));
    }
}