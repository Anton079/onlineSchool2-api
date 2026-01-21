namespace online_school.Enrolments.Dto
{
    public class EnrolmentUpdateRequest
    {
        public int StudentId { get; set; }
        public int OldCourseId { get; set; }
        public int NewCourseId { get; set; }
    }
}
