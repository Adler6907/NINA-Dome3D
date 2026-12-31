// Number fields own the profile binding. The slider follows their value without
// rounding typed values or writing back a coerced value when a profile loads.
using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;

namespace NINA.Dome3D.Controls {
    public sealed class DomeSlider : Slider {
        public static readonly DependencyProperty EditorProperty = DependencyProperty.Register(
            nameof(Editor), typeof(TextBox), typeof(DomeSlider),
            new PropertyMetadata(null, (d,e) => ((DomeSlider)d).Connect((TextBox)e.OldValue, (TextBox)e.NewValue)));

        public TextBox Editor {
            get => (TextBox)GetValue(EditorProperty);
            set => SetValue(EditorProperty,value);
        }

        // For settings with a gap between 0 and their first valid positive value,
        // reserve exactly one tick before that value for automatic sizing.
        public bool ZeroAtMinimum { get; set; }
        private bool syncing, dragging, pending;

        public DomeSlider() {
            IsSnapToTickEnabled = true;
            IsMoveToPointEnabled = true;
            Loaded += (sender,args) => ReadEditor();
            AddHandler(Thumb.DragStartedEvent, new DragStartedEventHandler(StartDrag), true);
            AddHandler(Thumb.DragCompletedEvent, new DragCompletedEventHandler(EndDrag), true);
        }

        private void Connect(TextBox oldBox, TextBox newBox) {
            if (oldBox != null) {
                oldBox.TextChanged -= EditorChanged;
                oldBox.PreviewKeyDown -= EditorKey;
            }
            if (newBox != null) {
                newBox.TextChanged += EditorChanged;
                newBox.PreviewKeyDown += EditorKey;
            }
            ReadEditor();
        }

        private void EditorChanged(object sender, TextChangedEventArgs e) => ReadEditor();

        private void ReadEditor() {
            if (syncing || Editor == null) return;
            pending=false;
            if (!DomeNumberConverter.TryNumber(Editor.Text,Editor.Language.GetSpecificCulture(),out double number)) return;
            if (ZeroAtMinimum && number!=0 && number<Minimum+TickFrequency) return;
            syncing=true;
            try {
                Value=Math.Clamp(number,Minimum,Maximum);
            } finally { syncing=false; }
        }

        private void EditorKey(object sender, KeyEventArgs e) {
            if (e.Key!=Key.Enter && e.Key!=Key.Escape) return;
            var binding=Editor.GetBindingExpression(TextBox.TextProperty);
            if (binding==null) return;
            if (e.Key==Key.Enter) binding.UpdateSource();
            if (e.Key==Key.Escape || !Validation.GetHasError(Editor)) {
                binding.UpdateTarget();
                ReadEditor();
                Editor.SelectAll();
            }
            e.Handled=true;
        }

        protected override void OnValueChanged(double oldValue, double newValue) {
            base.OnValueChanged(oldValue,newValue);
            if (!IsLoaded || syncing || Editor==null) return;
            double number=ZeroAtMinimum && newValue<=Minimum ? 0 : newValue;
            syncing=true;
            try {
                // Keep the text binding intact and show the draft during dragging.
                Editor.SetCurrentValue(TextBox.TextProperty,number.ToString(Editor.Language.GetSpecificCulture()));
            } finally { syncing=false; }
            if (dragging) pending=true;
            else Editor.GetBindingExpression(TextBox.TextProperty)?.UpdateSource();
        }

        private void StartDrag(object sender, DragStartedEventArgs e) {
            dragging=true;
            pending=false;
        }

        private void EndDrag(object sender, DragCompletedEventArgs e) {
            dragging=false;
            if (!pending || Editor==null) return;
            pending=false;
            var binding=Editor.GetBindingExpression(TextBox.TextProperty);
            if (e.Canceled) binding?.UpdateTarget();
            else binding?.UpdateSource();
            ReadEditor();
        }
    }

    // A profile may use English on a German Windows installation. Accept
    // either decimal mark with no digit grouping and keep profile bounds intact.
    public sealed class DomeNumberConverter : IValueConverter {
        internal static bool TryNumber(string text, CultureInfo culture, out double result) {
            if (!double.TryParse(text,NumberStyles.Float,culture,out result)) {
                if (!double.TryParse(text?.Replace(',','.'),NumberStyles.Float,CultureInfo.InvariantCulture,out result))
                    return false;
            }
            return double.IsFinite(result);
        }

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture) =>
            value is double d ? d.ToString(culture) : DependencyProperty.UnsetValue;
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
            TryNumber(value as string,culture,out double d)
                ? d : DependencyProperty.UnsetValue;
    }
}
