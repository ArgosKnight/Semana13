namespace Laboratorio13.Responses
{
    public class EnrollmentResponse
    {
        public int IdEnrollment { get; set; }

        public int StudentId { get; set; }
        public string StudentName { get; set; }

        public int CourseId { get; set; }
        public string CourseName { get; set; }

        public DateTime Date { get; set; }
    }
}