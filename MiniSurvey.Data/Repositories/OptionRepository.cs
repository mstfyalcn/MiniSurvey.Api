using System.Collections.Generic;
using Dapper;
using Npgsql;
using Microsoft.Extensions.Configuration;
using MiniSurvey.Data.Interfaces;
using MiniSurvey.Data.Models.Entities;

namespace MiniSurvey.Data.Repositories
{
    public class OptionRepository : IOptionRepository
    {
        private readonly string _connectionString;
        public OptionRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("MiniSurveyDb");
        }

        public async Task CreateOptionAsync(Option option)
        {
            await using var connection = new NpgsqlConnection(_connectionString);
            string sql = "INSERT INTO Options (SurveyId, Text) VALUES (@SurveyId, @Text)";
            await connection.ExecuteAsync(sql, option);
        }

        public async Task<List<Option>> GetOptionsBySurveyAsync(int surveyId)
        {
            await using var connection = new NpgsqlConnection(_connectionString);
            string sql = "SELECT * FROM Options WHERE SurveyId = @SurveyId";
            var options = await connection.QueryAsync<Option>(sql, new { SurveyId = surveyId });
            return options.AsList();
        }

        public async Task<Option?> GetOptionByIdAsync(int optionId)
        {
            await using var connection = new NpgsqlConnection(_connectionString);
            string sql = "SELECT * FROM Options WHERE Id = @Id";
            return await connection.QueryFirstOrDefaultAsync<Option>(sql, new { Id = optionId });
        }
    }
}
