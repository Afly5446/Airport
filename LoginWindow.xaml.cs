using AirportFlightsBaggageSystemWpf.Services;
using System.Windows;

namespace AirportFlightsBaggageSystemWpf;

public partial class LoginWindow : Window
{
    // База и сервер из задания/уточнения пользователя.
    private const string ServerInstance = @"(localdb)\MSSQLLocalDB";
    private const string DatabaseName = "AirportDB";

    public LoginWindow()
    {
        InitializeComponent();
    }

    private void Login_Click(object sender, RoutedEventArgs e)
    {
        ErrorText.Text = "";
        try
        {
            var username = UsernameBox.Text?.Trim() ?? "";
            var password = PasswordBox.Password ?? "";
            if (username.Length == 0 || password.Length == 0)
            {
                ErrorText.Text = "Введите логин и пароль.";
                return;
            }

            var repo = new AirportRepository(ServerInstance, DatabaseName);
            repo.ConnectDb(username, password);

            if (!repo.Login())
            {
                repo.Dispose();
                ErrorText.Text = "Неверный логин или пароль.";
                return;
            }

            var main = new MainWindow(repo, repo.CurrentSession);
            main.Show();
            Close();
        }
        catch (Exception ex)
        {
            ErrorText.Text = "Ошибка: " + ex.Message;
        }
    }
}

