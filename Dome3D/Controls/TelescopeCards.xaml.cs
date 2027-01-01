using System.Collections.Generic;
using System.Windows;
using NINA.Dome3D.TelescopeModel;
using System.Windows.Controls;

namespace NINA.Dome3D.Controls {
    public partial class TelescopeCards : UserControl {
        private StackPanel panel;

        public TelescopeCards() {
            InitializeComponent();
            DataContextChanged += (sender, args) => {
                var views = args.NewValue as IReadOnlyList<TelescopeView>;
                Cards.ItemsSource = views;
                // Collapse the entire layer so the Helix control receives drag and wheel input.
                Visibility = views?.Count > 0 ? Visibility.Visible : Visibility.Collapsed;
            };
            SizeChanged += (sender, args) => ArrangeCards();
        }

        private void PanelLoaded(object sender, RoutedEventArgs e) {
            panel = (StackPanel)sender;
            ArrangeCards();
        }

        private void ArrangeCards() {
            if (panel != null)
                panel.Orientation = ActualHeight > ActualWidth * 1.15
                    ? Orientation.Vertical : Orientation.Horizontal;
        }
    }
}
