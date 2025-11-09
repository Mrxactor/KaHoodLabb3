using System.Collections.Generic;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using KaHoodLabb3.Models;
using KaHoodLabb3.Services;

namespace KaHoodLabb3.Views
{
    // Redigera quiz: ladda, välj fråga, uppdatera eller lägg till ny, spara.
    public partial class EditView : UserControl
    {
        private readonly MainWindow mainWindow;
        private Quiz? currentQuiz;
        private string? currentPath;

        public EditView(MainWindow window)
        {
            InitializeComponent();
            mainWindow = window;
            LoadQuizList();
        }

        // 🔹 Ladda quiz för redigering – endast JSON-filer visas
        private async void LoadQuizList()
        {
            QuizList.Items.Clear();

            var folder = AppPaths.AppFolder;
            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);

            // Bara JSON-filer
            var files = Directory.GetFiles(folder, "*.json");

            var addedNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (var file in files)
            {
                var quiz = await QuizStorage.LoadJsonAsync(file);
                if (quiz != null && addedNames.Add(quiz.Name))
                {
                    QuizList.Items.Add(quiz.Name);
                }
            }
        }


        private async void LoadQuizClick(object sender, RoutedEventArgs e)
        {
            if (QuizList.SelectedItem == null)
            {
                MessageBox.Show("Välj ett quiz att ladda.");
                return;
            }

            string name = QuizList.SelectedItem.ToString()!;
            currentPath = Path.Combine(AppPaths.AppFolder, $"{name}.json");
            currentQuiz = await QuizStorage.LoadJsonAsync(currentPath);

            if (currentQuiz == null)
            {
                MessageBox.Show("Kunde inte ladda quizet.");
                return;
            }

            RefreshQuestions();
            StatusText.Text = $"Quiz '{name}' laddat.";
        }

        private void RefreshQuestions()
        {
            QuestionList.Items.Clear();
            if (currentQuiz == null) return;
            foreach (var q in currentQuiz.Questions) QuestionList.Items.Add(q);
            QuestionList.DisplayMemberPath = "Text";
        }

        private void QuestionList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (currentQuiz == null || QuestionList.SelectedIndex < 0) return;

            var q = currentQuiz.Questions[QuestionList.SelectedIndex];
            QuestionBox.Text = q.Text;
            Option1Box.Text = q.Options[0];
            Option2Box.Text = q.Options[1];
            Option3Box.Text = q.Options[2];
            CorrectIndexBox.Text = (q.CorrectIndex + 1).ToString();
        }

        private void UpdateQuestionClick(object sender, RoutedEventArgs e)
        {
            if (currentQuiz == null || QuestionList.SelectedIndex < 0)
            {
                MessageBox.Show("Välj en fråga att uppdatera.");
                return;
            }
            if (!ValidateInputs(out int idx)) return;

            var q = currentQuiz.Questions[QuestionList.SelectedIndex];
            q.Text = QuestionBox.Text;
            q.Options = new[] { Option1Box.Text, Option2Box.Text, Option3Box.Text };
            q.CorrectIndex = idx;

            StatusText.Text = "Frågan uppdaterad.";
            RefreshQuestions();
        }

        private void AddAsNewClick(object sender, RoutedEventArgs e)
        {
            if (currentQuiz == null)
            {
                MessageBox.Show("Ladda ett quiz först.");
                return;
            }
            if (!ValidateInputs(out int idx)) return;

            var newQ = new Question
            {
                Text = QuestionBox.Text,
                Options = new[] { Option1Box.Text, Option2Box.Text, Option3Box.Text },
                CorrectIndex = idx
            };
            currentQuiz.Questions.Add(newQ);
            StatusText.Text = "Ny fråga tillagd.";
            RefreshQuestions();
        }

        private bool ValidateInputs(out int correctIndex)
        {
            correctIndex = -1;
            if (string.IsNullOrWhiteSpace(QuestionBox.Text) ||
                string.IsNullOrWhiteSpace(Option1Box.Text) ||
                string.IsNullOrWhiteSpace(Option2Box.Text) ||
                string.IsNullOrWhiteSpace(Option3Box.Text) ||
                string.IsNullOrWhiteSpace(CorrectIndexBox.Text))
            {
                MessageBox.Show("Fyll i alla fält.");
                return false;
            }
            if (!int.TryParse(CorrectIndexBox.Text, out int idx) || idx < 1 || idx > 3)
            {
                MessageBox.Show("Rätt svar måste vara 1, 2 eller 3.");
                return false;
            }
            correctIndex = idx - 1;
            return true;
        }

        private async void SaveChangesClick(object sender, RoutedEventArgs e)
        {
            if (currentQuiz == null || currentPath == null)
            {
                MessageBox.Show("Inget quiz valt.");
                return;
            }

            await QuizStorage.SaveJsonAsync(currentQuiz, currentPath);
            StatusText.Text = "Ändringar sparade!";
        }

        private void BackToMenuClick(object sender, RoutedEventArgs e)
        {
            mainWindow.ShowMenu();
        }
    }
}
