using Day_1.Validations;

namespace Day_1.DTOs
{
    public class DepartmentDto
    {
        public int Id { get; set; }
        [UniqueName]
        public string Name { get; set; }
        public string Location { get; set; }
        public string Manger { get; set; }
    }
}
