using vc.Gamer.Client.Maui.ViewModels;

namespace vc.Gamer.Client.Maui.Views;

/// <summary>A game screen: its introduction and how to build its view model and board from a service scope.</summary>
/// <param name="Key">Catalog game key.</param>
/// <param name="Title">Page title.</param>
/// <param name="Intro">Text shown before the session starts.</param>
/// <param name="StartText">Text of the button that starts the session.</param>
/// <param name="Create">Builds the view model and its renderer from the scope that owns the game's state.</param>
public sealed record GameScreen(
    string Key,
    string Title,
    string Intro,
    string StartText,
    Func<IServiceProvider, (IGameViewModel ViewModel, GameRenderer Renderer)> Create);
