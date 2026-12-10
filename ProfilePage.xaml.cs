using APPLICATION_1.Services;
using Microsoft.Maui.Storage;

namespace APPLICATION_1;

public partial class ProfilePage : ContentPage
{
    // Профилът на потребителя (използва се и при създаване на събитие като организатор)
    public const string UserName = "Петър Петров";
    public const string UserEmail = "petar.p@example.com";

    // Цветове на бутона „Назад“ (нормален / при посочване с мишка)
    private static readonly Color BackNormal = Color.FromArgb("#F4FBF8");
    private static readonly Color BackHover = Color.FromArgb("#CDE8E1");

    public ProfilePage()
    {
        InitializeComponent();

        NameLabel.Text = UserName;
        EmailLabel.Text = UserEmail;
        InitialsLabel.Text = string.Concat(UserName.Split(' ').Select(part => part[0]));

        LocationSwitch.IsToggled = Preferences.Default.Get("location_access", true);
    }

    // Зарежда събитията от базата (ако още не са) и показва броячите
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await EventStore.EnsureInitializedAsync();
        UpdateCounts();
    }

    private void UpdateCounts()
    {
        int upcoming = EventStore.Events.Count(ev => ev.IsRegistered && ev.Date >= DateTime.Now);
        RegistrationsCountLabel.Text = $"{upcoming} предстоящи";
        OrganizedCountLabel.Text = EventStore.Events.Count(ev => ev.Organizer == UserName).ToString();
    }

    // ---------- Бутон „Назад“ (горе вляво) ----------
    private void OnBackPointerEntered(object? sender, PointerEventArgs e)
        => BackButton.BackgroundColor = BackHover;

    private void OnBackPointerExited(object? sender, PointerEventArgs e)
        => BackButton.BackgroundColor = BackNormal;

    private async void OnBackTapped(object? sender, TappedEventArgs e)
        => await Navigation.PopAsync();

    // „Начален екран“ → връща до началото
    private async void OnHomeTapped(object? sender, TappedEventArgs e)
        => await Navigation.PopToRootAsync();

    private async void OnRegistrationsTapped(object? sender, TappedEventArgs e)
        => await Navigation.PushAsync(new MyRegistrationsPage());

    private async void OnOrganizedTapped(object? sender, TappedEventArgs e)
        => await DisplayAlertAsync("Събития, които организирам",
                                   "Тук ще се покажат събитията, които си създал.", "OK");

    private async void OnLanguageTapped(object? sender, TappedEventArgs e)
        => await DisplayAlertAsync("Език на интерфейса",
                                   "Засега е наличен само български.", "OK");

    private void OnLocationToggled(object? sender, ToggledEventArgs e)
        => Preferences.Default.Set("location_access", e.Value);

    private async void OnLogoutClicked(object? sender, EventArgs e)
    {
        bool confirm = await DisplayAlertAsync("Изход от акаунта",
                                               "Сигурен ли си, че искаш да излезеш?",
                                               "Изход", "Отказ");
        if (!confirm)
            return;

        await Navigation.PopToRootAsync();
    }

    private async void OnDeleteClicked(object? sender, EventArgs e)
    {
        bool confirm = await DisplayAlertAsync("Изтриване на акаунт",
                                               "Всичките ти записвания ще бъдат премахнати. Това не може да се върне.",
                                               "Изтрий", "Отказ");
        if (!confirm)
            return;

        // Демо: махаме записванията на потребителя и ги пазим в SQLite
        foreach (var ev in EventStore.Events.Where(item => item.IsRegistered).ToList())
        {
            ev.IsRegistered = false;
            ev.Registered = Math.Max(0, ev.Registered - 1);
            await EventStore.UpdateAsync(ev);
        }

        await DisplayAlertAsync("Акаунтът е изтрит", "Записванията ти са премахнати.", "OK");
        await Navigation.PopToRootAsync();
    }
}