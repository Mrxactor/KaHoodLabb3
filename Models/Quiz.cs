using System.Collections.Generic;

namespace KaHoodLabb3.Models
{
    // Representerar ett quiz med ett namn och en lista av frågor.
    public class Quiz
    {
        public string Name { get; set; } = string.Empty;
        public List<Question> Questions { get; set; } = new List<Question>();

        // Parameterlös för deserialisering
        public Quiz() { }

        public Quiz(string name, List<Question> questions)
        {
            Name = name;
            Questions = questions ?? new List<Question>();
        }
    }
}
