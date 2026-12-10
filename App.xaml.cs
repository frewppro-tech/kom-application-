using Microsoft.Extensions.DependencyInjection;

namespace APPLICATION_1
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            UserAppTheme = AppTheme.Light;   // винаги светла тема, за да се четат текстовете
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }
    }
}