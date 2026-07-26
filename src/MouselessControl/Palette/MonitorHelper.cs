using System.Windows;
using System.Windows.Media;

namespace MouselessControl.Palette;

/// <summary>
/// Ermittelt den Arbeitsbereich des Monitors, auf dem sich aktuell der Mauszeiger
/// befindet, und rechnet ihn korrekt in die geräteunabhängigen Einheiten (DIP) des
/// jeweiligen Fensters um. Wichtig bei gemischten DPI-Skalierungen zwischen Monitoren
/// (z. B. 100% + 150%): eine feste Umrechnung würde die Palette auf hochskalierten
/// Monitoren falsch positionieren.
/// </summary>
internal static class MonitorHelper
{
    public static Rect GetWorkAreaForCursorDip(Window referenceWindow)
    {
        var cursorPos = System.Windows.Forms.Cursor.Position;
        var screen = System.Windows.Forms.Screen.FromPoint(cursorPos);
        var workArea = screen.WorkingArea;

        var source = PresentationSource.FromVisual(referenceWindow);
        Matrix transform = source?.CompositionTarget?.TransformFromDevice ?? Matrix.Identity;

        var topLeft = transform.Transform(new Point(workArea.Left, workArea.Top));
        var bottomRight = transform.Transform(new Point(workArea.Right, workArea.Bottom));

        return new Rect(topLeft, bottomRight);
    }
}
