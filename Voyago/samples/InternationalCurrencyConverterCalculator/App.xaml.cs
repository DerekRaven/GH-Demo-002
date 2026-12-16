namespace InternationalCurrencyConverterCalculator;

public sealed partial class App : Application
{
    private Window? _window;

    public App()
    {
        this.InitializeComponent();
    }

    protected override void OnLaunched(LaunchActivatedEventArgs args)
    {
        _window = new Window();
#if DEBUG
        _window.UseStudio();
#endif

        _window.Content = new MainPage();
        _window.Activate();
    }
}
