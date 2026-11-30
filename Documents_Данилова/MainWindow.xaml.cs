using System.Collections.Generic;
using System.Windows;
using Documents_Данилова.Classes;
using Documents_Данилова.Pages;

namespace Documents_Данилова
{
    public partial class MainWindow : Window
    {
        /// <summary> Ссылка на главное окно </summary>
        public static MainWindow init;

        /// <summary> Коллекция документов </summary>
        public List<DocumentContext> AllDocuments = new DocumentContext().AllDocuments();

        // Переменная для перечисления
        public enum pages
        {
            main, // главная страница
            add // страница добавления
        }

        public MainWindow()
        {
            InitializeComponent();
            init = this;
            OpenPages(pages.main); // открываем главную страницу
        }

        /// <summary> Метод открытия страниц </summary>
        public void OpenPages(pages _pages)
        {
            if (_pages == pages.main) // если главная страница
                frame.Navigate(new Pages.Main()); // открываем главную страницу
            else if (_pages == pages.add) // если страница добавления
                frame.Navigate(new Pages.Add()); // открываем страницу добавления
        }
    }
}