using ExcelDataReader;
using Mission06_Smith_Ethan.Models;
using System.Data;
using System.Linq;

namespace Mission06_Smith_Ethan.Services
{
    public class ExcelImportService
    {
        private readonly MovieContext _context;

        public ExcelImportService(MovieContext context)
        {
            _context = context;
        }

        public void Import(string filePath)
        {
            using var stream = File.Open(filePath, FileMode.Open, FileAccess.Read);

            using var reader = ExcelReaderFactory.CreateReader(stream);

            var result = reader.AsDataSet();

            DataTable table = result.Tables[0];

            for (int i = 1; i < table.Rows.Count; i++)
            {
                var row = table.Rows[i];

                string category = row[0]?.ToString()?.Trim();
                string title = row[1]?.ToString()?.Trim();
                string yearInput = row[2]?.ToString()?.Trim();
                string directorInput = row[3]?.ToString()?.Trim();
                string rating = row[4]?.ToString()?.Trim();
                string editedInput = row[5]?.ToString()?.Trim();
                string lentTo = row[6]?.ToString()?.Trim();
                string notes = row[7]?.ToString()?.Trim();

                if (string.IsNullOrEmpty(title))
                    continue;

                var movie = new Movie
                {
                    Category = category,
                    Title = title,
                    Year = ParseYear(yearInput),
                    Director = ParseDirector(directorInput),
                    Rating = rating,
                    Edited = ParseEdited(editedInput),
                    LentTo = string.IsNullOrWhiteSpace(lentTo) ? null : lentTo,
                    Notes = TrimNotes(notes)
                };

                _context.Movies.Add(movie);
            }

            _context.SaveChanges();
        }

        private int ParseYear(string input)
        {
            if (string.IsNullOrEmpty(input))
                return 0;

            string digits = new string(input.TakeWhile(char.IsDigit).ToArray());

            if (int.TryParse(digits, out int year))
                return year;

            return 0;
        }

        private string ParseDirector(string input)
        {
            if (string.IsNullOrEmpty(input))
                return "";

            return input.Split(',')[0].Trim();
        }

        private bool? ParseEdited(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return null;

            input = input.ToLower();

            if (input == "yes" || input == "true")
                return true;

            return null;
        }

        private string TrimNotes(string notes)
        {
            if (string.IsNullOrEmpty(notes))
                return null;

            return notes.Length > 25 ? notes.Substring(0, 25) : notes;
        }
    }
}
