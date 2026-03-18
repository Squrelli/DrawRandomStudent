namespace DrawRandomStudent.Services;

using DrawRandomStudent.Models;

public class FileService
{
    private readonly string _dataFolder;

    public FileService()
    {
        _dataFolder = Path.Combine(FileSystem.AppDataDirectory, "ClassData");
        EnsureDataFolderExists();
    }

    private void EnsureDataFolderExists()
    {
        if (!Directory.Exists(_dataFolder))
        {
            Directory.CreateDirectory(_dataFolder);
        }
    }

    public void SaveClass(ClassGroup classGroup)
    {
        var filePath = Path.Combine(_dataFolder, $"{classGroup.ClassName}.txt");
        var lines = new List<string>();

        foreach (var student in classGroup.Students)
        {
            lines.Add(student.ToString());
        }

        File.WriteAllLines(filePath, lines);
    }

    public ClassGroup LoadClass(string className)
    {
        var filePath = Path.Combine(_dataFolder, $"{className}.txt");
        var classGroup = new ClassGroup(className);

        if (File.Exists(filePath))
        {
            var lines = File.ReadAllLines(filePath);
            foreach (var line in lines)
            {
                if (!string.IsNullOrWhiteSpace(line))
                {
                    classGroup.Students.Add(Student.FromString(line));
                }
            }
        }

        return classGroup;
    }
    public List<string> GetAvailableClasses()
    {
        if (!Directory.Exists(_dataFolder))
            return new();

        return Directory.GetFiles(_dataFolder, "*.txt")
            .Where(f => Path.GetFileName(f) != "history.txt")
            .Select(f => Path.GetFileNameWithoutExtension(f))
            .ToList();
    }

    public void DeleteClass(string className)
    {
        var filePath = Path.Combine(_dataFolder, $"{className}.txt");
        if (File.Exists(filePath))
        {
            File.Delete(filePath);
        }
    }
}