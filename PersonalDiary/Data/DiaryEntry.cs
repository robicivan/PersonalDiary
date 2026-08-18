namespace PersonalDiary.Data
{
    public class DiaryEntry
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public bool IsEncrypted { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public int UserId { get; set; }
        public User? User { get; set; }

        public ICollection<DiaryEntryTag> EntryTags { get; set; } = new List<DiaryEntryTag>();

        public IReadOnlyList<string> GetTagList() =>
            EntryTags
                .Where(entryTag => entryTag.Tag != null)
                .Select(entryTag => entryTag.Tag!.Name)
                .ToList();
    }
}
