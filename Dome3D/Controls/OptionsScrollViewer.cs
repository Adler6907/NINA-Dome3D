using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace NINA.Dome3D.Controls {
    // N.I.N.A. can discard the entire options template when changing workspaces.
    // Keep only values, never controls or host windows, for the lifetime of the profile.
    public sealed class OptionsScrollViewer : ScrollViewer {
        private sealed class Position {
            internal readonly Dictionary<string,bool> Open = new(StringComparer.Ordinal);
            internal double X, Y;
        }

        private static readonly ConditionalWeakTable<object,Position> positions = new();
        public static readonly DependencyProperty ProfileKeyProperty = DependencyProperty.Register(
            nameof(ProfileKey), typeof(object), typeof(OptionsScrollViewer),
            new PropertyMetadata(null, (d, e) => ((OptionsScrollViewer)d).Connect()));

        public object ProfileKey {
            get => GetValue(ProfileKeyProperty);
            set => SetValue(ProfileKeyProperty, value);
        }

        private readonly Dictionary<string,bool> defaults = new(StringComparer.Ordinal);
        private Position active;
        private DispatcherOperation pending;
        private bool restoring;

        public OptionsScrollViewer() {
            Loaded += (s,e) => Connect();
            Unloaded += (s,e) => Disconnect();
            IsVisibleChanged += (s,e) => Connect();
            AddHandler(Expander.ExpandedEvent, new RoutedEventHandler(SectionChanged), true);
            AddHandler(Expander.CollapsedEvent, new RoutedEventHandler(SectionChanged), true);
            ScrollChanged += Scrolled;
        }

        private void Disconnect() {
            pending?.Abort();
            pending = null;
            active = null;
            restoring = false;
        }

        private void Connect() {
            Disconnect();
            if (!IsLoaded || !IsVisible || ProfileKey == null || Content is not Panel panel) return;
            var state = positions.GetValue(ProfileKey, _ => new Position());
            active = state;
            restoring = true;
            foreach (var section in panel.Children.OfType<Expander>()) {
                string key = section.Name;
                if (key.Length == 0) continue;
                defaults.TryAdd(key, section.IsExpanded);
                state.Open.TryAdd(key, defaults[key]);
                section.SetCurrentValue(Expander.IsExpandedProperty, state.Open[key]);
            }
            // Run after WPF has measured the expanded sections and their shared
            // column widths. Restore pixel offsets only against the new extent.
            pending = Dispatcher.BeginInvoke(DispatcherPriority.Loaded, new Action(() => {
                pending = null;
                if (active != state || !IsVisible || !IsLoaded) return;
                UpdateLayout();
                if (active != state) return;
                ScrollToHorizontalOffset(Math.Clamp(state.X, 0, ScrollableWidth));
                ScrollToVerticalOffset(Math.Clamp(state.Y, 0, ScrollableHeight));
                UpdateLayout();
                if (active == state) restoring = false;
            }));
        }

        private void SectionChanged(object sender, RoutedEventArgs e) {
            if (active == null || restoring || !IsVisible) return;
            if (e.OriginalSource is Expander section && active.Open.ContainsKey(section.Name))
                active.Open[section.Name] = section.IsExpanded;
        }

        private void Scrolled(object sender, ScrollChangedEventArgs e) {
            if (active == null || restoring || !IsVisible || !IsLoaded ||
                !ReferenceEquals(e.OriginalSource,this) || e.ViewportHeight <= 0 || e.ViewportWidth <= 0) return;
            if (e.HorizontalChange != 0) active.X = e.HorizontalOffset;
            if (e.VerticalChange != 0) active.Y = e.VerticalOffset;
        }
    }
}
