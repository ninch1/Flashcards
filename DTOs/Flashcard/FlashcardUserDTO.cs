namespace Flashcards.DTOs.Flashcard;

public record FlashcardUserDTO(long RowNumber, string Question, string Answer, string Stack);