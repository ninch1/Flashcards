using System;
using Dapper;
using Flashcards.DTOs.Stack;
using Flashcards.Models;
using Npgsql;

namespace Flashcards.Data;

public static class DbContext
{
    public static string connectionString = "";

    public static void StackInsert(StackCreateDTO newStackInput)
    {
        Stacks newStack = new Stacks(newStackInput.Name);
        using var connection = new NpgsqlConnection(connectionString);
        string sql = @"
            INSERT INTO stacks (name) VALUES (@name);
        ";
        connection.Execute(sql, new { name = newStack.Name });
    }
    public static Stacks? GetStack(string name)
    {
        using var connection = new NpgsqlConnection(connectionString);
        string sql = @"
            SELECT id, name FROM stacks
                WHERE name = @name;
        ";
        Stacks? stack = connection.QuerySingleOrDefault<Stacks>(sql, new { name });
        return stack;
    }
}
