using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using HotelReviews.Models;

namespace HotelReviews.Data
{
    // Общее хранилище данных приложения "в памяти" - без базы данных,
    // как и просили: "наиболее простыми методами".
    //
    // ВАЖНОЕ ИСКЛЮЧЕНИЕ: список пользователей (Users) дополнительно
    // сохраняется в простой текстовый файл users.json рядом с программой.
    // Это сделано специально, чтобы зарегистрированный пользователь не
    // "пропадал" после перезапуска приложения - иначе пришлось бы каждый
    // раз регистрироваться заново. Остальные данные (отели, отзывы)
    // как и раньше хранятся только в памяти и сбрасываются при перезапуске.
    public static class DataStore
    {
        // Путь к файлу с пользователями - кладём его рядом с .exe приложения
        private static readonly string UsersFilePath =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "users.json");

        // Список зарегистрированных пользователей.
        // Один тестовый пользователь добавлен заранее, чтобы можно было
        // сразу проверить вход без регистрации: логин "test", пароль "test".
        // Свойство сделано с private set, чтобы метод LoadUsersFromDisk()
        // мог при необходимости подменить весь список на сохранённый ранее.
        public static List<User> Users { get; private set; } = new()
        {
            new User { Id = 1, Username = "test", Password = "test", FullName = "Тестовый Пользователь" }
        };

        // Список отелей, доступных для просмотра и оценки
        public static List<Hotel> Hotels { get; } = new()
        {
            new Hotel { Id = 1, Name = "Морская Звезда",      City = "Сочи",       Address = "ул. Приморская, 1",  Description = "Отель на первой линии моря, с бассейном.",      PricePerNight = 5500 },
            new Hotel { Id = 2, Name = "Гранд Москва",        City = "Москва",     Address = "Тверская ул., 10",    Description = "Премиальный отель в центре столицы.",            PricePerNight = 12000 },
            new Hotel { Id = 3, Name = "Уютный Дворик",       City = "Казань",     Address = "ул. Баумана, 5",      Description = "Небольшой семейный отель в историческом центре.", PricePerNight = 3200 },
            new Hotel { Id = 4, Name = "Альпийская Высота",    City = "Сочи",       Address = "Горный кластер, 22", Description = "Горнолыжный отель рядом с трассами.",            PricePerNight = 7800 },
            new Hotel { Id = 5, Name = "Невский Простор",     City = "Санкт-Петербург", Address = "Невский пр-т, 45", Description = "Классический отель рядом с центральными музеями.", PricePerNight = 6300 },
        };

        // Список отзывов. Несколько добавлено заранее, чтобы окно отеля
        // не было пустым при первом запуске.
        public static List<Review> Reviews { get; } = new()
        {
            new Review { Id = 1, HotelId = 1, AuthorName = "Мария",  CleanlinessRating = 5, ServiceRating = 4, LocationRating = 5, ValueForMoneyRating = 4, Comment = "Очень понравилось расположение прямо у моря." },
            new Review { Id = 2, HotelId = 2, AuthorName = "Игорь",  CleanlinessRating = 4, ServiceRating = 5, LocationRating = 5, ValueForMoneyRating = 3, Comment = "Отличный сервис, но дорого." },
        };

        // Хранит, кто сейчас авторизован в приложении.
        // null - значит ещё никто не вошёл.
        public static User? CurrentUser { get; set; }

        // Статический конструктор - выполняется автоматически ОДИН РАЗ,
        // в самый первый момент, когда хоть что-то обращается к классу
        // DataStore. Это самое подходящее место, чтобы попытаться
        // подгрузить ранее сохранённых пользователей с диска.
        static DataStore()
        {
            LoadUsersFromDisk();
        }

        // Пытается прочитать файл users.json и восстановить список
        // пользователей таким, каким он был при прошлом запуске.
        // Если файла нет (самый первый запуск программы) или он
        // повреждён - просто остаёмся с тестовым пользователем "test".
        private static void LoadUsersFromDisk()
        {
            try
            {
                if (!File.Exists(UsersFilePath))
                {
                    return; // файла ещё нет - это первый запуск, ничего страшного
                }

                string json = File.ReadAllText(UsersFilePath);
                var savedUsers = JsonSerializer.Deserialize<List<User>>(json);

                if (savedUsers != null && savedUsers.Count > 0)
                {
                    Users = savedUsers;
                }
            }
            catch
            {
                // Файл повреждён или недоступен для чтения - не страшно,
                // просто продолжаем работать с тестовым пользователем.
                // (специально "проглатываем" ошибку, чтобы приложение
                // не упало при старте из-за проблем с файлом)
            }
        }

        // Сохраняет ТЕКУЩИЙ список пользователей в файл users.json.
        // Этот метод нужно вызывать сразу после того, как в Users
        // добавлен новый пользователь (см. LoginWindow.xaml.cs) - иначе
        // регистрация пропадёт при следующем запуске программы.
        public static void SaveUsersToDisk()
        {
            try
            {
                string json = JsonSerializer.Serialize(Users, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(UsersFilePath, json);
            }
            catch
            {
                // Если сохранить не получилось (например, нет прав на запись
                // в эту папку) - текущая сессия всё равно продолжит работать,
                // просто новый пользователь не переживёт перезапуск программы.
            }
        }

        // Вспомогательный метод - следующий свободный Id для нового отзыва
        public static int GetNextReviewId()
        {
            return Reviews.Count == 0 ? 1 : Reviews.Max(r => r.Id) + 1;
        }

        // Вспомогательный метод - следующий свободный Id для нового пользователя
        public static int GetNextUserId()
        {
            return Users.Count == 0 ? 1 : Users.Max(u => u.Id) + 1;
        }
    }
}

