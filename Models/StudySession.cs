namespace Flashcards.Models;

public class StudySession
{
    public string StackName { get; set; } = "";
    public DateTime CompletedAt { get; set; }
    public int Score { get; set; }
    public int TotalCards { get; set; }
}
