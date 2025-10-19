using Microsoft.EntityFrameworkCore;
using Wordle.Data;
using Wordle.Models;
using System;
using System.IO;
using System.Linq;

namespace Wordle
{
    public static class SeedData
    {
        public static void Initialize(IServiceProvider serviceProvider)
        {
            using var context = new WordleContext(
                serviceProvider.GetRequiredService<DbContextOptions<WordleContext>>());

            // Als de DB al gevuld is, niets doen
            if (context.Words.Any()) return;

            // Pad naar je woordenlijst
            var path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "words.txt");

            if (!File.Exists(path))
            {
                throw new FileNotFoundException($"Kon woordenlijst niet vinden: {path}");
            }

            var words = File.ReadAllLines(path)
                            .Where(w => w.Length == 5)
                            .Select(w => new WordModel { Letters = w.ToUpper() });

            context.Words.AddRange(words);
            context.SaveChanges();
        }
    }
}