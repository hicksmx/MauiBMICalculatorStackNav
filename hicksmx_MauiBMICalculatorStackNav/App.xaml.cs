namespace hicksmx_MyFirstMauiApp
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            // Use a NavigationPage as the root so we can push/pop pages (stack-based navigation)
            return new Window(new NavigationPage(new MainPage()));
        }
    }
}