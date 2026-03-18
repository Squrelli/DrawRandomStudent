namespace DrawRandomStudent.Models;

using System.Collections.ObjectModel;

public class ClassGroup
{
    public string ClassName { get; set; }
    public ObservableCollection<Student> Students { get; set; } = new();

    public ClassGroup() { }

    public ClassGroup(string className)
    {
        ClassName = className;
        Students = new();
    }

    public void AddStudent(string name)
    {
        if (!Students.Any(s => s.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
        {
            Students.Add(new Student(name));
        }
    }

    public void RemoveStudent(string name)
    {
        var studentToRemove = Students.FirstOrDefault(s => s.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        if (studentToRemove != null)
        {
            Students.Remove(studentToRemove);
        }
    }

    public List<Student> GetEligibleStudents()
    {
        return Students.Where(s => s.IsPresent && s.DrawsUntilEligible <= 0).ToList();
    }

    public void DecrementDrawCounters()
    {
        foreach (var student in Students)
        {
            if (student.DrawsUntilEligible > 0)
            {
                student.DrawsUntilEligible--;
            }
        }
    }

    public void ResetAnswerCounts()
    {
        foreach (var student in Students)
        {
            student.DrawsUntilEligible = 0;
        }
    }
}