using Dapper;
using Microsoft.Data.SqlClient;

namespace TaskAPI.Data;

public static class DbInitializer
{
    public static void Initialize(string connectionString)
    {
        using var connection = new SqlConnection(connectionString);
        connection.Open();
        connection.Execute("""
            IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Task' AND xtype='U')
            CREATE TABLE Task (
                Id INT PRIMARY KEY IDENTITY(1,1),
                Title NVARCHAR(200) NOT NULL,
                Description NVARCHAR(500),
                UserId INT,
                CategoryId INT,
                CreatedDate DATETIME DEFAULT GETDATE(),
                FOREIGN KEY (UserId) REFERENCES [User](Id),
                FOREIGN KEY (CategoryId) REFERENCES TaskCategory(Id)
            )
        """);
    }
}
