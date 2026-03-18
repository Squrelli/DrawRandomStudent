namespace DrawRandomStudent.Models;

using System.ComponentModel;
using System.Runtime.CompilerServices;

public class Student : INotifyPropertyChanged
{
    private string _name;
    private bool _isPresent = true;
    private int _drawsUntilEligible = 0;

    public string Name
    {
        get => _name;
        set => SetProperty(ref _name, value);
    }

    public bool IsPresent
    {
        get => _isPresent;
        set => SetProperty(ref _isPresent, value);
    }

    public int DrawsUntilEligible
    {
        get => _drawsUntilEligible;
        set => SetProperty(ref _drawsUntilEligible, value);
    }

    public event PropertyChangedEventHandler PropertyChanged;

    public Student() { }

    public Student(string name)
    {
        _name = name;
        _isPresent = true;
        _drawsUntilEligible = 0;
    }

    protected void SetProperty<T>(ref T backingStore, T value, [CallerMemberName] string propertyName = "")
    {
        if (EqualityComparer<T>.Default.Equals(backingStore, value))
            return;

        backingStore = value;
        OnPropertyChanged(propertyName);
    }

    protected void OnPropertyChanged([CallerMemberName] string name = "")
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }

    public override string ToString()
    {
        return $"{Name}|{IsPresent}|{DrawsUntilEligible}";
    }

    public static Student FromString(string line)
    {
        var parts = line.Split('|');
        if (parts.Length < 3)
            return new Student(line.Trim());

        return new Student(parts[0])
        {
            IsPresent = bool.TryParse(parts[1], out var p) ? p : true,
            DrawsUntilEligible = int.TryParse(parts[2], out var t) ? t : 0
        };
    }
}