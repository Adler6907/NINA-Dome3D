using System;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using NINA.Dome3D.Controls;

internal static class NavigationCheck {
    private static void Verify(bool ok,string message) {
        if (!ok) throw new InvalidOperationException(message);
    }

    private static OptionsScrollViewer Create(object profile) {
        var stack = new StackPanel { Width=850 };
        for (int i=0;i<8;i++) {
            stack.Children.Add(new Expander {
                Name="Section"+i, Header="Section "+i,
                IsExpanded=i==0 || i==3, Content=new Border { Height=250 }
            });
        }
        return new OptionsScrollViewer {
            ProfileKey=profile, CanContentScroll=false,
            HorizontalScrollBarVisibility=ScrollBarVisibility.Auto,
            VerticalScrollBarVisibility=ScrollBarVisibility.Auto, Content=stack
        };
    }

    private static Expander[] Sections(OptionsScrollViewer scroll) =>
        ((StackPanel)scroll.Content).Children.OfType<Expander>().ToArray();

    private static void Layout(Window w) {
        w.UpdateLayout();
        w.Dispatcher.Invoke(DispatcherPriority.ApplicationIdle,new Action(() => { }));
        w.UpdateLayout();
    }

    internal static void Run() {
        var profile=new object();
        var other=new object();
        var scroll=Create(profile);
        // Use the real WPF layout and ScrollChanged events with no equipment or N.I.N.A. process.
        var window=new Window {
            ShowInTaskbar=false, ShowActivated=false, WindowStyle=WindowStyle.None, Opacity=0,
            Width=340, Height=220, Content=scroll
        };
        try {
            window.Show();
            Layout(window);
            var expected=new[]{false,true,true,false,true,false,false,true};
            var sections=Sections(scroll);
            for (int i=0;i<sections.Length;i++) sections[i].IsExpanded=expected[i];
            Layout(window);
            scroll.ScrollToHorizontalOffset(92);
            scroll.ScrollToVerticalOffset(372);
            Layout(window);
            void VerifyRestored() {
                Verify(Sections(scroll).Select(x=>x.IsExpanded).SequenceEqual(expected),"Lost expander selection");
                Verify(Math.Abs(scroll.HorizontalOffset-92)<1 && Math.Abs(scroll.VerticalOffset-372)<1,
                    $"Lost scroll offsets ({scroll.HorizontalOffset}, {scroll.VerticalOffset})");
            }
            VerifyRestored();
            window.Content=null;
            Layout(window);
            scroll=Create(profile);
            window.Content=scroll;
            Layout(window);
            VerifyRestored();
            scroll.ProfileKey=other;
            Layout(window);
            Verify(Sections(scroll).Where(s=>s.IsExpanded).Select(s=>s.Name)
                .SequenceEqual(new[]{"Section0","Section3"}),"Settings leaked between profiles");
            Verify(scroll.VerticalOffset==0 && scroll.HorizontalOffset==0,"Scroll leaked between profiles");
            scroll.ProfileKey=profile;
            Layout(window);
            VerifyRestored();
            scroll.Visibility=Visibility.Collapsed;
            Layout(window);
            scroll.Visibility=Visibility.Visible;
            Layout(window);
            VerifyRestored();
            foreach (var section in Sections(scroll)) section.IsExpanded=false;
            Layout(window);
            window.Content=null;
            Layout(window);
            scroll=Create(profile);
            window.Content=scroll;
            Layout(window);
            Verify(Sections(scroll).All(s=>!s.IsExpanded),"All-closed state lost");
        } finally { window.Close(); }
    }

    internal static void CheckHelp() {
        int count=0;
        foreach (string language in HelpTopics.Languages) {
            var culture=CultureInfo.GetCultureInfo(language);
            Verify(HelpTopics.Describe("DomeSlitEnd",culture,k=>k).Detail.Contains("0°"),language+" zenith");
            Verify(HelpTopics.Describe("DomePierArm",culture,k=>k).Range=="300–3000 mm",language+" arm range");
            Verify(HelpTopics.Describe("DomeRoofTravel",culture,k=>k).Detail.Length>8,language+" travel");
            count++;
        }
        Verify(count==36,"Language count");
        var de=CultureInfo.GetCultureInfo("de-DE");
        Verify(HelpTopics.Describe("DomeSlitWidth",de,k=>k).Detail.Contains("Spaltkanten"),"German regional fallback");
    }
}
