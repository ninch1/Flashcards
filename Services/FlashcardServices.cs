using System;
using Flashcards.Data;
using Flashcards.DTOs.Flashcard;
using Flashcards.DTOs.Stack;
using Flashcards.Models;
using Flashcards.UI;

namespace Flashcards.Services;

public static class FlashcardServices
{
    public static void CreateNew(FlashcardCreateDTO newFlashcard)
    {
        try
        {
            DbContext.FlashcardInsert(newFlashcard);
        }
        catch (Exception ex)
        {
            throw new Exception($"There was problem when inserting a new Flashcard to database! Exception message: {ex.Message}");
        }
    }

    public static List<FlashcardUserDTO> ViewAllFlashcards()
    {
        List<Flashcard> flashcards = DbContext.GetAllFlashcards();
        List<Stacks> stacks = DbContext.GetAllStacks();
        List<FlashcardUserDTO> flashcardsResponse = new List<FlashcardUserDTO>();
        for (int i = 0; i < flashcards.Count; i++)
        {
            Flashcard card = flashcards[i];
            string stackName = stacks.Find(stack => stack.Id == card.StackId)!.Name;
            FlashcardUserDTO flashcard = new FlashcardUserDTO(i + 1, card.Question, card.Answer, stackName);
            flashcardsResponse.Add(flashcard);
        }
        return flashcardsResponse;
    }
}
