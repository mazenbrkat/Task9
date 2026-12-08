
using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace StudentSystem.Models
{
    public class Student
    {
        public int StudentId { get; set; }

        [MaxLength(100)]
        public string? Name { get; set; }

        [StringLength(10, MinimumLength = 10)]
        [Unicode(false)]
        public string? PhoneNumber { get; set; }

        public DateTime RegisteredOn { get; set; }

        public DateTime? Birthday { get; set; }

        public ICollection<Homework> Homeworks { get; set; }
        public ICollection<StudentCourse> StudentCourses { get; set; }
    }
}

