using System;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;

namespace AvaloniaApplication2
{
    public partial class MainContentView : UserControl
    {

        
        public MainContentView()
        {
            InitializeComponent();
        }
        
        private bool _isSearchInProgress = false;
        private bool _isNodeMode = false; // Флаг для отслеживания состояния

        private async void SearchButton_Click(object sender, RoutedEventArgs e)
        {
            if (_isSearchInProgress) return;
    
            var button = sender as ToggleButton;
            if (button == null) return;

            _isSearchInProgress = true;
    
            // Показываем спиннер и скрываем иконки
            SearchSpinner.IsVisible = true;
            IconsPanel.IsVisible = false;
            button.IsEnabled = false;

            try
            {
                await PerformSearchLogic();
        
                // Переключаем режим
                _isNodeMode = !_isNodeMode;
        
                // Обновляем блоки и иконки
                ToggleBlocks(_isNodeMode);
                UpdateIconsVisibility(_isNodeMode);
        
                // Обновляем состояние кнопки
                button.IsChecked = _isNodeMode;
            }
            finally
            {
                SearchSpinner.IsVisible = false;
                IconsPanel.IsVisible = true;
                button.IsEnabled = true;
                _isSearchInProgress = false;
            }
        }

        private void ToggleBlocks(bool showNode)
        {
            if (HostBlock != null) 
                HostBlock.IsVisible = !showNode;
            if (NodeBlock != null) 
                NodeBlock.IsVisible = showNode;
        }

        private async Task PerformSearchLogic()
        {
            // Ваша логика поиска
            await Task.Delay(4500);
        }

        private void UpdateIconsVisibility(bool isChecked)
        {
            if (IconsPanel.Children.Count >= 2)
            {
                var offIcon = IconsPanel.Children[0] as PathIcon;
                var onIcon = IconsPanel.Children[1] as PathIcon;
        
                if (offIcon != null) 
                    offIcon.IsVisible = !isChecked;
                if (onIcon != null) 
                    onIcon.IsVisible = isChecked;
            }
        }

        private void ProxySettings_Click(object? sender, RoutedEventArgs e)
        {
            if (VisualRoot is MainWindow mainWindow)
            {
                mainWindow.ShowProxySettings();
            }
        }
        
 

// Ваш существующий метод без изменений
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