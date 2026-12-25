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

    public static StackUserDTO? GetStackRow(int rowId)
    {
        using var connection = new NpgsqlConnection(connectionString);
        string sql = """
            SELECT
                "RowNumber",
                name AS "Name"
            FROM (
                SELECT
                    ROW_NUMBER() OVER (ORDER BY id) AS "RowNumber",
                    name
                FROM stacks
            ) AS numbered_stacks
            WHERE "RowNumber" = @rowId;
            """;
        StackUserDTO? stack = connection.QueryFirstOrDefault<StackUserDTO>(sql, new { rowId });
        return stack;
    }

    public static List<StackUserDTO> GetAllStacks()
    {
        using var connection = new NpgsqlConnection(connectionString);
        string sql = """
            SELECT
                ROW_NUMBER() OVER (ORDER BY id) AS "RowNumber",
                name AS "Name"
            FROM stacks
            ORDER BY id;
            """;
        return connection.Query<StackUserDTO>(sql).ToList();
    }

    public static void UpdateStack(int rowId, string newName)
    {
        using var connection = new NpgsqlConnection(connectionString);
        string sql = @"
            UPDATE stacks
            SET name = @newName
            WHERE id = (
                SELECT id FROM (
                    SELECT id, ROW_NUMBER() OVER (ORDER BY id) AS RowNum
                    FROM stacks
                ) AS subquery
                WHERE RowNum = @rowId
            );
        ";
        connection.Execute(sql, new { newName, rowId });
    }
}
