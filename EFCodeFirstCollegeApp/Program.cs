using System;

namespace EFCodeFirstCollegeApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using (var context = new SchoolContext())
            {
                var grade = new Grade()
                {
                    GradeName = "Grade 11"
                };

                var student = new Student()
                {
                    StudentName = "Ayesha",
                    Grade = grade
                };

                context.Students.Add(student);
                context.SaveChanges();

                Console.WriteLine("Student added successfully.");
                Console.WriteLine("Student Name: " + student.StudentName);
                Console.WriteLine("Generated Student ID: " + student.StudentID);
            }

            Console.WriteLine("Press any key to exit.");
            Console.ReadKey();
        }
    }
}
