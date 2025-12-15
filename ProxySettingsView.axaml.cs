using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;

namespace AvaloniaApplication2
{
    public partial class ProxySettingsView : UserControl
    {
        public ProxySettingsView()
        {
            InitializeComponent();
        }

        private void BackButton_Click(object? sender, RoutedEventArgs e)
        {
            if (VisualRoot is MainWindow mainWindow)
            {
                mainWindow.ShowMainContent();
            }
        }

        private void ApplyButton_Click(object? sender, RoutedEventArgs e)
        {
            if (VisualRoot is MainWindow mainWindow)
            {
                mainWindow.ShowMainContent();
            }
        }

        private void TitleBar_PointerPressed(object? sender, PointerPressedEventArgs e)
        {
            if (VisualRoot is MainWindow mainWindow)
            {
                mainWindow.BeginWindowDrag(e);
            }
        }

        private void CloseButton_Click(object? sender, RoutedEventArgs e)
        {
            if (VisualRoot is MainWindow mainWindow)
            {
                mainWindow.CloseWindow();
            }
        }
        
        private void TogglePasswordVisibility_Changed(object sender, RoutedEventArgs e)
        {
            if (sender is ToggleButton toggleButton)
            {
                // Определяем, какой TextBox связан с этой кнопкой
                TextBox passwordTextBox;
        
                // Если используется Tag для привязки к конкретному TextBox
                if (toggleButton.Tag is TextBox taggedTextBox)
                {
                    passwordTextBox = taggedTextBox;
                }
                else
                {
                    // Иначе используем TextBox по имени (если он один на странице)
                    passwordTextBox = this.FindControl<TextBox>("PasswordTextBox");
                }
        
                if (passwordTextBox != null)
                {
                    // Переключаем видимость пароля в зависимости от состояния ToggleButton
                    if (toggleButton.IsChecked == true)
                    {
                        // Показываем пароль
                        passwordTextBox.PasswordChar = '\0';
                    }
                    else
                    {
                        // Скрываем пароль
                        passwordTextBox.PasswordChar = '•';
                    }
                }
            }
        }
    }
}