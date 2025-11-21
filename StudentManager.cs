using System;
using System.Collections.Generic;
using System.Linq;

namespace StudentManagementSystem
{
    /// <summary>
    /// Manages student data and provides repository and service operations.
    /// </summary>
    public class StudentManager : IStudentRepository, IStudentService
    {
        private readonly List<Student> students;

        /// <summary>
        /// Initializes a new instance of the StudentManager class.
        /// </summary>
        public StudentManager()
        {
            students = new List<Student>();
        }

        /// <summary>
        /// Gets all students as a defensive copy of the collection.
        /// </summary>
        /// <returns>A list of all students.</returns>
        public List<Student> GetAllStudents()
        {
            return new List<Student>(students);
        }

        /// <summary>
        /// Gets the total number of students in the system.
        /// </summary>
        public int Count
        {
            get { return students.Count; }
        }

        /// <summary>
        /// Adds a new student to the system.
        /// </summary>
        /// <param name="student">The student to add.</param>
        /// <returns>True if the student was added successfully; false if a student with the same faculty number already exists.</returns>
        /// <exception cref="ArgumentNullException">Thrown when student is null.</exception>
        public bool AddStudent(Student student)
        {
            if (student == null)
            {
                throw new ArgumentNullException(nameof(student), "Студентът не може да бъде null!");
            }

            if (FindStudentByFacultyNumber(student.FacultyNumber) != null)
            {
                return false;
            }

            students.Add(student);
            return true;
        }

        /// <summary>
        /// Removes a student from the system by faculty number.
        /// </summary>
        /// <param name="facultyNumber">The faculty number of the student to remove.</param>
        /// <returns>True if the student was removed successfully; false if the student was not found.</returns>
        public bool RemoveStudent(string facultyNumber)
        {
            Student? studentToRemove = FindStudentByFacultyNumber(facultyNumber);
            
            if (studentToRemove != null)
            {
                students.Remove(studentToRemove);
                return true;
            }

            return false;
        }

        /// <summary>
        /// Finds a student by their faculty number.
        /// </summary>
        /// <param name="facultyNumber">The faculty number to search for.</param>
        /// <returns>The student if found; otherwise, null.</returns>
        public Student? FindStudentByFacultyNumber(string facultyNumber)
        {
            if (string.IsNullOrWhiteSpace(facultyNumber))
            {
                return null;
            }

            foreach (Student student in students)
            {
                if (student.FacultyNumber.Equals(facultyNumber.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    return student;
                }
            }

            return null;
        }

        /// <summary>
        /// Searches for students by name (first, middle, or last name).
        /// </summary>
        /// <param name="searchTerm">The search term to match against student names.</param>
        /// <returns>A list of students matching the search term.</returns>
        public List<Student> SearchStudentsByName(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                return new List<Student>();
            }

            return students.Where(s => 
                s.FirstName.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                s.MiddleName.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                s.LastName.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                s.GetFullName().Contains(searchTerm, StringComparison.OrdinalIgnoreCase)
            ).ToList();
        }

        /// <summary>
        /// Gets all students sorted by average grade in descending order.
        /// </summary>
        /// <returns>A list of students sorted by average grade (highest to lowest).</returns>
        public List<Student> GetStudentsSortedByGrade()
        {
            return students.OrderByDescending(s => s.AverageGrade).ToList();
        }

        /// <summary>
        /// Gets all excellent students (average grade >= 5.50) sorted by grade.
        /// </summary>
        /// <returns>A list of excellent students sorted by average grade (highest to lowest).</returns>
        public List<Student> GetExcellentStudents()
        {
            return students.Where(s => s.IsExcellent())
                          .OrderByDescending(s => s.AverageGrade)
                          .ToList();
        }

        /// <summary>
        /// Calculates the average grade of all students in the system.
        /// </summary>
        /// <returns>The average grade of all students, or 0.0 if there are no students.</returns>
        public double GetAverageGradeOfAllStudents()
        {
            if (students.Count == 0)
            {
                return 0.0;
            }

            return students.Average(s => s.AverageGrade);
        }

        /// <summary>
        /// Removes all students from the system.
        /// </summary>
        public void ClearAllStudents()
        {
            students.Clear();
        }

        /// <summary>
        /// Gets statistical information about all students in the system.
        /// </summary>
        /// <returns>A formatted string containing student statistics.</returns>
        public string GetStatistics()
        {
            if (students.Count == 0)
            {
                return "Няма регистрирани студенти.";
            }

            int excellentCount = students.Count(s => s.IsExcellent());
            double averageGrade = GetAverageGradeOfAllStudents();
            int maxCourse = students.Max(s => s.Course);
            int minCourse = students.Min(s => s.Course);

            return $"Общ брой студенти: {students.Count}\n" +
                   $"Отлични студенти: {excellentCount}\n" +
                   $"Среден успех на всички: {averageGrade:F2}\n" +
                   $"Курсове: {minCourse} - {maxCourse}";
        }
    }
}
