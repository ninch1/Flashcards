using System;
using Dapper;
using Flashcards.DTOs.Flashcard;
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

    public static void FlashcardInsert(FlashcardCreateDTO newFlashcardInput)
    {
        List<Stacks> stacks = GetAllStacks();
        var stackId = stacks[newFlashcardInput.stackId - 1].Id;
        using var connection = new NpgsqlConnection(connectionString);
        string sql = @"
            INSERT INTO flashcards (question, answer, stack_id) VALUES (@question, @answer, @stackId);
        ";
        connection.Execute(sql, new
        {
            question =
                newFlashcardInput.question,
            answer = newFlashcardInput.answer,
            stackId
        });
    }

    public static List<Flashcard> GetAllFlashcards()
    {
        using var connection = new NpgsqlConnection(connectionString);
        string sql = @"
            SELECT id, question, answer, stack_id AS ""StackId"" FROM flashcards
            ORDER BY id;
        ";
        return connection.Query<Flashcard>(sql).ToList();
    }

    public static void UpdateFlashcardQuestion(int id, string question)
    {
        using var connection = new NpgsqlConnection(connectionString);
        string sql = @"
            UPDATE flashcards
            SET question = @question
            WHERE id = @id;
        ";
        connection.Execute(sql, new { question, id });
    }

    public static void UpdateFlashcardAnswer(int id, string answer)
    {
        using var connection = new NpgsqlConnection(connectionString);
        string sql = @"
            UPDATE flashcards
            SET answer = @answer
            WHERE id = @id;
        ";
        connection.Execute(sql, new { answer, id });
    }

    public static void UpdateFlashcardStack(int id, int stackId)
    {
        using var connection = new NpgsqlConnection(connectionString);
        string sql = @"
            UPDATE flashcards
            SET stack_id = @stackId
            WHERE id = @id;
        ";
        connection.Execute(sql, new { stackId, id });
    }

    public static void DeleteFlashcard(int id)
    {
        using var connection = new NpgsqlConnection(connectionString);
        string sql = @"
            DELETE FROM flashcards
            WHERE id = @id;
        ";
        connection.Execute(sql, new { id });
    }

    public static List<Flashcard> GetFlashcardsForStack(int stackId)
    {
        using var connection = new NpgsqlConnection(connectionString);
        string sql = @"
            SELECT id, question, answer, stack_id AS ""StackId""
            FROM flashcards
            WHERE stack_id = @stackId
            ORDER BY id;
        ";
        return connection.Query<Flashcard>(sql, new { stackId }).ToList();
    }

    public static void StudySessionInsert(int stackId, int score, int totalCards)
    {
        using var connection = new NpgsqlConnection(connectionString);
        string sql = @"
            INSERT INTO study_sessions (stack_id, score, total_cards)
            VALUES (@stackId, @score, @totalCards);
        ";
        connection.Execute(sql, new { stackId, score, totalCards });
    }

    public static List<StudySession> GetAllStudySessions()
    {
        using var connection = new NpgsqlConnection(connectionString);
        string sql = @"
            SELECT stacks.name AS ""StackName"", sessions.completed_at AS ""CompletedAt"",
                   sessions.score AS ""Score"", sessions.total_cards AS ""TotalCards""
            FROM study_sessions AS sessions
            JOIN stacks ON stacks.id = sessions.stack_id
            ORDER BY sessions.completed_at DESC, sessions.id DESC;
        ";
        return connection.Query<StudySession>(sql).ToList();
    }
}
