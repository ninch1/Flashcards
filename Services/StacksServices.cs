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
            List<Stacks> stacks = DbContext.GetAllStacks();
            int index = rowId - 1;
            return index >= 0 && index < stacks.Count;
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
            List<Stacks> stacks = DbContext.GetAllStacks();
            List<StackUserDTO> userStacks = new();
            for (int i = 0; i < stacks.Count; i++)
            {
                userStacks.Add(new StackUserDTO(i + 1, stacks[i].Name));
            }
            return userStacks;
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
            List<Stacks> stacks = DbContext.GetAllStacks();
            int index = rowId - 1;
            int id = stacks[index].Id;
            DbContext.UpdateStack(id, newName);
        }
        catch (Exception ex)
        {
            throw new Exception($"There was problem when updating a Stack in the database! Exception message: {ex.Message}");
        }
    }

    public static void RemoveStack(int rowId)
    {
        try
        {
            List<Stacks> stacks = DbContext.GetAllStacks();
            int index = rowId - 1;
            int id = stacks[index].Id;
            DbContext.DeleteStack(id);
        }
        catch (Exception ex)
        {
            throw new Exception($"There was problem when updating a Stack in the database! Exception message: {ex.Message}");
        }
    }
}
