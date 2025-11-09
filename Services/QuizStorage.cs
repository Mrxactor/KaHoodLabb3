using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Xml.Serialization;
using KaHoodLabb3.Models;

namespace KaHoodLabb3.Services
{
    public static class QuizStorage
    {
        // JSON-inställningar för indenterad (läsbar) text
        private static readonly JsonSerializerOptions jsonOptions = new JsonSerializerOptions
        {
            WriteIndented = true
        };

        // 🔹 Spara quiz i JSON, XML och CSV samtidigt
        public static async Task SaveJsonAsync(Quiz quiz, string jsonPath)
        {
            try
            {
                // JSON
                string json = JsonSerializer.Serialize(quiz, jsonOptions);
                await File.WriteAllTextAsync(jsonPath, json, Encoding.UTF8);

                // XML
                string xmlPath = Path.ChangeExtension(jsonPath, ".xml");
                await SaveXmlAsync(quiz, xmlPath);

                // CSV
                string csvPath = Path.ChangeExtension(jsonPath, ".csv");
                await SaveCsvAsync(quiz, csvPath);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Fel vid sparande: {ex.Message}");
            }
        }

        // 🔹 Ladda quiz (JSON som standard)
        public static async Task<Quiz?> LoadJsonAsync(string path)
        {
            try
            {
                if (!File.Exists(path))
                    return null;

                string json = await File.ReadAllTextAsync(path, Encoding.UTF8);
                return JsonSerializer.Deserialize<Quiz>(json, jsonOptions);
            }
            catch
            {
                return null;
            }
        }

        // 🔹 Spara som XML
        private static async Task SaveXmlAsync(Quiz quiz, string path)
        {
            try
            {
                await Task.Run(() =>
                {
                    var serializer = new XmlSerializer(typeof(Quiz));
                    using var stream = new FileStream(path, FileMode.Create);
                    serializer.Serialize(stream, quiz);
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Fel vid XML-sparande: {ex.Message}");
            }
        }

        // 🔹 Spara som CSV (enkel tabellstruktur)
        private static async Task SaveCsvAsync(Quiz quiz, string path)
        {
            try
            {
                var sb = new StringBuilder();
                sb.AppendLine("Question,Option1,Option2,Option3,CorrectIndex,Category,ImagePath");

                foreach (var q in quiz.Questions)
                {
                    string line = string.Join(",",
                        Escape(q.Text),
                        Escape(q.Options[0]),
                        Escape(q.Options[1]),
                        Escape(q.Options[2]),
                        q.CorrectIndex,
                        Escape(q.Category),
                        Escape(q.ImagePath ?? "")
                    );
                    sb.AppendLine(line);
                }

                await File.WriteAllTextAsync(path, sb.ToString(), Encoding.UTF8);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Fel vid CSV-sparande: {ex.Message}");
            }
        }

        // 🔹 Hjälpmetod för att hantera kommatecken i text
        private static string Escape(string input)
        {
            if (input.Contains(",") || input.Contains("\""))
            {
                input = input.Replace("\"", "\"\"");
                return $"\"{input}\"";
            }
            return input;
        }

        // 🔹 Hämta alla quizfiler (JSON, XML, CSV) från AppData
        public static List<string> GetAllQuizFiles()
        {
            var files = new List<string>();
            var folder = AppPaths.AppFolder;

            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);

            files.AddRange(Directory.GetFiles(folder, "*.json"));
            files.AddRange(Directory.GetFiles(folder, "*.xml"));
            files.AddRange(Directory.GetFiles(folder, "*.csv"));

            return files;
        }
    }
}
