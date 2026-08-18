namespace PersonalDiary.Data
{
    public class DiaryEntryTag
    {
        public int DiaryEntryId { get; set; }
        public DiaryEntry? DiaryEntry { get; set; }

        public int TagId { get; set; }
        public Tag? Tag { get; set; }
    }
}
