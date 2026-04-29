using System.Collections.Generic;

namespace EFCodeFirstCollegeApp
{
    public class Grade
    {
        public int GradeID { get; set; }

        public string GradeName { get; set; }

        public virtual ICollection<Student> Students { get; set; }
    }
}
