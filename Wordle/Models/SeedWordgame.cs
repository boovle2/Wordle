using Microsoft.EntityFrameworkCore;
using Wordle.Data;

namespace Wordle.Models
{
    public class SeedWordgame
    {
        public static void Initialize(IServiceProvider serviceProvider)
        {
            using var context = new WordleContext(
                serviceProvider.GetRequiredService<DbContextOptions<WordleContext>>());

            // Als de DB al gevuld is, niets doen
            if (context.GameWords.Any()) return;

            // Pad naar je woordenlijst
            var path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "WordleWords.txt");

            if (!File.Exists(path))
            {
                throw new FileNotFoundException($"Kon woordenlijst niet vinden: {path}");
            }

            var words = File.ReadAllLines(path)
                            .Where(w => w.Length == 5)
                            .Select(w => new WordleModel { Letters = w.ToUpper() });

            context.GameWords.AddRange(words);
            context.SaveChanges();
        }

    }
}
