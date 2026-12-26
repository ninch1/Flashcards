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

    public static List<Stacks> GetAllStacks()
    {
        using var connection = new NpgsqlConnection(connectionString);
        string sql = @"
            SELECT id, name FROM stacks
            ORDER BY id;
        ";
        return connection.Query<Stacks>(sql).ToList();
    }

    public static void UpdateStack(int id, string newName)
    {
        using var connection = new NpgsqlConnection(connectionString);
        string sql = @"
            UPDATE stacks
            SET name = @newName
            WHERE id = @id;
        ";
        connection.Execute(sql, new { newName, id });
    }

    public static void DeleteStack(int id)
    {
        using var connection = new NpgsqlConnection(connectionString);
        string sql = @"
            DELETE FROM stacks
            WHERE id = @id;
        ";
        connection.Execute(sql, new { id });
    }
}
