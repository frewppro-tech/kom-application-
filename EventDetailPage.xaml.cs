using APPLICATION_1.Services;

namespace APPLICATION_1;

public partial class EventDetailPage : ContentPage
{
    private static readonly Color Primary = Color.FromArgb("#006A60");
    private static readonly Color TextDark = Color.FromArgb("#171D1B");
    private static readonly Color BorderGray = Color.FromArgb("#BFC9C5");
    private static readonly Color DisabledBackground = Color.FromArgb("#DDE5E2");
    private static readonly Color DisabledText = Color.FromArgb("#6F7977");

    // Цветове на бутона „Назад“ (нормален / при посочване с мишка)
    private static readonly Color BackNormal = Color.FromArgb("#F4FBF8");
    private static readonly Color BackHover = Color.FromArgb("#CDE8E1");

    // САМИЯТ обект от EventStore.Events (не копие) — както при формата за редакция
    private readonly EventItem _event;

    public EventDetailPage(EventItem ev)
    {
        InitializeComponent();
        _event = ev;
        SelectTab(0);
    }

    // След редакция (или записване) се връщаме тук — четем обекта наново
    protected override void OnAppearing()
    {
        base.OnAppearing();
        Refresh();
    }

    private void Refresh()
    {
        var ev = _event;

        CategoryLabel.Text = ev.CategoryText;
        DistanceLabel.Text = $"{ev.DistanceText} от теб";
        TitleLabel.Text = ev.Title;
        DescriptionLabel.Text = ev.Description;
        DescriptionLabel.IsVisible = !string.IsNullOrWhiteSpace(ev.Description);

        DateLabel.Text = ev.FullDateText;
        DeadlineLabel.Text = ev.DeadlineText;
        SeatsLabel.Text = ev.SeatsLongText;
        OrganizerLabel.Text = $"Организатор: {ev.Organizer}";

        AddressLabel.Text = string.IsNullOrWhiteSpace(ev.Address) ? "Адресът още не е зададен." : ev.Address;

        BottomSeatsLabel.Text = ev.SeatsLongText;
        StatusLabel.Text = ev.RegistrationStatusText;
        UpdateRegisterButton();
    }

    // ---------- Бутон „Назад“ (горе вляво) ----------
    private void OnBackPointerEntered(object? sender, PointerEventArgs e)
        => BackButton.BackgroundColor = BackHover;

    private void OnBackPointerExited(object? sender, PointerEventArgs e)
        => BackButton.BackgroundColor = BackNormal;

    private async void OnBackTapped(object? sender, TappedEventArgs e)
        => await Navigation.PopAsync();

    // ---------- „✎ Редактирай“ (горе вдясно) ----------
    private async void OnEditTapped(object? sender, TappedEventArgs e)
        => await Navigation.PushAsync(new CreateEventPageEdit(_event));

    // ---------- Табове ----------
    private void OnTabTapped(object? sender, TappedEventArgs e)
    {
        if (sender is Element el && int.TryParse(el.ClassId, out var index))
            SelectTab(index);
    }

    private void SelectTab(int index)
    {
        InfoPanel.IsVisible = index == 0;
        LocationPanel.IsVisible = index == 1;

        ApplyTab(TabInfoLabel, TabInfoLine, index == 0);
        ApplyTab(TabLocationLabel, TabLocationLine, index == 1);

        static void ApplyTab(Label label, BoxView line, bool active)
        {
            label.TextColor = active ? Primary : TextDark;
            label.FontAttributes = active ? FontAttributes.Bold : FontAttributes.None;
            line.Color = active ? Primary : Colors.Transparent;
        }
    }

    // ---------- Записване ----------
    private void UpdateRegisterButton()
    {
        if (_event.IsRegistered)
        {
            RegisterButton.Text = "Записан";
            RegisterButton.IsEnabled = true;
            RegisterButton.BackgroundColor = Colors.Transparent;
            RegisterButton.TextColor = Primary;
            RegisterButton.BorderColor = BorderGray;
            RegisterButton.BorderWidth = 1;
        }
        else
        {
            bool canRegister = !_event.IsRegistrationClosed && !_event.IsFull;

            RegisterButton.Text = "Запиши се";
            RegisterButton.IsEnabled = canRegister;
            // Когато записването е затворено или няма места, бутонът е видимо сив
            RegisterButton.BackgroundColor = canRegister ? Primary : DisabledBackground;
            RegisterButton.TextColor = canRegister ? Colors.White : DisabledText;
            RegisterButton.BorderWidth = 0;
        }
    }

    private async void OnRegisterClicked(object? sender, EventArgs e)
    {
        if (_event.IsRegistered)
        {
            bool cancel = await DisplayAlertAsync("Отписване",
                                                  "Искаш ли да се отпишеш от събитието?",
                                                  "Отпиши ме", "Не");
            if (!cancel)
                return;

            _event.IsRegistered = false;
            _event.Registered = Math.Max(0, _event.Registered - 1);
        }
        else
        {
            _event.IsRegistered = true;
            _event.Registered++;
        }

        await EventStore.UpdateAsync(_event);     // трайно в SQLite
        Refresh();
    }
}