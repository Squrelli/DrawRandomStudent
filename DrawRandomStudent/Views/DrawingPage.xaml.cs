using DrawRandomStudent.Services;

namespace DrawRandomStudent.Views;

public partial class DrawingPage : ContentPage
{
    private readonly DataManager _dataManager;
    private readonly DrawingService _drawingService;

    public DrawingPage(DataManager dataManager)
    {
        InitializeComponent();
        _dataManager = dataManager;
        _drawingService = new DrawingService();
    }

    private async void OnDrawButtonClicked(object sender, EventArgs e)
    {
        DrawButton.IsEnabled = false;
        ResultFrame.IsVisible = false;
        NoStudentsFrame.IsVisible = false;

        await AnimateWheel();

        var drawnStudent = _drawingService.DrawStudent(_dataManager.GetCurrentClass());

        if (drawnStudent != null)
        {
            ResultLabel.Text = drawnStudent.Name;
            ResultFrame.IsVisible = true;

            if (_drawingService.WasAnswerCountReset)
            {
                NoStudentsFrame.IsVisible = true;
                await DisplayAlertAsync("Liczniki wyzerowane",
                    "Wszyscy uczniowie odpowiedzieli maksymalnie. Liczniki zostały wyzerowane.",
                    "OK");
            }


            _dataManager.SaveClass();
            ResetButton.IsVisible = true;
        }
        else
        {
            await DisplayAlertAsync("Błąd", "Brak dostępnych uczniów!", "OK");
        }

        DrawButton.IsEnabled = true;
    }

    private async Task AnimateWheel()
    {
        var emojis = new[] { "🎲", "🎪", "🎭", "🎨", "🎬", "🎯", "🎸", "🎺" };
        for (int i = 0; i < 30; i++)
        {
            WheelLabel.Text = emojis[i % emojis.Length];
            WheelLabel.Rotation = (i * 12) % 360;
            await Task.Delay(50);
        }
    }

    private async void OnResetClicked(object sender, EventArgs e)
    {
        ResultFrame.IsVisible = false;
        NoStudentsFrame.IsVisible = false;
        ResetButton.IsVisible = false;
        WheelLabel.Text = "🎲";
        WheelLabel.Rotation = 0;
    }

    private async void OnResetAnswersClicked(object sender, EventArgs e)
    {
        var answer = await DisplayAlertAsync("Potwierdź",
            "Wyzerować liczniki odpowiedzi wszystkich uczniów?",
            "Tak", "Anuluj");

        if (answer)
        {
            _dataManager.ResetAnswerCounts();
            NoStudentsFrame.IsVisible = false;
            await DisplayAlertAsync("Gotowe", "Liczniki zostały wyzerowane!", "OK");
        }
    }
}