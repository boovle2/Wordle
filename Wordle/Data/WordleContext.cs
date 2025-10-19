using Microsoft.EntityFrameworkCore;
using Wordle.Models;

namespace Wordle.Data
{
    public class WordleContext : DbContext
    {
        public WordleContext(DbContextOptions<WordleContext> options)
            : base(options)
        {
        }

        public DbSet<WordModel> Words { get; set; }
        public DbSet<WordleModel> GameWords { get; set; }
    }
}