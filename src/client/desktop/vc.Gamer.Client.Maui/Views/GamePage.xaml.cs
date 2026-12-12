using vc.Gamer.Client.Maui.ViewModels;

namespace vc.Gamer.Client.Maui.Views;

public partial class GamePage : ContentPage
{
    private readonly GameScreen screen;
    private readonly IServiceScope scope;
    private readonly IGameViewModel model;
    private readonly GameRenderer renderer;
    private string? announced;

    public GamePage(GameScreen screen, IServiceScope scope)
    {
        this.screen = screen;
        this.scope = scope;
        InitializeComponent();

        (model, renderer) = screen.Create(scope.ServiceProvider);
        Title = screen.Title;
        TitleLabel.Text = screen.Title;
        IntroLabel.Text = screen.Intro;
        StartButton.Text = screen.StartText;
        SemanticProperties.SetDescription(StartButton, screen.StartText);
        model.Changed += OnModelChanged;
    }

    protected override void OnHandlerChanged()
    {
        base.OnHandlerChanged();
#if WINDOWS
        if (Handler?.PlatformView is Microsoft.UI.Xaml.UIElement element)
        {
            element.AddHandler(
                Microsoft.UI.Xaml.UIElement.KeyDownEvent,
                new Microsoft.UI.Xaml.Input.KeyEventHandler((_, args) =>
                {
                    if (args.Key == Windows.System.VirtualKey.Escape)
                    {
                        model.CancelSelection();
                    }
                }),
                true);
        }
#endif
    }

    protected override async void OnDisappearing()
    {
        base.OnDisappearing();
        model.Changed -= OnModelChanged;
        await model.DisposeAsync();
        scope.Dispose();
    }

    private async void OnStartClicked(object? sender, EventArgs e) => await model.StartAsync();

    private async void OnBackClicked(object? sender, EventArgs e) => await Navigation.PopAsync();

    private void OnModelChanged(object? sender, EventArgs e)
    {
        StartPanel.IsVisible = !model.IsStarted;
        PlayPanel.IsVisible = model.IsStarted;
        StatusLabel.Text = model.StatusLine;
        RejectionLabel.Text = model.Rejection ?? string.Empty;
        SemanticProperties.SetDescription(StatusLabel, model.StatusLine);
        Body.Content = renderer.Render();
        renderer.RestoreFocus(model.FocusKey);

        // Status and rejection are live regions in the web client; a screen reader is told of each change here.
        string message = model.Rejection ?? model.StatusLine;
        if (message != announced)
        {
            announced = message;
            SemanticScreenReader.Announce(message);
        }
    }
}
