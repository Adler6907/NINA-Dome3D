using System.ComponentModel.Composition;
using System.Windows;

namespace NINA.Dome3D.TelescopeModel {

    [Export(typeof(ResourceDictionary))]
    public partial class DataTemplate : ResourceDictionary {
        public DataTemplate() {
            InitializeComponent();
        }
    }
}
