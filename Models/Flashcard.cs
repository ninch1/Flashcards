using System;

namespace Flashcards.Models;

public class Flashcard
{
    public long Id { get; set; }
    public string Question { get; set; } = "";
    public string Answer { get; set; } = "";
    public long StackId { get; set; }

    public Flashcard() { }

    public Flashcard(string question, string answer, long stackId)
    {
        Question = question;
        Answer = answer;
        StackId = stackId;
    }
    public Flashcard(long id, string question, string answer, long stackId)
    {
        Id = id;
        Question = question;
        Answer = answer;
        StackId = stackId;
    }
}
