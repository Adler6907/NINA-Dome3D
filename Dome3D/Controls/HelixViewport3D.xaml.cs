/* Copyright(C) 2021  Rob Morgan (robert.morgan.e@gmail.com)

    This program is free software: you can redistribute it and/or modify
    it under the terms of the GNU General Public License as published
    by the Free Software Foundation, either version 3 of the License, or
    (at your option) any later version.

    This program is distributed in the hope that it will be useful,
    but WITHOUT ANY WARRANTY; without even the implied warranty of
    MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
    GNU General Public License for more details.

    You should have received a copy of the GNU General Public License
    along with this program.  If not, see <https://www.gnu.org/licenses/>.
 */
namespace NINA.Dome3D.Controls
{
    /// <summary>
    /// Interaction logic for HelixViewport3D.xaml
    /// </summary>
    public partial class HelixViewport3D
    {
        public event System.EventHandler ToggleTelescopeViewRequested;

        // Preview runs before Helix handles camera gestures. Only intercept
        // the second left click, including when it lands on a telescope card.
        private void OnViewClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (e.ClickCount < 2 || e.ClickCount % 2 != 0 || ToggleTelescopeViewRequested == null) return;
            e.Handled = true;
            ToggleTelescopeViewRequested(this, System.EventArgs.Empty);
        }

        public HelixViewport3D()
        {
            InitializeComponent();
        }
    }
}
