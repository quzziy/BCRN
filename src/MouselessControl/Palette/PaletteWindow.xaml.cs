using System.Windows;
using System.Windows.Input;
using System.Windows.Interop;
using MouselessControl.Interop;
using MouselessControl.Theme;

namespace MouselessControl.Palette;

/// <summary>
/// Schwebendes, randloses Palette-Fenster. Wird beim App-Start einmal
/// show/hide-zyklisiert ("pre-warmed"), damit HWND, Layout und DWM-Attribute schon
/// erzeugt sind, bevor der Nutzer den Hotkey zum ersten Mal drückt — sonst würde
/// genau dieser erste Aufruf spürbar über der 50ms-Zielzeit liegen.
/// </summary>
public partial class PaletteWindow : Window
{
    private readonly PaletteViewModel _viewModel;

    public PaletteWindow(PaletteViewModel viewModel)
    {
        _viewModel = viewModel;
        DataContext = viewModel;
        InitializeComponent();
        SourceInitialized += OnSourceInitialized;
    }

    private void OnSourceInitialized(object? sender, EventArgs e)
    {
        var hwnd = new WindowInteropHelper(this).Handle;
        var dark = ThemeHelper.IsSystemDarkTheme();

        DwmInterop.ApplyRoundedCorners(hwnd);
        DwmInterop.SetImmersiveDarkMode(hwnd, dark);
        DwmInterop.TryApplyMicaBackdrop(hwnd); // Rückgabewert bewusst ignoriert, siehe Klassenkommentar in DwmInterop

        ThemeHelper.ApplyPaletteTheme(dark, ThemeHelper.ParseAccent("#0A84FF"));
    }

    public void ShowCentered()
    {
        _viewModel.Reset();

        var workArea = MonitorHelper.GetWorkAreaForCursorDip(this);
        UpdateLayout();

        Left = workArea.Left + (workArea.Width - ActualWidth) / 2;
        Top = workArea.Top + workArea.Height * 0.22;

        Show();
        Activate();
        Keyboard.Focus(QueryBox);
        QueryBox.SelectAll();
    }

    private void OnDeactivated(object? sender, EventArgs e) => Hide();

    private void OnPreviewKeyDown(object sender, KeyEventArgs e)
    {
        switch (e.Key)
        {
            case Key.Escape:
                Hide();
                e.Handled = true;
                break;
            case Key.Enter:
                _viewModel.ExecuteSelected();
                Hide();
                e.Handled = true;
                break;
            case Key.Down:
                _viewModel.SelectedIndex++;
                e.Handled = true;
                break;
            case Key.Up:
                _viewModel.SelectedIndex--;
                e.Handled = true;
                break;
        }
    }
}
