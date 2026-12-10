using APPLICATION_1.Services;

namespace APPLICATION_1;

public partial class CreateEventPageEdit : ContentPage
{
    private const string HintText =
        "Краят трябва да е след началото, а крайният срок за записване — не по-късно от началото.";

    // null → ново събитие; иначе → събитието, което редактираме (препратка, не копие)
    private readonly EventItem? _editing;

    private bool IsEditMode => _editing != null;

    // „+“ → new CreateEventPageEdit()
    public CreateEventPageEdit() : this(null)
    {
    }

    // „Редактирай“ → new CreateEventPageEdit(ev)
    public CreateEventPageEdit(EventItem? existing)
    {
        InitializeComponent();

        // Падащо меню с категориите (същите като във филтъра на EventsPage, без "All")
        CategoryPicker.ItemsSource = EventStore.Categories;

        _editing = existing;

        if (existing == null)
            SetNewDefaults();      // началните стойности за ново събитие
        else
            LoadFrom(existing);    // попълваме от събитието
    }

    // Началните стойности: събитие утре, записване до днес
    private void SetNewDefaults()
    {
        var today = DateTime.Today;
        foreach (var picker in new[] { StartDatePicker, EndDatePicker, DeadlineDatePicker })
            picker.MinimumDate = today;                 // първо MinimumDate, после Date

        StartDatePicker.Date = today.AddDays(1);
        EndDatePicker.Date = today.AddDays(1);
        DeadlineDatePicker.Date = today;
    }

    // Обратното на записа: четем обекта и пишем в контролите
    private void LoadFrom(EventItem ev)
    {
        var start = ev.Date;
        var end = ev.EndDate ?? ev.Date.AddHours(2);             // старите събития нямат край
        var deadline = ev.RegistrationDeadline ?? ev.Date;       // ...и нямат краен срок

        // MinimumDate не бива да е след датите на събитието — иначе DatePicker
        // тихо „премества“ миналата дата на днес и записът ще я промени.
        var minimum = new[] { DateTime.Today, start.Date, end.Date, deadline.Date }.Min();
        foreach (var picker in new[] { StartDatePicker, EndDatePicker, DeadlineDatePicker })
            picker.MinimumDate = minimum;

        TitleEntry.Text = ev.Title;
        CategoryPicker.SelectedItem = ev.Category;
        DescriptionEditor.Text = ev.Description;

        StartDatePicker.Date = start.Date;
        StartTimePicker.Time = start.TimeOfDay;
        EndDatePicker.Date = end.Date;
        EndTimePicker.Time = end.TimeOfDay;
        DeadlineDatePicker.Date = deadline.Date;
        DeadlineTimePicker.Time = deadline.TimeOfDay;

        SeatsEntry.Text = ev.Capacity?.ToString() ?? string.Empty;   // null = без ограничение → празно поле

        HeaderLabel.Text = "Редактиране";
        PublishLabel.Text = "Преглед и запис";
    }

    // ✕ горе вляво и „Отказ“ долу — връщат към предишната страница
    private async void OnBackTapped(object? sender, TappedEventArgs e) =>
        await Navigation.PopAsync();

    private async void OnCancelTapped(object? sender, TappedEventArgs e) =>
        await Navigation.PopAsync();

    // Докато няма избрана категория се вижда "Избери категория"; след избора надписът изчезва
    private void OnCategoryChanged(object? sender, EventArgs e)
    {
        CategoryPicker.Title = CategoryPicker.SelectedItem is null
            ? "Избери категория"
            : string.Empty;
    }

    // Комбинира избраната дата и час
    private static DateTime Combine(DatePicker date, TimePicker time) =>
        (date.Date ?? DateTime.Today).Date + (time.Time ?? TimeSpan.Zero);

