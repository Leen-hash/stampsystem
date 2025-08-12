namespace s.Models
{
    public class Unit
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        public string HeadName { get; set; } = string.Empty;

        // FK
        public int SectionId { get; set; }
        public Section? Section { get; set; }
    }
}
