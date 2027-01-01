// Dome3D 0.0.3.5 - standalone WPF RGB/HSV colour picker.
// No additional NuGet dependencies; changes are committed only on OK.
using System;
using System.Globalization;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using NINA.Core.Locale;

namespace NINA.Dome3D {
    partial class Options {
        private void TubeColor_Click(object sender, RoutedEventArgs e) => ChooseColor(sender, "ModelColour");
        private void PiggyColor_Click(object sender, RoutedEventArgs e) => ChooseColor(sender, "PiggyColour");
        private void RoofColor_Click(object sender, RoutedEventArgs e) => ChooseColor(sender, "RoofColour");
        private void SecondColor_Click(object sender, RoutedEventArgs e) => ChooseColor(sender, "SecondColour");
        private void ObservatoryColor_Click(object sender, RoutedEventArgs e) => ChooseColor(sender, "ObservatoryColour");
        private void PierColor_Click(object sender, RoutedEventArgs e) => ChooseColor(sender, "PierColour");

        private void ChooseColor(object sender, string target) {
            if (!(sender is FrameworkElement element) || !(element.DataContext is Dome3DPlugin plugin)) return;
            Color current = target switch {
                "PierColour" => plugin.DomePierColor,
                "RoofColour" => plugin.DomeRoofColor,
                "PiggyColour" => plugin.DomePiggyColor,
                "SecondColour" => plugin.DomeOta2Color,
                "ObservatoryColour" => plugin.DomeObservatoryColor,
                _ => plugin.ModelColor
            };
            var picker = new DomeColorPicker(plugin.DomeText, current, plugin.DomeText[target]);
            var owner = Window.GetWindow(element);
            if (owner != null && owner.IsVisible) {
                picker.Owner = owner;
                picker.WindowStartupLocation = WindowStartupLocation.CenterOwner;
            }
            if (picker.ShowDialog() == true) {
                if (target == "PierColour") plugin.DomePierColor = picker.SelectedColor;
                else if (target == "RoofColour") plugin.DomeRoofColor = picker.SelectedColor;
                else if (target == "PiggyColour") plugin.DomePiggyColor = picker.SelectedColor;
                else if (target == "SecondColour") plugin.DomeOta2Color = picker.SelectedColor;
                else if (target == "ObservatoryColour") plugin.DomeObservatoryColor = picker.SelectedColor;
                else plugin.ModelColor = picker.SelectedColor;
            }
        }
    }

    internal sealed class DomeColorPicker : Window {
        private static readonly Brush Panel = new SolidColorBrush(Color.FromRgb(32,34,38));
        private static readonly Brush Field = new SolidColorBrush(Color.FromRgb(48,51,57));
        private static readonly Brush Ink = new SolidColorBrush(Color.FromRgb(235,238,242));
        private static readonly Brush Muted = new SolidColorBrush(Color.FromRgb(167,176,188));
        private static readonly Brush Line = new SolidColorBrush(Color.FromRgb(96,105,117));
        private static readonly Brush Accent = new SolidColorBrush(Color.FromRgb(91,153,222));
        private static readonly Brush Bad = new SolidColorBrush(Color.FromRgb(239,110,110));
        private readonly CultureInfo _culture;
        private readonly Canvas _sv = new Canvas { Width = 288, Height = 212, ClipToBounds = true, Cursor = Cursors.Cross };
        private readonly Canvas _hue = new Canvas { Width = 288, Height = 24, ClipToBounds = true, Cursor = Cursors.Hand };
        private readonly Ellipse _svOuter = new Ellipse { Width = 15, Height = 15, Stroke = Brushes.Black, StrokeThickness = 3, IsHitTestVisible = false };
        private readonly Ellipse _svInner = new Ellipse { Width = 13, Height = 13, Stroke = Brushes.White, StrokeThickness = 1.5, IsHitTestVisible = false };
        private readonly Border _hueMarker = new Border { Width = 8, Height = 24, BorderThickness = new Thickness(2), BorderBrush = Brushes.White, Background = Brushes.Transparent, IsHitTestVisible = false };
        private readonly Border _newSwatch = new Border { Height = 36, CornerRadius = new CornerRadius(3), BorderBrush = Line, BorderThickness = new Thickness(1) };
        private readonly TextBox[] _values = new TextBox[7]; // H, S, V, R, G, B, HEX
        private readonly Button _ok;
        private readonly TextBlock _error;
        private double _h, _s, _v;
        private bool _refreshing;