    private bool Validate(out string error)
    {
        var start = Combine(StartDatePicker, StartTimePicker);
        var end = Combine(EndDatePicker, EndTimePicker);
        var deadline = Combine(DeadlineDatePicker, DeadlineTimePicker);

        if (string.IsNullOrWhiteSpace(TitleEntry.Text))
            error = "Въведи заглавие на събитието.";
        else if (CategoryPicker.SelectedItem is null)
            error = "Избери категория.";
        else if (!int.TryParse(SeatsEntry.Text, out var seats) || seats <= 0)
            error = "Местата трябва да са цяло число, по-голямо от 0.";
        // Ново правило само при редакция: не може да има по-малко места от вече записаните
        else if (IsEditMode && seats < _editing!.Registered)
            error = $"Вече има {_editing.Registered} записани — местата не може да са по-малко.";
        else if (end <= start)
            error = "Краят трябва да е след началото.";
        else if (deadline > start)
            error = "Крайният срок за записване не може да е по-късно от началото.";
        else
            error = string.Empty;

        return error.Length == 0;
    }

    private async void OnPublishTapped(object? sender, TappedEventArgs e)
    {
        if (!Validate(out var error))
        {
            ValidationLabel.Text = error;
            ValidationLabel.TextColor = Color.FromArgb("#BA1A1A");
            return;
        }

        // Връщаме съобщението в нормален вид
        ValidationLabel.Text = HintText;
        ValidationLabel.TextColor = (Color)Resources["OnSurfaceVariant"];

        var start = Combine(StartDatePicker, StartTimePicker);
        var end = Combine(EndDatePicker, EndTimePicker);
        var deadline = Combine(DeadlineDatePicker, DeadlineTimePicker);

        var summary =
            $"{TitleEntry.Text!.Trim()}\n" +
            $"Категория: {CategoryPicker.SelectedItem}\n" +
            $"{start:dd.MM.yyyy HH:mm} – {end:dd.MM.yyyy HH:mm}\n" +
            $"Записване до {deadline:dd.MM.yyyy HH:mm}\n" +
            $"Места: {SeatsEntry.Text}";

        // Различни текстове в диалога за ново събитие и за редакция
        string dialogTitle = IsEditMode ? "Промени в събитието" : "Преглед на събитието";
        string acceptText = IsEditMode ? "Запази" : "Публикувай";

        bool confirmed = await DisplayAlertAsync(dialogTitle, summary, acceptText, "Назад");
        if (!confirmed)
            return;

        if (IsEditMode)
        {
            // РЕДАКЦИЯ: променяме свойствата на СЪЩИЯ обект от EventStore.Events.
            // Id, DistanceKm и Registered не са във формата — остават както са.
            _editing!.Title = TitleEntry.Text!.Trim();
            _editing.Category = (string)CategoryPicker.SelectedItem!;
            _editing.Description = DescriptionEditor.Text?.Trim() ?? string.Empty;
            _editing.Date = start;
            _editing.EndDate = end;
            _editing.RegistrationDeadline = deadline;
            _editing.Capacity = int.Parse(SeatsEntry.Text!);
            _editing.Capacity = int.Parse(SeatsEntry.Text!);
            await EventStore.UpdateAsync(_editing);          // НОВО: трайно в SQLite
        }
        else
        {
            // НОВО: нов обект и добавяне в общата колекция
            var item = new EventItem
            {
                Id = Guid.NewGuid().ToString("N"),
                Title = TitleEntry.Text!.Trim(),
                Description = DescriptionEditor.Text?.Trim() ?? string.Empty,
                Category = (string)CategoryPicker.SelectedItem!,
                Date = start,
                EndDate = end,
                RegistrationDeadline = deadline,
                DistanceKm = 0,                           // ще се изчислява, когато добавим картата
                Registered = 0,
                Organizer = ProfilePage.UserName,
                Capacity = int.Parse(SeatsEntry.Text!)
            };
            await EventStore.AddAsync(item);
        }

        // И в двата случая: връщаме се — OnAppearing на EventsPageEdit преизчислява списъците
        await Navigation.PopAsync();
    }
}