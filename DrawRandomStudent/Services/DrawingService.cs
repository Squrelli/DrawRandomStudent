namespace DrawRandomStudent.Services;

using DrawRandomStudent.Models;

public class DrawingService
{
    private readonly Random _random = new();
    public bool WasAnswerCountReset { get; set; }

    public Student DrawStudent(ClassGroup classGroup)
    {
        WasAnswerCountReset = false;

        classGroup.DecrementDrawCounters();

        var eligible = classGroup.GetEligibleStudents();

        if (eligible.Count == 0)
        {
            classGroup.ResetAnswerCounts();
            eligible = classGroup.GetEligibleStudents();
            WasAnswerCountReset = true;
        }

        if (eligible.Count == 0)
            return null;

        var drawn = eligible[_random.Next(eligible.Count)];
        drawn.DrawsUntilEligible = 4;

        return drawn;
    }

    public async Task<Student> AnimateDrawing(ClassGroup classGroup, int animationDurationMs = 2000)
    {
        classGroup.DecrementDrawCounters();

        var eligible = classGroup.GetEligibleStudents();

        if (eligible.Count == 0)
        {
            classGroup.ResetAnswerCounts();
            eligible = classGroup.GetEligibleStudents();
        }

        if (eligible.Count == 0)
            return null;

        int frames = 20;
        int frameDelay = animationDurationMs / frames;

        for (int i = 0; i < frames; i++)
        {
            await Task.Delay(frameDelay);
        }

        var drawn = eligible[_random.Next(eligible.Count)];
        drawn.DrawsUntilEligible = 4;

        return drawn;
    }
}