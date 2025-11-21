using System;

namespace StudentManagementSystem
{
    /// <summary>
    /// Represents a student in the student management system.
    /// </summary>
    public class Student
    {
        private string firstName = string.Empty;
        private string middleName = string.Empty;
        private string lastName = string.Empty;
        private string facultyNumber = string.Empty;
        private string specialty = string.Empty;
        private int course;
        private double averageGrade;

        /// <summary>
        /// Initializes a new instance of the Student class with default values.
        /// </summary>
        public Student()
        {
            firstName = string.Empty;
            middleName = string.Empty;
            lastName = string.Empty;
            facultyNumber = string.Empty;
            specialty = string.Empty;
            course = 1;
            averageGrade = 0.0;
        }

        /// <summary>
        /// Initializes a new instance of the Student class with specified values.
        /// </summary>
        /// <param name="firstName">The first name of the student.</param>
        /// <param name="middleName">The middle name of the student.</param>
        /// <param name="lastName">The last name of the student.</param>
        /// <param name="facultyNumber">The faculty number of the student.</param>
        /// <param name="specialty">The specialty/major of the student.</param>
        /// <param name="course">The course year (1-6).</param>
        /// <param name="averageGrade">The average grade (2.00-6.00).</param>
        public Student(string firstName, string middleName, string lastName,
                      string facultyNumber, string specialty, int course, double averageGrade)
        {
            FirstName = firstName;
            MiddleName = middleName;
            LastName = lastName;
            FacultyNumber = facultyNumber;
            Specialty = specialty;
            Course = course;
            AverageGrade = averageGrade;
        }

        /// <summary>
        /// Gets or sets the first name of the student.
        /// </summary>
        /// <exception cref="ArgumentException">Thrown when the value is null, empty, or whitespace.</exception>
        public string FirstName
        {
            get { return firstName; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Първото име не може да бъде празно!");
                }
                firstName = value.Trim();
            }
        }

        /// <summary>
        /// Gets or sets the middle name of the student.
        /// </summary>
        public string MiddleName
        {
            get { return middleName; }
            set { middleName = value?.Trim() ?? string.Empty; }
        }

        /// <summary>
        /// Gets or sets the last name of the student.
        /// </summary>
        /// <exception cref="ArgumentException">Thrown when the value is null, empty, or whitespace.</exception>
        public string LastName
        {
            get { return lastName; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Фамилията не може да бъде празна!");
                }
                lastName = value.Trim();
            }
        }

        /// <summary>
        /// Gets or sets the faculty number of the student.
        /// </summary>
        /// <exception cref="ArgumentException">Thrown when the value is null, empty, or whitespace.</exception>
        public string FacultyNumber
        {
            get { return facultyNumber; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Факултетният номер не може да бъде празен!");
                }
                facultyNumber = value.Trim();
            }
        }

        /// <summary>
        /// Gets or sets the specialty/major of the student.
        /// </summary>
        public string Specialty
        {
            get { return specialty; }
            set { specialty = value?.Trim() ?? string.Empty; }
        }

        /// <summary>
        /// Gets or sets the course year (1-6).
        /// </summary>
        /// <exception cref="ArgumentException">Thrown when the value is not between 1 and 6.</exception>
        public int Course
        {
            get { return course; }
            set
            {
                if (value < 1 || value > 6)
                {
                    throw new ArgumentException("Курсът трябва да е между 1 и 6!");
                }
                course = value;
            }
        }

        /// <summary>
        /// Gets or sets the average grade (2.00-6.00).
        /// </summary>
        /// <exception cref="ArgumentException">Thrown when the value is not between 2.00 and 6.00.</exception>
        public double AverageGrade
        {
            get { return averageGrade; }
            set
            {
                if (value < 2.00 || value > 6.00)
                {
                    throw new ArgumentException("Средният успех трябва да е между 2.00 и 6.00!");
                }
                averageGrade = Math.Round(value, 2);
            }
        }

        /// <summary>
        /// Gets the full name of the student (first, middle, and last name).
        /// </summary>
        /// <returns>The full name of the student.</returns>
        public string GetFullName()
        {
            if (string.IsNullOrWhiteSpace(middleName))
            {
                return $"{firstName} {lastName}";
            }
            return $"{firstName} {middleName} {lastName}";
        }

        /// <summary>
        /// Gets detailed information about the student.
        /// </summary>
        /// <returns>A formatted string with all student details.</returns>
        public string GetStudentInfo()
        {
            return $"Име: {GetFullName()}\n" +
                   $"Факултетен номер: {facultyNumber}\n" +
                   $"Специалност: {specialty}\n" +
                   $"Курс: {course}\n" +
                   $"Среден успех: {averageGrade:F2}";
        }

        /// <summary>
        /// Returns a string representation of the student.
        /// </summary>
        /// <returns>A string containing the full name and faculty number.</returns>
        public override string ToString()
        {
            return $"{GetFullName()} ({facultyNumber})";
        }

        /// <summary>
        /// Determines whether the student is excellent (average grade >= 5.50).
        /// </summary>
        /// <returns>True if the student is excellent; otherwise, false.</returns>
        public bool IsExcellent()
        {
            return averageGrade >= 5.50;
        }
    }
}
