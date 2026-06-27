using System.Linq;
using System.Windows;
using HotelReviews.Data;
using HotelReviews.Models;

namespace HotelReviews
{
    public partial class HotelDetailsWindow : Window
    {
        // Сохраняем ссылку на отель, страницу которого открыли -
        // она нужна и при показе отзывов, и при сохранении нового отзыва.
        private readonly Hotel _hotel;

        public HotelDetailsWindow(Hotel hotel)
        {
            InitializeComponent();
            _hotel = hotel;

            // --- Заполняем шапку страницы информацией об отеле ---
            HotelNameText.Text = _hotel.Name;
            HotelInfoText.Text = $"{_hotel.City}, {_hotel.Address}\n" +
                                 $"{_hotel.Description}\n" +
                                 $"Цена за ночь: {_hotel.PricePerNight} руб.";

            // --- Заполняем выпадающие списки оценок значениями от 1 до 5 ---
            var ratingOptions = new[] { 1, 2, 3, 4, 5 };
            CleanlinessCombo.ItemsSource = ratingOptions;
            ServiceCombo.ItemsSource = ratingOptions;
            LocationCombo.ItemsSource = ratingOptions;
            ValueCombo.ItemsSource = ratingOptions;

            // По умолчанию выбираем оценку "5" во всех списках, чтобы
            // пользователю было удобнее (можно изменить перед отправкой)
            CleanlinessCombo.SelectedItem = 5;
            ServiceCombo.SelectedItem = 5;
            LocationCombo.SelectedItem = 5;
            ValueCombo.SelectedItem = 5;

            LoadReviews();
        }

        // Загружает (или обновляет) список отзывов именно для текущего отеля
        private void LoadReviews()
        {
            ReviewsList.ItemsSource = DataStore.Reviews
                .Where(r => r.HotelId == _hotel.Id)
                .OrderByDescending(r => r.CreatedAt)
                .ToList();
        }

        private void SubmitReview_Click(object sender, RoutedEventArgs e)
        {
            // Проверяем, что все 4 оценки выбраны
            if (CleanlinessCombo.SelectedItem is not int cleanliness ||
                ServiceCombo.SelectedItem is not int service ||
                LocationCombo.SelectedItem is not int location ||
                ValueCombo.SelectedItem is not int value)
            {
                MessageBox.Show("Пожалуйста, выберите оценку по каждому из критериев.",
                    "Не все оценки заполнены", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(CommentBox.Text))
            {
                MessageBox.Show("Пожалуйста, напишите комментарий к отзыву.",
                    "Комментарий пуст", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Имя автора берём из текущего авторизованного пользователя
            string authorName = DataStore.CurrentUser?.FullName ?? "Гость";

            var newReview = new Review
            {
                Id = DataStore.GetNextReviewId(),
                HotelId = _hotel.Id,
                AuthorName = authorName,
                CleanlinessRating = cleanliness,
                ServiceRating = service,
                LocationRating = location,
                ValueForMoneyRating = value,
                Comment = CommentBox.Text.Trim()
            };

            DataStore.Reviews.Add(newReview);

            // Обновляем список отзывов на экране, чтобы новый отзыв сразу появился
            LoadReviews();

            // Очищаем форму, чтобы было видно, что отзыв отправлен
            CommentBox.Clear();

            MessageBox.Show("Спасибо! Ваш отзыв сохранён.",
                "Отзыв отправлен", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}
