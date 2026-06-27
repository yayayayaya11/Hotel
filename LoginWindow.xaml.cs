using System.Linq;
using System.Windows;
using HotelReviews.Data;
using HotelReviews.Models;

namespace HotelReviews
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        // Обработчик кнопки "Войти" - вход существующего пользователя
        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string username = UsernameBox.Text.Trim();
            string password = PasswordBox.Password; // PasswordBox хранит введённый текст в свойстве Password

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                ErrorText.Text = "Введите логин и пароль.";
                return;
            }

            // Ищем пользователя с таким же логином и паролем (простая проверка без хеширования)
            var foundUser = DataStore.Users.FirstOrDefault(u => u.Username == username && u.Password == password);

            if (foundUser == null)
            {
                ErrorText.Text = "Неверный логин или пароль.";
                return;
            }

            // Запоминаем, кто сейчас вошёл в приложение
            DataStore.CurrentUser = foundUser;

            OpenHotelsWindowAndClose();
        }

        // Обработчик кнопки "Зарегистрироваться" - создание нового пользователя
        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            string username = UsernameBox.Text.Trim();
            string password = PasswordBox.Password;
            string fullName = FullNameBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                ErrorText.Text = "Для регистрации заполните логин и пароль.";
                return;
            }

            if (string.IsNullOrWhiteSpace(fullName))
            {
                ErrorText.Text = "Для регистрации укажите ваше полное имя.";
                return;
            }

            // Проверяем, что такой логин ещё не занят другим пользователем
            bool usernameTaken = DataStore.Users.Any(u => u.Username == username);
            if (usernameTaken)
            {
                ErrorText.Text = "Этот логин уже занят, выберите другой.";
                return;
            }

            // Создаём нового пользователя и сразу добавляем его в хранилище
            var newUser = new User
            {
                Id = DataStore.GetNextUserId(),
                Username = username,
                Password = password,
                FullName = fullName
            };
            DataStore.Users.Add(newUser);

            // Сразу сохраняем обновлённый список пользователей на диск,
            // чтобы этот пользователь "пережил" перезапуск приложения
            // и в следующий раз можно было войти под этим логином/паролем.
            DataStore.SaveUsersToDisk();

            // После успешной регистрации сразу считаем пользователя вошедшим в систему
            DataStore.CurrentUser = newUser;

            OpenHotelsWindowAndClose();
        }

        // Общий метод: открыть главное окно со списком отелей и закрыть окно входа
        private void OpenHotelsWindowAndClose()
        {
            var hotelsWindow = new HotelsWindow();
            hotelsWindow.Show();
            Close();
        }
    }
}
