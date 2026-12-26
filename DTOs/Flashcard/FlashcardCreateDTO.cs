namespace Flashcards.DTOs.Flashcard;

public record FlashcardCreateDTO(string question, string answer, int stackId);