using Documents_Данилова.Classes;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using Documents_Данилова;       // Добавлено для MainWindow
using Documents_Данилова.Pages; // Добавлено для Pages

namespace Documents_Данилова.Elements
{
    public partial class Item : UserControl
    {
        DocumentContext Document;

        public Item(DocumentContext Document)
        {
            InitializeComponent();
            img.Source = new BitmapImage(new Uri(Document.src));

            lName.Text = Document.name;
            lUser.Text = $"Ответственный: {Document.user}";
            lCode.Text = $"Код документа: {Document.id_document}";
            lDate.Text = $"Дата поступления: {Document.date.ToString("dd.MM.yyyy")}";
            lStatus.Text = Document.status == 0 ? $"Статус: входящий" : $"Статус: исходящий";
            lDirect.Text = "Направление: " + Document.vector;

            this.Document = Document;
        }

        private void EditDocument(object sender, RoutedEventArgs e)
        {
            MainWindow.init.frame.Navigate(new Pages.Add(Document));
        }

        private void DeleteDocument(object sender, RoutedEventArgs e)
        {
            Document.Delete();
            MainWindow.init.AllDocuments = new DocumentContext().AllDocuments();
            MainWindow.init.OpenPages(MainWindow.pages.main);
        }
    }
}