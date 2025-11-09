using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using KaHoodLabb3.Models;
using KaHoodLabb3.Services;

namespace KaHoodLabb3.Views
{
    public partial class PlayView : UserControl
    {
        private readonly MainWindow mainWindow;
        private List<Quiz> allQuizzes = new();
        private Quiz currentQuiz;
        private List<Question> currentQuestions = new();
        private int currentIndex;
        private int correctAnswers;

        public PlayView(MainWindow window)
        {
            InitializeComponent();
            mainWindow = window;
            Loaded += async (s, e) => await LoadQuizList();
        }

        // 🔹 Ladda quiz från AppData — endast JSON-filer visas
        private async Task LoadQuizList()
        {
            if (QuizList == null) return;
            QuizList.Items.Clear();
            allQuizzes.Clear();

            var folder = AppPaths.AppFolder;
            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);

            // ✅ Endast JSON-filer visas i listan
            var files = Directory.GetFiles(folder, "*.json");

            foreach (var file in files)
            {
                var quiz = await QuizStorage.LoadJsonAsync(file);
                if (quiz != null)
                {
                    // Undvik dubbletter om flera filer har samma namn
                    if (!allQuizzes.Any(q => q.Name.Equals(quiz.Name, StringComparison.OrdinalIgnoreCase)))
                    {
                        allQuizzes.Add(quiz);
                        QuizList.Items.Add(quiz.Name);
                    }
                }
            }

            // 🔸 Lägg till kategorier
            CategoryFilterBox.Items.Clear();
            CategoryFilterBox.Items.Add(new ComboBoxItem { Content = "Alla kategorier", IsSelected = true });

            var categories = allQuizzes
                .SelectMany(q => q.Questions.Select(qq => qq.Category))
                .Where(c => !string.IsNullOrWhiteSpace(c))
                .Distinct()
                .OrderBy(c => c);

            foreach (var cat in categories)
            {
                CategoryFilterBox.Items.Add(new ComboBoxItem { Content = cat });
            }
        }


        private void CategoryFilterChanged(object sender, SelectionChangedEventArgs e)
        {
            if (QuizList == null || CategoryFilterBox == null) return;

            if (CategoryFilterBox.SelectedItem is ComboBoxItem item)
            {
                string selected = item.Content.ToString();
                QuizList.Items.Clear();

                foreach (var quiz in allQuizzes)
                {
                    if (selected == "Alla kategorier" ||
                        quiz.Questions.Any(q => q.Category.Equals(selected, StringComparison.OrdinalIgnoreCase)))
                        QuizList.Items.Add(quiz.Name);
                }
            }
        }

        private void StartQuizClick(object sender, RoutedEventArgs e)
        {
            if (QuizList.SelectedItem == null)
            {
                MessageBox.Show("Välj ett quiz först!");
                return;
            }

            string selectedName = QuizList.SelectedItem.ToString();
            currentQuiz = allQuizzes.FirstOrDefault(q => q.Name == selectedName);
            if (currentQuiz == null) return;

            currentQuestions = currentQuiz.Questions.OrderBy(q => Guid.NewGuid()).ToList();
            currentIndex = 0;
            correctAnswers = 0;

            QuizSelectionPanel.Visibility = Visibility.Collapsed;
            QuizPanel.Visibility = Visibility.Visible;
            BackButton.Visibility = Visibility.Collapsed;
            ResultText.Text = "";
            ShowNextQuestion();
        }

        private void ShowNextQuestion()
        {
            if (currentIndex >= currentQuestions.Count)
            {
                ResultText.Text = $"Quiz klart! Du fick {correctAnswers} av {currentQuestions.Count} rätt.";
                OptionsPanel.Visibility = Visibility.Collapsed;
                BackButton.Visibility = Visibility.Visible;
                return;
            }

            var q = currentQuestions[currentIndex];
            QuestionText.Text = q.Text;
            Option1.Content = q.Options[0];
            Option2.Content = q.Options[1];
            Option3.Content = q.Options[2];

            if (!string.IsNullOrWhiteSpace(q.ImagePath) && File.Exists(q.ImagePath))
            {
                QuestionImage.Source = new System.Windows.Media.Imaging.BitmapImage(new Uri(q.ImagePath));
                QuestionImage.Visibility = Visibility.Visible;
            }
            else
            {
                QuestionImage.Visibility = Visibility.Collapsed;
            }
        }

        private void OptionClick(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn)
            {
                var q = currentQuestions[currentIndex];
                int selectedIndex = btn == Option1 ? 0 : btn == Option2 ? 1 : 2;

                if (selectedIndex == q.CorrectIndex)
                {
                    correctAnswers++;
                    ResultText.Text = "Rätt!";
                }
                else
                {
                    ResultText.Text = $"Fel! Rätt svar: {q.Options[q.CorrectIndex]}";
                }

                currentIndex++;
                double percent = (double)correctAnswers / currentQuestions.Count * 100;
                ResultText.Text += $" ({correctAnswers}/{currentQuestions.Count} = {percent:F1}% rätt)";
                ShowNextQuestion();
            }
        }

        private void BackToMenuClick(object sender, RoutedEventArgs e)
        {
            QuizPanel.Visibility = Visibility.Collapsed;
            QuizSelectionPanel.Visibility = Visibility.Visible;
            BackButton.Visibility = Visibility.Collapsed;
            QuestionText.Text = "";
            ResultText.Text = "";
            _ = LoadQuizList();
            mainWindow.ShowMenu();
        }
    }
}
