namespace CalculadoraMaorí
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            SetTheme(AppInfo.RequestedTheme);
        }

        private void SetTheme(AppTheme theme)
        {
            if (theme == AppTheme.Dark)
                Resources.MergedDictionaries.Add((ResourceDictionary)Resources["Dark"]);
            else
                Resources.MergedDictionaries.Add((ResourceDictionary)Resources["Light"]);
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new CalculadoraMaori());
        }
    }
}