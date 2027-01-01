using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;

namespace NINA.Dome3D.Controls {
    // Bind to the same localized object as the label. No shared visual
    // elements: WPF can only attach a TextBlock to one popup at a time.
    public static class SettingHelp {
        public static readonly DependencyProperty TopicProperty = DependencyProperty.RegisterAttached(
            "Topic",typeof(string),typeof(SettingHelp),new PropertyMetadata(null,TopicChanged));

        public static string GetTopic(DependencyObject target) => (string)target.GetValue(TopicProperty);
        public static void SetTopic(DependencyObject target,string value) => target.SetValue(TopicProperty,value);

        private static void TopicChanged(DependencyObject target,DependencyPropertyChangedEventArgs args) {
            if (target is not FrameworkElement item) return;
            if (args.NewValue is not string topic) {
                BindingOperations.ClearBinding(item,FrameworkElement.ToolTipProperty);
                return;
            }
            ToolTipService.SetShowOnDisabled(item,true);
            ToolTipService.SetShowDuration(item,25000);
            item.SetBinding(FrameworkElement.ToolTipProperty,new Binding("DomeText") {
                Mode=BindingMode.OneWay, Converter=TipConverter.Instance, ConverterParameter=topic
            });
        }

        private sealed class TipConverter : IValueConverter {
            internal static readonly TipConverter Instance = new();
            public object Convert(object value,Type type,object parameter,CultureInfo culture) =>
                value is DomeStrings text ? Content(text,(string)parameter) : null;
            public object ConvertBack(object value,Type type,object parameter,CultureInfo culture) => Binding.DoNothing;
        }

        internal static TextBlock Content(DomeStrings text,string topic) {
            var tip=HelpTopics.Describe(topic,text.Culture,key=>text[key]);
            var content=new TextBlock {
                MaxWidth=360, TextWrapping=TextWrapping.Wrap, Language=text.InputLanguage,
                FlowDirection=text.Culture.TextInfo.IsRightToLeft ? FlowDirection.RightToLeft : FlowDirection.LeftToRight
            };
            content.Inlines.Add(new Run(tip.Title) { FontWeight=FontWeights.SemiBold });
            content.Inlines.Add(new LineBreak());
            content.Inlines.Add(new Run(tip.Detail));
            if (!string.IsNullOrEmpty(tip.Range)) {
                content.Inlines.Add(new LineBreak());
                content.Inlines.Add(new Run(tip.Range) { FlowDirection=FlowDirection.LeftToRight, FontWeight=FontWeights.Medium });
            }
            return content;
        }
    }
}
