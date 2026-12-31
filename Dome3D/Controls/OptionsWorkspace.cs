// N.I.N.A. hosts the options template in a scroll viewer which can measure
// its child with infinite height. Use its visible client area, in WPF DIPs.
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;

namespace NINA.Dome3D.Controls {
    public sealed class OptionsWorkspace : Panel {
        private FrameworkElement host;
        private Window window;

        public OptionsWorkspace() {
            Loaded+=Attach;
            Unloaded+=Detach;
            AddHandler(TextBoxBase.TextChangedEvent,new TextChangedEventHandler(FieldChanged),true);
        }

        private void FieldChanged(object sender,TextChangedEventArgs args) {
            if (IsLoaded && InternalChildren.Count==2 && args.OriginalSource is TextBox field &&
                InternalChildren[1] is SettingsPreview preview && field.DataContext==DataContext)
                preview.Edited(field);
        }

        private void Attach(object sender,RoutedEventArgs args) {
            Detach(sender,args);
            window=Window.GetWindow(this);
            for (DependencyObject p=VisualTreeHelper.GetParent(this);p!=null;p=VisualTreeHelper.GetParent(p)) {
                if (p is ScrollContentPresenter visible) { host=visible; break; }
            }
            if (host!=null) host.SizeChanged+=HostChanged;
            if (window!=null) window.SizeChanged+=HostChanged;
            InvalidateMeasure();
        }

        private void Detach(object sender,RoutedEventArgs args) {
            if (host!=null) host.SizeChanged-=HostChanged;
            if (window!=null) window.SizeChanged-=HostChanged;
            window=null;
            host=null;
        }

        private void HostChanged(object sender,SizeChangedEventArgs args) => InvalidateMeasure();

        protected override Size MeasureOverride(Size available) {
            double w=available.Width,h=available.Height;
            if (!double.IsFinite(w)) w=host?.ActualWidth>0 ? host.ActualWidth-8 : 1000;
            if (!double.IsFinite(h)) {
                h=host?.ActualHeight>0 ? host.ActualHeight : (window?.ActualHeight ?? 930)-230;
                h=Math.Max(400,h-12);
            }
            var size=new Size(Math.Max(0,w),Math.Max(0,h));
            if (InternalChildren.Count==2) {
                var layout=SettingsLayout.Regions(size);
                if (InternalChildren[0] is ScrollViewer scroll) {
                    var mode=layout.Fields.Width<490 ? ScrollBarVisibility.Auto : ScrollBarVisibility.Disabled;
                    if (scroll.HorizontalScrollBarVisibility!=mode) scroll.HorizontalScrollBarVisibility=mode;
                }
                InternalChildren[0].Measure(layout.Fields.Size);
                InternalChildren[1].Measure(layout.View.Size);
            }
            return size;
        }

        protected override Size ArrangeOverride(Size size) {
            if (InternalChildren.Count==2) {
                var layout=SettingsLayout.Regions(size);
                InternalChildren[0].Arrange(layout.Fields);
                InternalChildren[1].Arrange(layout.View);
            }
            return size;
        }
    }
}
