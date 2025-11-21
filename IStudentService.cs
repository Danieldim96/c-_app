using System.Collections.Generic;

namespace StudentManagementSystem
{
    /// <summary>
    /// Interface for student service operations (business logic layer).
    /// </summary>
    public interface IStudentService
    {
        /// <summary>
        /// Gets all students sorted by average grade in descending order.
        /// </summary>
        /// <returns>A list of students sorted by grade.</returns>
        List<Student> GetStudentsSortedByGrade();

        /// <summary>
        /// Gets all excellent students (average grade >= 5.50).
        /// </summary>
        /// <returns>A list of excellent students.</returns>
        List<Student> GetExcellentStudents();

        /// <summary>
        /// Calculates the average grade of all students.
        /// </summary>
        /// <returns>The average grade.</returns>
        double GetAverageGradeOfAllStudents();

        /// <summary>
        /// Gets statistical information about students.
        /// </summary>
        /// <returns>A formatted string with statistics.</returns>
        string GetStatistics();
    }
}
