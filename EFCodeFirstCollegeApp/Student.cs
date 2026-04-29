namespace EFCodeFirstCollegeApp
{
    public class Student
    {
        public int StudentID { get; set; }

        public string StudentName { get; set; }

        public int GradeID { get; set; }

        public virtual Grade Grade { get; set; }
    }
}
