using System.Collections.Generic;

namespace CokluDilSozlugu.Domain.Entities
{
    public class Language
    {
        public int Id { get; set; }

        public string Code { get; set; } = string.Empty;        // "tr", "en"
        public string DisplayName { get; set; } = string.Empty; // "Türkçe", "English"

        public ICollection<WordEntry> Words { get; set; } = new List<WordEntry>();
    }
}
