using Microsoft.Data.SqlClient;

namespace cSharp__Flashcards;

public class Database
{
    public static void Initialize(string connectionString)
    {
        CreateDatabaseIfNotExist(connectionString);
        CreateTablesIfNotExist(connectionString); 

    }

    // Creating Database Stacks off Flashcard
    private static void CreateDatabaseIfNotExist(string connectionString)
    {
        var masterConnectionString = new SqlConnectionStringBuilder(connectionString)
        {
            InitialCatalog = "master"
        }.ConnectionString;

        using (var connection = new SqlConnection(masterConnectionString))
        {
            connection.Open();
            string sql = "IF NOT EXISTS(SELECT * FROM sys.databases WHERE name = 'StacksofFlashcards') CREATE DATABASE StacksofFlashcards;";
            using (var command = new SqlCommand(sql, connection))
            {
                command.ExecuteNonQuery(); 
            }
        }
    }

    private static void CreateTablesIfNotExist(string connectionString)
    {
        using (var connection = new SqlConnection(connectionString))
        {
            connection.Open();

            // Controle en aanmaken table 'Stacks', 'Flashcards' en 'studysession'
            string sql = @"
            IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Stacks')
            BEGIN
                CREATE TABLE Stacks (
                    Id INT IDENTITY(1,1) PRIMARY KEY,
                    Name NVARCHAR(100) NOT NULL UNIQUE
                    );
                END

            IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Flashcards')
            BEGIN
                CREATE TABLE Flashcards (
                    Id INT IDENTITY(1,1) PRIMARY KEY,
                    Front NVARCHAR(255) NOT NULL,
                    Back NVARCHAR(255) NOT NULL, 
                    StackId INT NOT NULL,
                    FOREIGN KEY (StackId) REFERENCES Stacks(Id) ON DELETE CASCADE
                    ); 
                END

            IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'StudySessions')
            BEGIN 
                CREATE TABLE StudySessions (
                Id INT IDENTITY(1,1) PRIMARY KEY, 
                Datesession DATETIME NOT NULL, 
                Score DECIMAL(5,2) NOT NULL, 
                StackId INT NOT NULL, 
                FOREIGN KEY (StackId) REFERENCES Stacks(Id) ON DELETE CASCADE     
                );
                END";
            
            using (var command = new SqlCommand(sql, connection))
            {
                command.ExecuteNonQuery();
            }
        }
    }
}