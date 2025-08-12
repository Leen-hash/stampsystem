using stam.Models;

namespace s.Models
{
    public class Section
    {

        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        public string HeadName { get; set; } = string.Empty;

        // FK
        public int DepartmentId { get; set; }
        public Department? Department { get; set; }
        //realtionship
        public ICollection<Unit> Units { get; set; } = new List<Unit>();
    }
}
