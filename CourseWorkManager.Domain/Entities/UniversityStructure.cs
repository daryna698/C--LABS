using CourseWorkManager.Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CourseWorkManager.Entities
{
    // 1. Факультети
    public class Faculty
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public List<Department> Departments { get; set; }
    }

    // 2. Кафедри
    public class Department
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int? FacultyId { get; set; } // Nullable, щоб не сварилося
        public Faculty Faculty { get; set; }
        public List<Group> Groups { get; set; }
    }

    // 3. Групи (Розширена сутність)
    public class Group
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int? DepartmentId { get; set; }
        public Department Department { get; set; }
    }

    // 4. Наукові ступені
    public class ScientificDegree
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }

    // 5. Деталі викладача
    public class TeacherDetail
    {
        public int Id { get; set; }
        public int UserId { get; set; } // Зв'язок з User
        public User User { get; set; }
        public int? ScientificDegreeId { get; set; }
        public ScientificDegree ScientificDegree { get; set; }
        public string Position { get; set; } // Посада
    }

    // 6. Деталі студента
    public class StudentDetail
    {
        public int Id { get; set; }
        public int UserId { get; set; } // Зв'язок з User
        public User User { get; set; }
        public string RecordBookNumber { get; set; } // Заліковка
        public int EntryYear { get; set; }
    }

    // 7. Статуси роботи (Довідник)
    public class CourseWorkStatus
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }

    // 8. Етапи роботи
    public class WorkStage
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public bool IsCompleted { get; set; }
        public int CourseWorkId { get; set; }
        public CourseWork CourseWork { get; set; }
    }

    public class Consultation
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public string Room { get; set; }
        public int TeacherId { get; set; } 
    }

    public class Review
    {
        public int Id { get; set; }
        public string Text { get; set; }
        public int CourseWorkId { get; set; }
        public CourseWork CourseWork { get; set; }
    }
}