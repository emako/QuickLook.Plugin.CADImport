// Copyright © 2017-2025 QL-Win Contributors
//
// This file is part of QuickLook program.
//
// This program is free software: you can redistribute it and/or modify
// it under the terms of the GNU General Public License as published by
// the Free Software Foundation, either version 3 of the License, or
// (at your option) any later version.
//
// This program is distributed in the hope that it will be useful,
// but WITHOUT ANY WARRANTY; without even the implied warranty of
// MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
// GNU General Public License for more details.
//
// You should have received a copy of the GNU General Public License
// along with this program.  If not, see <http://www.gnu.org/licenses/>.

using CADImport.FaceModule;
using System;
using System.Windows;
using System.Windows.Forms;
using System.Windows.Media;
using UserControl = System.Windows.Controls.UserControl;

namespace QuickLook.Plugin.CADImport;

public partial class RenderPanel : UserControl, IDisposable
{
    private CADImaging cadImaging;
    private CADPictureBox cadPictBox;

    public RenderPanel()
    {
        InitializeComponent();

        cadImaging = new(cadPictBox = new CADPictureBox());
        presenter.Child = cadPictBox;

        switch (PanButtonSettings.Get())
        {
            case MouseButtons.Left:
                panLeft.IsChecked = true;
                break;
            case MouseButtons.Right:
                panRight.IsChecked = true;
                break;
            default:
                panMiddle.IsChecked = true;
                break;
        }
    }

    private void OnPanButtonChecked(object sender, RoutedEventArgs e)
    {
        MouseButtons button;
        if (ReferenceEquals(sender, panLeft))
            button = MouseButtons.Left;
        else if (ReferenceEquals(sender, panMiddle))
            button = MouseButtons.Middle;
        else if (ReferenceEquals(sender, panRight))
            button = MouseButtons.Right;
        else
            return;

        if (PanButtonSettings.Get() != button)
            PanButtonSettings.Set(button);
    }

    public void Dispose()
    {
        cadImaging?.Dispose();
        cadImaging = null;

        cadPictBox?.Dispose();
        cadPictBox = null;
    }

    public void LoadCadFile(string path)
    {
        cadImaging.LoadFile(path);
        cadPictBox.Invalidate();
    }

    public void SetTheme(bool isDark)
    {
        cadImaging.IsDark = isDark;

        panToolbar.Background = isDark
            ? new SolidColorBrush(Color.FromRgb(32, 32, 32))
            : new SolidColorBrush(Color.FromRgb(240, 240, 240));
        var foreground = isDark ? Brushes.White : Brushes.Black;
        panLabel.Foreground = foreground;
        panLeft.Foreground = foreground;
        panMiddle.Foreground = foreground;
        panRight.Foreground = foreground;
    }
}
