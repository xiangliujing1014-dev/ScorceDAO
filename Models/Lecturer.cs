namespace wsADO.Models
{
    public class Lecturer
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public List<Course> Courses { get; set; } = new List<Course>();
    }
}