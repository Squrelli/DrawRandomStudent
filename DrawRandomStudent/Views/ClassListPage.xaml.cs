using DrawRandomStudent.Models;
using DrawRandomStudent.Services;

namespace DrawRandomStudent.Views;

public partial class ClassListPage : ContentPage
{
    private readonly DataManager _dataManager;

    public ClassListPage(DataManager dataManager)
    {
        InitializeComponent();
        _dataManager = dataManager;
        LoadStudents();
    }

    private void LoadStudents()
    {
        var classGroup = _dataManager.GetCurrentClass();
        StudentsView.ItemsSource = classGroup.Students;
    }

    private void OnAddStudentClicked(object sender, EventArgs e)
    {
        if (!string.IsNullOrWhiteSpace(StudentNameEntry.Text))
        {
            _dataManager.AddStudent(StudentNameEntry.Text);
            StudentNameEntry.Text = string.Empty;
        }
    }

    private void OnDeleteStudentClicked(object sender, EventArgs e)
    {
        var button = sender as Button;
        if (button?.BindingContext is Student student)
        {
            _dataManager.RemoveStudent(student.Name);
        }
    }

    private void OnPresenceChanged(object sender, CheckedChangedEventArgs e)
    {
        var checkbox = sender as CheckBox;
        if (checkbox?.BindingContext is Student student)
        {
            _dataManager.UpdateStudentPresence(student.Name, e.Value);
        }
    }

    private async void OnResetAnswersClicked(object sender, EventArgs e)
    {
        var answer = await DisplayAlertAsync("Potwierdź",
            "Wyzerować liczniki odpowiedzi wszystkich uczniów?",
            "Tak", "Anuluj");

        if (answer)
        {
            _dataManager.ResetAnswerCounts();
            await DisplayAlertAsync("Gotowe", "Liczniki zostały wyzerowane!", "OK");
        }
    }
}