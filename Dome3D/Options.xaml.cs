using System.ComponentModel.Composition;
using System.Windows;

namespace NINA.Dome3D {

    [Export(typeof(ResourceDictionary))]
    partial class Options : ResourceDictionary {

        public Options() {
            InitializeComponent();
        }
    }
}
