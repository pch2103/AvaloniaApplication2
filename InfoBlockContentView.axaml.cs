using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace AvaloniaApplication2
{
    public partial class InfoBlockContentView : UserControl
    {
        public static readonly StyledProperty<string> HeaderTextProperty =
            AvaloniaProperty.Register<InfoBlockContentView, string>(nameof(HeaderText), "Default Text");
        
        public static readonly StyledProperty<string> BodyTextProperty =
            AvaloniaProperty.Register<InfoBlockContentView, string>(nameof(BodyText), "Default Text");

        public string HeaderText
        {
            get => GetValue(HeaderTextProperty);
            set => SetValue(HeaderTextProperty, value);
        }
        
        public string BodyText
        {
            get => GetValue(BodyTextProperty);
            set => SetValue(BodyTextProperty, value);
        }
        public InfoBlockContentView()
        {
            InitializeComponent();
        }
    }
}