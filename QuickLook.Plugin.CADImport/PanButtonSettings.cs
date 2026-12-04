// Copyright © 2017-2026 QL-Win Contributors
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

using QuickLook.Common.Helpers;
using System.Windows.Forms;

namespace QuickLook.Plugin.CADImport;

internal static class PanButtonSettings
{
    private const string Domain = "QuickLook.Plugin.CADImport";
    private const string Key = "PanButton";

    public static MouseButtons Get()
    {
        return SettingHelper.Get(Key, "Middle", Domain) switch
        {
            "Left" => MouseButtons.Left,
            "Right" => MouseButtons.Right,
            _ => MouseButtons.Middle,
        };
    }

    public static void Set(MouseButtons button)
    {
        if (button == MouseButtons.Left || button == MouseButtons.Middle || button == MouseButtons.Right)
            SettingHelper.Set(Key, button.ToString(), Domain);
    }
}
