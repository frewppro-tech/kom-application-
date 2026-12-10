namespace APPLICATION_1
{
    public partial class MainPage : ContentPage
    {
        private bool _isNavigating;   // пази от двоен тап

        public MainPage()
        {
            InitializeComponent();
        }

        private async void OnTileTapped(object? sender, TappedEventArgs e)
        {
            if (_isNavigating || sender is not Border tile)
                return;

            _isNavigating = true;
            try
            {
                // „натискане“: свива се, после се връща, докато се отваря страницата
                await tile.ScaleToAsync(0.94, 80, Easing.CubicOut);
                _ = tile.ScaleToAsync(1.0, 140, Easing.CubicIn);

                switch (tile.ClassId)
                {
                    case "events": await Navigation.PushAsync(new EventsPageEdit()); break;
                    case "map": await Navigation.PushAsync(new MapPage()); break;
                    case "mine": await Navigation.PushAsync(new MyRegistrationsPage()); break;
                    case "profile": await Navigation.PushAsync(new ProfilePage()); break;
                }
            }
            finally
            {
                _isNavigating = false;
            }
        }

        // Мишка над плочката (Windows / Mac)
        private void OnTilePointerEntered(object? sender, PointerEventArgs e)
        {
            if (sender is VisualElement tile)
                _ = tile.ScaleToAsync(1.03, 120, Easing.CubicOut);
        }

        private void OnTilePointerExited(object? sender, PointerEventArgs e)
        {
            if (sender is VisualElement tile)
                _ = tile.ScaleToAsync(1.0, 120, Easing.CubicOut);
        }
    }
}