namespace KaHoodLabb3.Models
{
    // Representerar en fråga i ett quiz.
    public class Question
    {
        public string Text { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string[] Options { get; set; } = new string[3];
        public int CorrectIndex { get; set; }
        public string? ImagePath { get; set; }

        // Parameterlös (krävs för deserialisering)
        public Question() { }

        public Question(string text, string[] options, int correctIndex, string category = "", string? imagePath = null)
        {
            Text = text;
            Options = options;
            CorrectIndex = correctIndex;
            Category = category;
            ImagePath = imagePath;
        }
    }
}
