using System.Collections.ObjectModel;
using APPLICATION_1.Services;

namespace APPLICATION_1;

public partial class EventsPageEdit : ContentPage
{
    // Името трябва да съвпада с {Binding Categories} в XAML (с главна буква).
    public List<string> Categories { get; }
    public ObservableCollection<EventItem> Events { get; }           // сочи към общата колекция
    public List<EventItem> NearbyEvents { get; private set; } = new();
    public ObservableCollection<EventItem> Filtered { get; set; }

    private string _selectedCategory = "All";                        // запомня избрания филтър

    // Цветове на бутона „Назад“ (нормален / при посочване с мишка)
    private static readonly Color BackNormal = Color.FromArgb("#F4FBF8");
    private static readonly Color BackHover = Color.FromArgb("#CDE8E1");

    public EventsPageEdit()
    {
        InitializeComponent();

        // "All" + категориите от общия EventStore
        Categories = new List<string> { "All" }.Concat(EventStore.Categories).ToList();

        Events = EventStore.Events;                                  // същият обект, не копие
        Filtered = new ObservableCollection<EventItem>();

        // При всяко добавяне/премахване в общата колекция преизчисляваме списъците
        Events.CollectionChanged += (_, _) => RefreshLists();

        RefreshLists();                                              // първоначално попълване

        // Без това {Binding Categories} няма откъде да чете данните.
        BindingContext = this;
    }

    // Зарежда събитията от SQLite (само първия път), после обновява списъците.
    // Вика се и при всяко връщане към страницата (след редакция или ново събитие).
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await EventStore.EnsureInitializedAsync();
        RefreshLists();
    }

    // Преизчислява двата списъка от общата колекция Events
    private void RefreshLists()
    {
        // "Близо до мен": по-малко от 4 km; подредени по дата
        NearbyEvents = Events.Where(ev => ev.DistanceKm < 4).OrderBy(ev => ev.Date).ToList();
        OnPropertyChanged(nameof(NearbyEvents));   // казваме на binding-а да прочете свойството отново

        // Хронологичен списък: според избраната категория
        Filtered.Clear();
        foreach (EventItem ev in Events
                     .Where(ev => _selectedCategory == "All" || ev.Category == _selectedCategory)
                     .OrderBy(ev => ev.Date))
        {
            Filtered.Add(ev);
        }
    }

    // ---------- Бутон „Назад“ (горе вляво) ----------
    private void OnBackPointerEntered(object? sender, PointerEventArgs e)
        => BackButton.BackgroundColor = BackHover;

    private void OnBackPointerExited(object? sender, PointerEventArgs e)
        => BackButton.BackgroundColor = BackNormal;

    private async void OnBackTapped(object? sender, TappedEventArgs e)
        => await Navigation.PopAsync();

    // ---------- Филтър ----------
    private void OnFilterTapped(object? sender, TappedEventArgs e)
    {
        if ((sender as BindableObject)?.BindingContext is not string selectedCategory)
            return;

        _selectedCategory = selectedCategory;   // запомняме избора
        RefreshLists();
    }

    private async void OnMapTapped(object? sender, TappedEventArgs e)
    {
        await DisplayAlertAsync(
            "На карта",
            "Тук ще се отвори картата.",
            "OK");
    }

    // Тап върху събитие: отваря страницата със събитието
    private async void OnEventTapped(object? sender, TappedEventArgs e)
    {
        if ((sender as BindableObject)?.BindingContext is not EventItem ev)
            return;

        await Navigation.PushAsync(new EventDetailPage(ev));
    }

    // Бутонът "+" — ново събитие
    private async void OnAddEventClicked(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new CreateEventPageEdit());
    }
}