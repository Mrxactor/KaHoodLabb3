using System.Collections.Generic;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using KaHoodLabb3.Models;
using KaHoodLabb3.Services;

namespace KaHoodLabb3.Views
{
    // Sida för att skapa ett nytt quiz.
    // Enkel logik: lägga till frågor, spara quiz, gå tillbaka till menyn.
    public partial class CreateView : UserControl
    {
        private readonly MainWindow mainWindow;
        private List<Question> questions = new List<Question>();

        public CreateView(MainWindow window)
        {
            InitializeComponent();
            mainWindow = window;
        }

        //  Välj en bild från datorn
        private void SelectImageClick(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog
            {
                Filter = "Bildfiler (*.jpg;*.png)|*.jpg;*.png|Alla filer (*.*)|*.*"
            };

            if (dialog.ShowDialog() == true)
            {
                ImagePathBox.Text = dialog.FileName;
            }
        }

        //  Lägg till fråga i listan
        private void AddQuestionClick(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(QuestionBox.Text) ||
                string.IsNullOrWhiteSpace(Option1Box.Text) ||
                string.IsNullOrWhiteSpace(Option2Box.Text) ||
                string.IsNullOrWhiteSpace(Option3Box.Text) ||
                string.IsNullOrWhiteSpace(CorrectIndexBox.Text))
            {
                MessageBox.Show("Fyll i alla fält innan du lägger till frågan.");
                return;
            }

            if (!int.TryParse(CorrectIndexBox.Text, out int correctIndex) || correctIndex < 1 || correctIndex > 3)
            {
                MessageBox.Show("Skriv in 1, 2 eller 3 som rätt svar.");
                return;
            }

            var q = new Question
            {
                Text = QuestionBox.Text,
                Category = CategoryBox.Text,
                Options = new[] { Option1Box.Text, Option2Box.Text, Option3Box.Text },
                CorrectIndex = correctIndex - 1,
                ImagePath = string.IsNullOrWhiteSpace(ImagePathBox.Text) ? null : ImagePathBox.Text
            };

            questions.Add(q);

            StatusText.Text = $"Fråga tillagd! Totalt: {questions.Count}";
            QuestionBox.Clear();
            Option1Box.Clear();
            Option2Box.Clear();
            Option3Box.Clear();
            CorrectIndexBox.Clear();
            ImagePathBox.Clear();
            CategoryBox.Clear();
        }

        //  Spara quiz till fil
        private async void SaveQuizClick(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(QuizNameBox.Text))
            {
                MessageBox.Show("Skriv in ett namn på quizet.");
                return;
            }

            if (questions.Count == 0)
            {
                MessageBox.Show("Lägg till minst en fråga innan du sparar.");
                return;
            }

            var quiz = new Quiz
            {
                Name = QuizNameBox.Text,
                Questions = questions
            };

            var path = Path.Combine(AppPaths.AppFolder, $"{QuizNameBox.Text}.json");

            //  Asynkront sparande
            await QuizStorage.SaveJsonAsync(quiz, path);

            MessageBox.Show("Quiz sparat!");
            StatusText.Text = "Quizet har sparats.";

            QuizNameBox.Clear();
            questions = new List<Question>();
        }

        //  Tillbaka till menyn
        private void GoBackClick(object sender, RoutedEventArgs e)
        {
            mainWindow.ShowMenu();
        }
    }
}
