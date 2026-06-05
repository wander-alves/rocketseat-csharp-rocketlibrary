using Microsoft.Extensions.Primitives;

namespace RocketLibrary.Models
{
    public class Book
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public string Genre { get; set; } = string.Empty;
        public decimal Price { get; set; } = 0;
        public int Stock { get; set; } = 0;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime? UpdatedAt { get; set;  } = null;
        public static bool IsValidLength(string value)
        {
            if (value.Length < 2 || value.Length > 120)
            {
                return false;
            }
            return true;
        }

        public static bool IsGenreValid(string value)
        {
            List<string> AllowedGenres =
            [
                "romance",
                "ficção",
                "mistério"
            ];

            if (AllowedGenres.Contains(value))
            {
                return true;
            }
            return false;
        }

        public static bool IsPriceValid(decimal value)
        {
            if (value < 0)
            {
                return false;
            }

            return true;
        }

        public static bool IsStockValid(int value)
        {
            if (value < 0)
            {
                return false;
            }

            return true;
        }
    }    
}
