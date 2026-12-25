using System;
using Flashcards.Data;
using Flashcards.DTOs.Stack;
using Flashcards.Models;
using Flashcards.UI;

namespace Flashcards.Services;

public static class StacksServices
{
    public static void CreateNew(StackCreateDTO newStack)
    {
        try
        {
            DbContext.StackInsert(newStack);
        }
        catch (Exception ex)
        {
            throw new Exception($"There was problem when inserting a new Stack to database! Exception message: {ex.Message}");
        }
    }

    public static bool Contains(string name)
    {
        try
        {
            Stacks? stack = DbContext.GetStack(name);
            return stack != null;
        }
        catch (Exception ex)
        {
            throw new Exception($"There was problem when selecting a Stack from  database! Exception message: {ex.Message}");
        }
    }
    public static bool ContainsRow(int rowId)
    {
        try
        {
            StackUserDTO? stack = DbContext.GetStackRow(rowId);
            return stack != null;
        }
        catch (Exception ex)
        {
            throw new Exception($"There was problem when selecting a Stack from  database! Exception message: {ex.Message}");
        }
    }

    public static List<StackUserDTO> ViewAllStacks()
    {
        try
        {
            return DbContext.GetAllStacks();
        }
        catch (Exception ex)
        {
            throw new Exception($"There was problem when selecting Stacks from  database! Exception message: {ex.Message}");
        }
    }

    public static void UpdateStack(int rowId, string newName)
    {
        try
        {
            DbContext.UpdateStack(rowId, newName);
        }
        catch (Exception ex)
        {
            throw new Exception($"There was problem when updating a Stack in the database! Exception message: {ex.Message}");
        }
    }
}
