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

    public static bool ContainsRow(int rowId)
    {
        try
        {
            List<Flashcard> flashcards = DbContext.GetAllFlashcards();
            int index = rowId - 1;
            return index >= 0 && index < flashcards.Count;
        }
        catch (Exception ex)
        {
            throw new Exception($"There was problem when selecting a Flashcard from  database! Exception message: {ex.Message}");
        }
    }

    public static void UpdateQuestion(int rowId, string question)
    {
        try
        {
            List<Flashcard> flashcards = DbContext.GetAllFlashcards();
            int index = rowId - 1;
            int id = (int)flashcards[index].Id;
            DbContext.UpdateFlashcardQuestion(id, question);
        }
        catch (Exception ex)
        {
            throw new Exception($"There was problem when updating a Flashcard in the database! Exception message: {ex.Message}");
        }
    }

    public static void UpdateAnswer(int rowId, string answer)
    {
        try
        {
            List<Flashcard> flashcards = DbContext.GetAllFlashcards();
            int index = rowId - 1;
            int id = (int)flashcards[index].Id;
            DbContext.UpdateFlashcardAnswer(id, answer);
        }
        catch (Exception ex)
        {
            throw new Exception($"There was problem when updating a Flashcard in the database! Exception message: {ex.Message}");
        }
    }

    public static void UpdateStack(int rowId, int stackRowId)
    {
        try
        {
            List<Flashcard> flashcards = DbContext.GetAllFlashcards();
            List<Stacks> stacks = DbContext.GetAllStacks();
            int index = rowId - 1;
            int id = (int)flashcards[index].Id;
            int stackId = stacks[stackRowId - 1].Id;
            DbContext.UpdateFlashcardStack(id, stackId);
        }
        catch (Exception ex)
        {
            throw new Exception($"There was problem when updating a Flashcard in the database! Exception message: {ex.Message}");
        }
    }

    public static void RemoveFlashcard(int rowId)
    {
        try
        {
            List<Flashcard> flashcards = DbContext.GetAllFlashcards();
            int index = rowId - 1;
            int id = (int)flashcards[index].Id;
            DbContext.DeleteFlashcard(id);
        }
        catch (Exception ex)
        {
            throw new Exception($"There was problem when removing a Flashcard from the database! Exception message: {ex.Message}");
        }
    }
}
