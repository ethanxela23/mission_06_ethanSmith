using Microsoft.AspNetCore.Mvc;
using Mission06_Smith_Ethan.Models;
using Mission06_Smith_Ethan.Services;

namespace Mission06_Smith_Ethan.Controllers
{
    public class MovieController : Controller
    {
        private readonly MovieContext _context;
        private readonly ExcelImportService _excelService;

        public MovieController(MovieContext temp, ExcelImportService excelService)
        {
            _context = temp;
            _excelService = excelService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult AddMovie()
        {
            return View();
        }

        [HttpPost]
        public IActionResult AddMovie(Movie m, string YearInput, string DirectorInput)
        {
            if (!string.IsNullOrEmpty(YearInput))
            {
                var digits = new string(YearInput.TakeWhile(char.IsDigit).ToArray());
                if (int.TryParse(digits, out int parsedYear))
                {
                    m.Year = parsedYear;
                }
                else
                {
                    ModelState.AddModelError("Year", "Invalid year format");
                }
            }

            if (!string.IsNullOrEmpty(DirectorInput))
            {
                m.Director = DirectorInput.Split(',')[0].Trim();
            }

            if (ModelState.IsValid)
            {
                _context.Movies.Add(m);
                _context.SaveChanges();
                return View("Confirmation", m);
            }

            return View(m);
        }

        public IActionResult ImportFromExcel()
        {
            string path = Path.Combine(
                Directory.GetCurrentDirectory(),
                "Data",
                "Imports",
                "JoelMovies.xlsx"
            );

            _excelService.Import(path);

            return Content("Import complete!");
        }
    }
}
