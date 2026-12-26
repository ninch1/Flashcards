using Flashcards.Data;
using Flashcards.Models;

namespace Flashcards.Services;

public static class StudySessionServices
{
    public static List<Stacks> ViewStacks()
    {
        return DbContext.GetAllStacks();
    }

    public static List<Flashcard> ViewFlashcards(int stackId)
    {
        return DbContext.GetFlashcardsForStack(stackId);
    }

    public static void SaveSession(int stackId, int score, int totalCards)
    {
        DbContext.StudySessionInsert(stackId, score, totalCards);
    }

    public static List<StudySession> ViewHistory()
    {
        return DbContext.GetAllStudySessions();
    }
}
