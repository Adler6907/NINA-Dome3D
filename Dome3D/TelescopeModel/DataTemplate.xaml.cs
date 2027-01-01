using System.ComponentModel.Composition;
using System.Windows;

namespace NINA.Dome3D.TelescopeModel {

    [Export(typeof(ResourceDictionary))]
    public partial class DataTemplate : ResourceDictionary {
        public DataTemplate() {
            InitializeComponent();
        }

        private void ToggleView(object sender, System.EventArgs args) {
            if (sender is FrameworkElement element && element.DataContext is DomeModelVM vm)
                vm.ToggleTelescopeView();
        }
    }
}
