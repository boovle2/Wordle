namespace Wordle.Models
{
    public class WordModel
    {
        public int Id { get; set; }                // primary key
        public string Letters { get; set; } = "";  // 5-letter woord
    }
}