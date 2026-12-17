using System;
using System.Collections.Generic;

namespace Sti.Report.Test
{
    internal class Student
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string NationalCode { get; set; }
        public int Score { get; set; }
        public long BedPrice { get; set; }
        public static List<Student> GetStudents(int count)
        {
            Random rnd = new Random();
            List<Student> students = new List<Student>();
            for (int i = 0; i < count; i++)
            {
                students.Add(new Student()
                {
                    Id = i + 1,
                    FullName = Guid.NewGuid().ToString(),
                    NationalCode = rnd.Next(10000000, 99999999).ToString(),
                    BedPrice = rnd.Next(100000, 999999) * 1000,
                    Score = i + 1
                });
            }
            return students;
        }
    }
}
