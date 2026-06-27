using System;

namespace HotelReviews.Models
{
    // Модель отзыва об отеле.
    // Требование 2.3: "отдельные оценки за каждый элемент" -
    // поэтому вместо одной общей оценки делаем 4 отдельных поля-оценки
    // (каждая от 1 до 5), плюс текстовый комментарий.
    public class Review
    {
        public int Id { get; set; }

        // К какому отелю относится отзыв
        public int HotelId { get; set; }

        // Кто оставил отзыв (логин или имя автора)
        public string AuthorName { get; set; } = string.Empty;

        // --- Отдельные оценки по разным критериям (от 1 до 5) ---
        public int CleanlinessRating { get; set; }  // Чистота номеров
        public int ServiceRating { get; set; }       // Качество сервиса/персонала
        public int LocationRating { get; set; }       // Расположение отеля
        public int ValueForMoneyRating { get; set; }  // Соотношение цена/качество

        // Текстовый комментарий пользователя
        public string Comment { get; set; } = string.Empty;

        // Дата, когда был оставлен отзыв
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Вычисляемое (не хранимое) свойство - среднее значение всех 4 оценок.
        // Используется, чтобы показать общий рейтинг отеля одной цифрой.
        public double AverageRating =>
            (CleanlinessRating + ServiceRating + LocationRating + ValueForMoneyRating) / 4.0;
    }
}
