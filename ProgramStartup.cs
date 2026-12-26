using System;
using Dapper;
using Flashcards.Data;
using Npgsql;

namespace Flashcards;

static public class ProgramStartup
{
    static public void Startup()
    {
        var config = new ConfigurationBuilder()
            .AddJsonFile("appsettings.json")
            .AddUserSecrets<Program>()
            .Build();

        var connectionString =
            config.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException(
                "Connection string is not set.");

        try
        {
            using var connection = new NpgsqlConnection(connectionString);

            string sql = @"
                CREATE TABLE IF NOT EXISTS stacks (
                    id INT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
                    name VARCHAR(100) NOT NULL,
                    
                    CONSTRAINT unique_stack_name UNIQUE (name)
                );

                CREATE TABLE IF NOT EXISTS flashcards (
                    id INT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
                    question VARCHAR(100) NOT NULL,
                    answer VARCHAR(100) NOT NULL,
                    stack_id INT NOT NULL,

                    CONSTRAINT fk_flashcards_stacks
                        FOREIGN KEY (stack_id)
                        REFERENCES stacks(id)
                        ON DELETE CASCADE
                );

                CREATE TABLE IF NOT EXISTS study_sessions (
                    id INT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
                    stack_id INT NOT NULL REFERENCES stacks(id) ON DELETE CASCADE,
                    completed_at TIMESTAMPTZ NOT NULL DEFAULT CURRENT_TIMESTAMP,
                    score INT NOT NULL,
                    total_cards INT NOT NULL,

                    CONSTRAINT valid_study_session_score
                        CHECK (total_cards > 0 AND score BETWEEN 0 AND total_cards)
                );
            ";
            connection.Execute(sql);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Database setup failed: {ex.Message}");
            throw;
        }

        DbContext.connectionString = connectionString;
    }
}
