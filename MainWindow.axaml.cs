using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Microsoft.EntityFrameworkCore;
using mur.Context;
using mur.Models;
using System.Threading.Tasks;

namespace mur
{
    public partial class MainWindow : Window
    {
        public MainWindow() => InitializeComponent();

        private async void OnLoginClick(object sender, RoutedEventArgs e)
        {
            string login = LoginTextBox.Text?.Trim();
            string password = PasswordBox.Text;

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                await ShowMessage("Ошибка", "Введите логин и пароль.");
                return;
            }

            using var context = new SozarukovContext();
            var user = await context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Login == login && u.Password == password);

            if (user == null)
            {
                await ShowMessage("Ошибка", "Неверный логин или пароль.");
                return;
            }

            OpenProductsWindow(user);
        }

        private void OnGuestClick(object sender, RoutedEventArgs e) => OpenProductsWindow(null);

        private void OpenProductsWindow(User user)
        {
            var window = new ProductsWindow(user);
            window.Show();
            Close();
        }

        private async Task ShowMessage(string title, string message)
        {
            var dialog = new Window
            {
                Title = title,
                Width = 300,
                Height = 150,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Content = new StackPanel
                {
                    Margin = new Thickness(10),
                    Children =
                    {
                        new TextBlock
                        {
                            Text = message,
                            TextWrapping = Avalonia.Media.TextWrapping.Wrap,
                            Margin = new Thickness(0,0,0,10)
                        },
                        new Button
                        {
                            Content = "OK",
                            HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center
                        }
                    }
                }
            };
            ((Button)((StackPanel)dialog.Content).Children[1]).Click += (_, _) => dialog.Close();
            await dialog.ShowDialog(this);
        }
    }
}