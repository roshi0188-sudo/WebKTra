namespace WebKTra.Models
{
    public class Course
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Image { get; set; }
        public int Credits { get; set; }
        public string Lecturer { get; set; }
        public int CategoryId { get; set; }
        public Category Category { get; set; }
    }
}
