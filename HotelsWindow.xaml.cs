using System.Linq;
using System.Windows;
using System.Windows.Controls;
using HotelReviews.Data;
using HotelReviews.Models;

namespace HotelReviews
{
    public partial class HotelsWindow : Window
    {
        public HotelsWindow()
        {
            InitializeComponent();

            // Показываем имя вошедшего пользователя (если оно известно)
            WelcomeText.Text = DataStore.CurrentUser != null
                ? $"Вы вошли как: {DataStore.CurrentUser.FullName}"
                : "Вы не авторизованы";

            // Изначально показываем все отели без фильтра
            HotelsGrid.ItemsSource = DataStore.Hotels;
        }

        // Срабатывает при каждом изменении текста в поисковой строке.
        // Простой поиск "по подстроке" без учёта регистра - по названию и городу.
        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            string query = SearchBox.Text.Trim().ToLower();

            if (string.IsNullOrEmpty(query))
            {
                // Если строка поиска пустая - показываем все отели
                HotelsGrid.ItemsSource = DataStore.Hotels;
                return;
            }

            // Фильтруем список отелей: оставляем те, где название ИЛИ город
            // содержит введённый текст
            var filtered = DataStore.Hotels
                .Where(h => h.Name.ToLower().Contains(query) || h.City.ToLower().Contains(query))
                .ToList();

            HotelsGrid.ItemsSource = filtered;
        }

        // Открыть страницу отеля по двойному клику на строке таблицы
        private void HotelsGrid_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            OpenSelectedHotel();
        }

        // Открыть страницу отеля по нажатию кнопки
        private void OpenHotelButton_Click(object sender, RoutedEventArgs e)
        {
            OpenSelectedHotel();
        }

        private void OpenSelectedHotel()
        {
            if (HotelsGrid.SelectedItem is not Hotel selectedHotel)
            {
                MessageBox.Show("Сначала выберите отель в списке.",
                    "Отель не выбран", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var detailsWindow = new HotelDetailsWindow(selectedHotel);
            detailsWindow.ShowDialog();
        }
    }
}
