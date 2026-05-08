namespace Hospital_Management.DTOs
{
    public class DoctorDto
    {
        public string Name { get; set; }
        public string Specialization { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
    }
}
