namespace Day_1.Model
{
    public class Department
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Location { get; set; }
        public string Manger { get; set; }

        public ICollection<Student> Students { get; set; }= new HashSet<Student>();
    }
}
