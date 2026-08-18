namespace PersonalDiary.Data
{
    public class Tag
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int UserId { get; set; }
        public User? User { get; set; }

        public ICollection<DiaryEntryTag> EntryTags { get; set; } = new List<DiaryEntryTag>();
    }
}
