namespace s.Models
{
    public class Department
    {

        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;


        public string ManagerName { get; set; } = string.Empty;


        //relationship
        public ICollection<Section> Sections { get; set; } = new List<Section>();






    }
}
