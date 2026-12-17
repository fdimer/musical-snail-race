using System.IO;
using System.Windows;
using Microsoft.Web.WebView2.Core;

namespace MusicalSnailRace;

// The window is just a frame for the game: index.html, packed into the app and shown
// through Edge's WebView2. Nothing loads from the internet; any request that isn't
// for the game's own files is refused, so the game works offline and collects nothing.
public partial class MainWindow : Window
{
    // The game's files are served under this made-up address, which never leaves the PC.
    const string Host = "game.musicalsnailrace";

    public MainWindow()
    {
        InitializeComponent();
        Loaded += async (_, _) => await StartAsync();
    }

    async Task StartAsync()
    {
        // Saved scores and timing live here (in the app's own storage when installed from the Store).
        string data = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "MusicalSnailRace", "WebView2");
        CoreWebView2Environment env;
        try
        {
            env = await CoreWebView2Environment.CreateAsync(null, data);
            await View.EnsureCoreWebView2Async(env);
        }
        catch (WebView2RuntimeNotFoundException)
        {
            ShowProblem("Musical Snail Race needs Microsoft Edge WebView2, which comes with Windows 11 "
                + "and recent Windows 10. Install it from Microsoft, then open the game again.");
            return;
        }

        CoreWebView2 core = View.CoreWebView2;
        CoreWebView2Settings s = core.Settings;
        s.AreDefaultContextMenusEnabled = false;
        s.AreBrowserAcceleratorKeysEnabled = false;   // no reload, print or find: it's a game, not a browser
        s.IsStatusBarEnabled = false;
        s.IsPasswordAutosaveEnabled = false;
        s.IsGeneralAutofillEnabled = false;
        s.IsSwipeNavigationEnabled = false;
#if !DEBUG
        s.AreDevToolsEnabled = false;
#endif

        core.SetVirtualHostNameToFolderMapping(Host, Path.Combine(AppContext.BaseDirectory, "game"),
            CoreWebView2HostResourceAccessKind.Deny);

        // Refuse everything that isn't the game's own files.
        core.AddWebResourceRequestedFilter("*", CoreWebView2WebResourceContext.All);
        core.WebResourceRequested += (_, e) =>
        {
            if (!IsGame(e.Request.Uri))
                e.Response = core.Environment.CreateWebResourceResponse(null, 403, "Blocked", "");
        };
        core.NavigationStarting += (_, e) => { if (!IsGame(e.Uri)) e.Cancel = true; };
        core.NewWindowRequested += (_, e) => e.Handled = true;
        core.NavigationCompleted += (_, _) => View.Focus();   // Space works straight away

        core.Navigate($"https://{Host}/index.html");
    }

    static bool IsGame(string uri) =>
        Uri.TryCreate(uri, UriKind.Absolute, out Uri? u)
        && ((u.Scheme == "https" && u.Host.Equals(Host, StringComparison.OrdinalIgnoreCase))
            || u.Scheme == "data" || u.Scheme == "blob" || uri == "about:blank");

    void ShowProblem(string text)
    {
        View.Visibility = Visibility.Collapsed;
        Problem.Text = text;
        Problem.Visibility = Visibility.Visible;
    }
}
