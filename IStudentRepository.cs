using System.Collections.Generic;

namespace StudentManagementSystem
{
    /// <summary>
    /// Interface for student repository operations (data access layer).
    /// </summary>
    public interface IStudentRepository
    {
        /// <summary>
        /// Adds a new student to the repository.
        /// </summary>
        /// <param name="student">The student to add.</param>
        /// <returns>True if added successfully; false if already exists.</returns>
        bool AddStudent(Student student);

        /// <summary>
        /// Removes a student from the repository by faculty number.
        /// </summary>
        /// <param name="facultyNumber">The faculty number of the student to remove.</param>
        /// <returns>True if removed successfully; false if not found.</returns>
        bool RemoveStudent(string facultyNumber);

        /// <summary>
        /// Finds a student by their faculty number.
        /// </summary>
        /// <param name="facultyNumber">The faculty number to search for.</param>
        /// <returns>The student if found; otherwise, null.</returns>
        Student? FindStudentByFacultyNumber(string facultyNumber);

        /// <summary>
        /// Searches for students by name.
        /// </summary>
        /// <param name="searchTerm">The search term to match.</param>
        /// <returns>A list of matching students.</returns>
        List<Student> SearchStudentsByName(string searchTerm);

        /// <summary>
        /// Gets all students from the repository.
        /// </summary>
        /// <returns>A list of all students.</returns>
        List<Student> GetAllStudents();

        /// <summary>
        /// Gets the total number of students.
        /// </summary>
        int Count { get; }
    }
}
