using Firebase.Database;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

using Google.Cloud.Firestore;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace LCDPAdmin
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        FirestoreDb database;

        public MainWindow()
        {
            InitializeComponent();
        }
        /// <summary>
        /// Обработчик события загрузки окна.
        /// Настраивает подключение к базе данных Firestore.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Экземпляр <see cref="RoutedEventArgs"/>.</param>
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            string path = AppDomain.CurrentDomain.BaseDirectory + @"lacdpapel.json";
            Environment.SetEnvironmentVariable("GOOGLE_APPLICATION_CREDENTIALS", path);
            database = FirestoreDb.Create("lacdpapel-af5ca");
        }
        /// <summary>
        /// Обработчик события завершения медиафайла фонового элемента.
        /// Сбрасывает позицию медиафайла и возобновляет воспроизведение.
        /// </summary>
        /// /// <param name="sender">Источник события.</param>
        /// <param name="e">Экземпляр <see cref="RoutedEventArgs"/>.</param>
        private void backgroundMediaElement_MediaEnded_1(object sender, RoutedEventArgs e)
        {
            backgroundMediaElement.Position = TimeSpan.FromMilliseconds(1);
            backgroundMediaElement.LoadedBehavior = MediaState.Play;
            backgroundMediaElement.Play();
        }
        /// <summary>
        /// Обработчик события открытия медиафайла фонового элемента.
        /// Начинает воспроизведение фонового медиа.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Экземпляр <see cref="RoutedEventArgs"/>.</param>
        private void backgroundMediaElement_MediaOpened_1(object sender, RoutedEventArgs e)
        {
            backgroundMediaElement.Play();
        }

        /// <summary>
        /// Обработчик события нажатия на кнопку "Войти".
        /// Выполняет аутентификацию на основе введенных пользователем данных.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Экземпляр <see cref="RoutedEventArgs"/>.</param>
        private void Sign_in_btn_Click(object sender, RoutedEventArgs e)
        {
            if (email_tbx.Text == "" || password_tbx.Password == "")
            {
                MessageBox.Show("Вы ввели не все данные");
            }
            else
            {
                if (email_tbx.Text == "lacdpapeladmin@mail.ru" && password_tbx.Password != "AdminAdmin")
                {
                    MessageBox.Show("Вы ввели неправильный пароль");
                }
                else if (email_tbx.Text != "lacdpapeladmin@mail.ru" && password_tbx.Password == "AdminAdmin")
                {
                    MessageBox.Show("Вы ввели неправильный логин");
                }
                else if (email_tbx.Text == "lacdpapeladmin@mail.ru" && password_tbx.Password == "AdminAdmin")
                {
                    SecondWindow secondWindow = new SecondWindow();
                    secondWindow.Show();
                    Close();
                }
                else
                {
                    MessageBox.Show("Вы ввели неправильные данные");
                }
            }

        }

    }

}

