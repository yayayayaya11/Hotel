namespace HotelReviews.Models
{
    // Модель пользователя приложения.
    // Для простоты пароль храним как обычный текст (без хеширования) -
    // в учебном/тестовом приложении это допустимо, в реальном продукте
    // пароли так хранить нельзя.
    public class User
    {
        public int Id { get; set; }

        // Логин пользователя - должен быть уникальным
        public string Username { get; set; } = string.Empty;

        public string Password { get; set; } = string.Empty;

        // Полное имя - показывается, например, в отзывах ("автор отзыва")
        public string FullName { get; set; } = string.Empty;
    }
}
