namespace Club_Management_System.Models
{
    public class CActivity
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Type { get; set; }
        public TimeOnly Date { get; set; }
        public List<Registration> Registrations { get; set; }
    }
}
