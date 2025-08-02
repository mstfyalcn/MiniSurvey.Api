using System;
using System.Linq;
using Dapper;
using Npgsql;
using Microsoft.Extensions.Configuration;
using MiniSurvey.Data.Interfaces;
using MiniSurvey.Data.Models.Entities;

namespace MiniSurvey.Data.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly string _connectionString;
        public UserRepository(IConfiguration configuration)
        {
            
            _connectionString = configuration.GetConnectionString("MiniSurveyDb");
        }

        public async Task<User?> GetByUsernameAsync(string username)
        {
            await using var connection = new NpgsqlConnection(_connectionString);
            string sql = "SELECT * FROM Users WHERE Username = @Username";
             
            var user = connection.QueryFirstOrDefault<User>(sql, new { Username = username });
            return user;
        }

        public async Task<User?> GetByIdAsync(int id)
        {
            await using var connection = new NpgsqlConnection(_connectionString);
            string sql = "SELECT * FROM Users WHERE Id = @Id";
            var user = connection.QueryFirstOrDefault<User>(sql, new { Id = id });
            return user;
        }

        public async Task CreateAsync(User user)
        {
            await using var connection = new NpgsqlConnection(_connectionString);
            string sql = "INSERT INTO Users (Username, Password) VALUES (@Username, @Password)";
             
            await connection.ExecuteAsync(sql, user);
        }
    }
}