        internal Color SelectedColor { get; private set; }

        internal DomeColorPicker(DomeStrings t, Color current, string target) {
            _culture = t.Culture;
            Title = "Dome3D – " + target;
            WindowStartupLocation = WindowStartupLocation.CenterScreen;
            SizeToContent = SizeToContent.WidthAndHeight;
            ResizeMode = ResizeMode.NoResize;
            ShowInTaskbar = false;
            Background = Panel;
            Foreground = Ink;
            FontFamily = new FontFamily("Segoe UI");
            FontSize = 13;

            var container = new StackPanel { Margin = new Thickness(16), FlowDirection = FlowDirection.LeftToRight };
            Content = container;
            var title = Caption(target, Ink);
            title.FontSize = 16;
            title.FontWeight = FontWeights.SemiBold;
            title.Margin = new Thickness(0,0,0,12);
            container.Children.Add(title);

            var columns = new Grid();
            columns.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            columns.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            var left = new StackPanel();
            columns.Children.Add(left);
            left.Children.Add(_sv);
            _sv.ToolTip = Controls.SettingHelp.Content(t,"HSV");
            _hue.ToolTip = Controls.SettingHelp.Content(t,"H");
            // Horizontal white-to-transparent and vertical transparent-to-black
            // overlays yield an exact HSV saturation/value plane.
            var white = new Rectangle { Width = _sv.Width, Height = _sv.Height, IsHitTestVisible = false,
                Fill = new LinearGradientBrush(Colors.White, Color.FromArgb(0,255,255,255), 0) };
            var black = new Rectangle { Width = _sv.Width, Height = _sv.Height, IsHitTestVisible = false,
                Fill = new LinearGradientBrush(Color.FromArgb(0,0,0,0), Colors.Black, 90) };
            _sv.Children.Add(white);
            _sv.Children.Add(black);
            _sv.Children.Add(_svOuter);
            _sv.Children.Add(_svInner);
            _hue.Margin = new Thickness(0,12,0,12);
            var rainbow = new LinearGradientBrush { StartPoint = new Point(0,0), EndPoint = new Point(1,0) };
            for (int i=0; i<=6; i++) rainbow.GradientStops.Add(new GradientStop(FromHsv(i*60.0,1,1), i/6.0));
            _hue.Background = rainbow;
            _hue.Children.Add(_hueMarker);
            left.Children.Add(_hue);
            WireDrag(_sv, p => {
                _s = Clamp(p.X/_sv.Width,0,1);
                _v = 1-Clamp(p.Y/_sv.Height,0,1);
                Redraw();
            });
            WireDrag(_hue, p => {
                _h = Clamp(p.X/_hue.Width,0,1)*360;
                Redraw();
            });

            // Old/new swatches are kept side-by-side below the colour plane.
            var swatches = new Grid();
            swatches.ColumnDefinitions.Add(new ColumnDefinition());
            swatches.ColumnDefinitions.Add(new ColumnDefinition());
            var oldSwatch = new Border { Height = 36, CornerRadius = new CornerRadius(3), BorderBrush = Line,
                BorderThickness = new Thickness(1), Background = new SolidColorBrush(current) };
            var oldColumn = SwatchColumn(Loc.Instance["LblCurrent"], oldSwatch);
            oldColumn.Margin = new Thickness(0,0,6,0);
            swatches.Children.Add(oldColumn);
            var newColumn = SwatchColumn(Loc.Instance["LblNewValue"], _newSwatch);
            newColumn.Margin = new Thickness(6,0,0,0);
            Grid.SetColumn(newColumn,1);
            swatches.Children.Add(newColumn);
            left.Children.Add(swatches);

            var right = new StackPanel { Width = 152, Margin = new Thickness(20,0,0,0) };
            Grid.SetColumn(right,1);
            columns.Children.Add(right);
            right.Children.Add(Caption("HSV", Muted));
            AddField(right,0,"H","°");
            AddField(right,1,"S","%");
            AddField(right,2,"V","%");
            var rgbTitle = Caption("RGB",Muted);
            rgbTitle.Margin = new Thickness(0,10,0,0);
            right.Children.Add(rgbTitle);
            AddField(right,3,"R","");
            AddField(right,4,"G","");
            AddField(right,5,"B","");
            AddField(right,6,"HEX","");
            string[] topics = { "H","S","V","R","G","B","HEX" };
            for (int i=0; i<_values.Length; i++)
                _values[i].ToolTip=Controls.SettingHelp.Content(t,topics[i]);
            container.Children.Add(columns);

            _error = Caption(t["Invalid"] + " · #RRGGBB / HSV / RGB", Bad);
            _error.TextWrapping = TextWrapping.Wrap;
            _error.Width = 460;
            _error.MinHeight = 19;
            _error.Margin = new Thickness(0,10,0,0);
            _error.Visibility = Visibility.Hidden;
            container.Children.Add(_error);

            var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right,
                Margin = new Thickness(0,5,0,0) };
            _ok = MakeButton(Loc.Instance["LblOK"], true);
            _ok.IsDefault = true;
            _ok.Click += (sender,args) => { if (_ok.IsEnabled) DialogResult = true; };
            var cancel = MakeButton(Loc.Instance["LblCancel"], false);
            cancel.IsCancel = true;
            buttons.Children.Add(cancel);
            buttons.Children.Add(_ok);
            container.Children.Add(buttons);

