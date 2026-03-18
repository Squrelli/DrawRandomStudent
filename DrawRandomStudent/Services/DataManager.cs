namespace DrawRandomStudent.Services;

using DrawRandomStudent.Models;

public class DataManager
{
    private readonly FileService _fileService;
    private ClassGroup _currentClass;

    public DataManager()
    {
        _fileService = new FileService();
    }

    public void CreateClass(string className)
    {
        _currentClass = new ClassGroup(className);
        _fileService.SaveClass(_currentClass);
    }

    public void LoadClass(string className)
    {
        _currentClass = _fileService.LoadClass(className);
    }

    public void AddStudent(string name)
    {
        if (_currentClass != null)
        {
            _currentClass.AddStudent(name);
            _fileService.SaveClass(_currentClass);
        }
    }

    public void RemoveStudent(string name)
    {
        if (_currentClass != null)
        {
            _currentClass.RemoveStudent(name);
            _fileService.SaveClass(_currentClass);
        }
    }

    public void UpdateStudentPresence(string name, bool isPresent)
    {
        var student = _currentClass?.Students.FirstOrDefault(s => s.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        if (student != null)
        {
            student.IsPresent = isPresent;
            _fileService.SaveClass(_currentClass);
        }
    }

    public ClassGroup GetCurrentClass() => _currentClass;

    public List<string> GetAvailableClasses() => _fileService.GetAvailableClasses();

    public void SaveClass()
    {
        if (_currentClass != null)
        {
            _fileService.SaveClass(_currentClass);
        }
    }

    public void DeleteClass(string className)
    {
        _fileService.DeleteClass(className);
    }

    public void ResetAnswerCounts()
    {
        if (_currentClass != null)
        {
            _currentClass.ResetAnswerCounts();
            _fileService.SaveClass(_currentClass);
        }
    }

    public int GetEligibleStudentsCount()
    {
        return _currentClass?.GetEligibleStudents().Count ?? 0;
    }
}