            SetFromRgb(current);
            Redraw();
            foreach (var box in _values) box.TextChanged += FieldChanged;
        }

        private static TextBlock Caption(string text, Brush brush) =>
            new TextBlock { Text = text, Foreground = brush, VerticalAlignment = VerticalAlignment.Center };

        private static StackPanel SwatchColumn(string label, Border sample) {
            var stack = new StackPanel();
            var caption = Caption(label, Muted);
            caption.Margin = new Thickness(0,0,0,4);
            caption.TextWrapping = TextWrapping.Wrap;
            stack.Children.Add(caption);
            stack.Children.Add(sample);
            return stack;
        }

        private void AddField(StackPanel parent, int index, string label, string unit) {
            var row = new Grid { Margin = new Thickness(0,3,0,0) };
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(36) });
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1,GridUnitType.Star) });
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(22) });
            row.Children.Add(Caption(label, Ink));
            var box = new TextBox {
                // Use standard WPF textbox behaviour, independent of NINA toggle styles.
                Style = new Style(typeof(TextBox)), Background = Field, Foreground = Ink,
                BorderBrush = Line, BorderThickness = new Thickness(1),
                Padding = new Thickness(5,2,5,2), MinHeight = 25,
                VerticalContentAlignment = VerticalAlignment.Center
            };
            AutomationProperties.SetName(box, label);
            Grid.SetColumn(box,1);
            row.Children.Add(box);
            _values[index] = box;
            var units = Caption(unit, Muted);
            units.Margin = new Thickness(5,0,0,0);
            Grid.SetColumn(units,2);
            row.Children.Add(units);
            parent.Children.Add(row);
        }

        private static Button MakeButton(string caption, bool primary) =>
            new Button { Style = new Style(typeof(Button)), Content = caption, MinWidth = 94,
                MaxWidth = 220, Padding = new Thickness(13,5,13,5), Margin = new Thickness(8,0,0,0),
                Foreground = Ink, Background = primary ? Accent : Field, BorderBrush = primary ? Accent : Line,
                BorderThickness = new Thickness(1) };

        private static void WireDrag(Canvas canvas, Action<Point> update) {
            canvas.MouseLeftButtonDown += (sender,e) => {
                canvas.CaptureMouse();
                update(e.GetPosition(canvas));
                e.Handled = true;
            };
            canvas.MouseMove += (sender,e) => {
                if (canvas.IsMouseCaptured && e.LeftButton == MouseButtonState.Pressed)
                    update(e.GetPosition(canvas));
            };
            canvas.MouseLeftButtonUp += (sender,e) => {
                if (!canvas.IsMouseCaptured) return;
                update(e.GetPosition(canvas));
                canvas.ReleaseMouseCapture();
                e.Handled = true;
            };
        }

        private void FieldChanged(object sender, TextChangedEventArgs e) {
            if (_refreshing) return;
            var box = (TextBox)sender;
            int index = Array.IndexOf(_values,box);
            bool valid = false;
            if (index == 6) {
                string hex = box.Text.Trim();
                if (hex.StartsWith("#",StringComparison.Ordinal)) hex = hex.Substring(1);
                if (hex.Length == 6 && uint.TryParse(hex,NumberStyles.AllowHexSpecifier,CultureInfo.InvariantCulture,out uint rgb)) {
                    SetFromRgb(Color.FromRgb((byte)(rgb>>16),(byte)((rgb>>8)&255),(byte)(rgb&255)));
                    valid = true;
                }
            } else if (index >= 0 && index < 3) {
                if (double.TryParse(box.Text, NumberStyles.Float, _culture, out double value) &&
                    double.IsFinite(value) && value >= 0 && value <= (index==0 ? 360 : 100)) {
                    if (index == 0) _h = value;
                    else if (index == 1) _s = value/100;
                    else _v = value/100;
                    valid = true;
                }
            } else if (index >= 3 && index <= 5 && byte.TryParse(box.Text, NumberStyles.Integer, _culture,out byte component)) {
                Color c = SelectedColor;
                SetFromRgb(Color.FromRgb(index==3 ? component : c.R,index==4 ? component : c.G,index==5 ? component : c.B));
                valid = true;
            }
            if (valid) Redraw(box);
            else {
                box.BorderBrush = Bad;
                _ok.IsEnabled = false;
                _error.Visibility = Visibility.Visible;
            }
        }

        private void Redraw(TextBox editing = null) {
            _refreshing = true;
            try {
                SelectedColor = FromHsv(_h,_s,_v);
                _sv.Background = new SolidColorBrush(FromHsv(_h,1,1));
                double x = _s*(_sv.Width-1), y = (1-_v)*(_sv.Height-1);
                Canvas.SetLeft(_svOuter,x-_svOuter.Width/2);
                Canvas.SetTop(_svOuter,y-_svOuter.Height/2);
                Canvas.SetLeft(_svInner,x-_svInner.Width/2);
                Canvas.SetTop(_svInner,y-_svInner.Height/2);
                Canvas.SetLeft(_hueMarker,Clamp(_h/360*_hue.Width-_hueMarker.Width/2,0,_hue.Width-_hueMarker.Width));
                _newSwatch.Background = new SolidColorBrush(SelectedColor);
                string[] data = {
                    _h.ToString("0.#",_culture), (_s*100).ToString("0.#",_culture), (_v*100).ToString("0.#",_culture),
                    SelectedColor.R.ToString(_culture),SelectedColor.G.ToString(_culture),SelectedColor.B.ToString(_culture),
                    $"#{SelectedColor.R:X2}{SelectedColor.G:X2}{SelectedColor.B:X2}"
                };
                for (int i=0; i<_values.Length; i++) {
                    if (_values[i]!=editing) _values[i].Text=data[i];
                    _values[i].BorderBrush = Line;
                }
                _ok.IsEnabled = true;
                _error.Visibility = Visibility.Hidden;
            } finally { _refreshing = false; }
        }

        private void SetFromRgb(Color c) {
            double r=c.R/255.0,g=c.G/255.0,b=c.B/255.0;
            double max=Math.Max(r,Math.Max(g,b)), min=Math.Min(r,Math.Min(g,b)), d=max-min;
            _v=max;
            _s=max>0 ? d/max : 0;
            if (d==0) return; // retain last hue when changing grey/black/white
            double h = max==r ? (g-b)/d : max==g ? (b-r)/d+2 : (r-g)/d+4;
            _h=(h*60+360)%360;
        }

        private static double Clamp(double x,double min,double max) => Math.Max(min,Math.Min(max,x));
        private static byte Byte(double x) => (byte)Math.Round(Clamp(x,0,1)*255);
        internal static Color FromHsv(double hue,double saturation,double value) {
            double h=((hue%360)+360)%360/60.0;
            double s=Clamp(saturation,0,1),v=Clamp(value,0,1);
            double c=v*s, x=c*(1-Math.Abs(h%2-1)), m=v-c;
            double r=0,g=0,b=0;
            if (h<1) { r=c;g=x; } else if (h<2) { r=x;g=c; }
            else if (h<3) { g=c;b=x; } else if (h<4) { g=x;b=c; }
            else if (h<5) { r=x;b=c; } else { r=c;b=x; }
            return Color.FromRgb(Byte(r+m),Byte(g+m),Byte(b+m));
        }
    }
}