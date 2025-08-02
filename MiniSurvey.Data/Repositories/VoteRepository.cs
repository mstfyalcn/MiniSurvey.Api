using Dapper;
using Npgsql;
using Microsoft.Extensions.Configuration;
using MiniSurvey.Data.Interfaces;
using MiniSurvey.Data.Models.Entities;

namespace MiniSurvey.Data.Repositories
{
    public class VoteRepository : IVoteRepository
    {
        private readonly string _connectionString;
        public VoteRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("MiniSurveyDb");
        }

        public async Task<bool> HasUserVotedAsync(int userId, int surveyId)
        {
            await using var connection = new NpgsqlConnection(_connectionString);
            string sql = "SELECT COUNT(1) FROM Votes WHERE UserId = @UserId AND SurveyId = @SurveyId";
            int count = await connection.ExecuteScalarAsync<int>(sql, new { UserId = userId, SurveyId = surveyId });
            return count > 0;
        }

        public async Task AddVoteAsync(Vote vote)
        {
            await using var connection = new NpgsqlConnection(_connectionString);
            string sql = "INSERT INTO Votes (SurveyId, OptionId, UserId) VALUES (@SurveyId, @OptionId, @UserId)";
            await connection.ExecuteAsync(sql, vote);
        }

        public async Task<int> CountVotesByOptionAsync(int optionId)
        {
            await using var connection = new NpgsqlConnection(_connectionString);
            string sql = "SELECT COUNT(*) FROM Votes WHERE OptionId = @OptionId";
            int count = await connection.ExecuteScalarAsync<int>(sql, new { OptionId = optionId });
            return count;
        }

        public async Task<int> CountVotesBySurveyAsync(int surveyId)
        {
            await using var connection = new NpgsqlConnection(_connectionString);
            string sql = "SELECT COUNT(*) FROM Votes WHERE SurveyId = @SurveyId";
            int count = await connection.ExecuteScalarAsync<int>(sql, new { SurveyId = surveyId });
            return count;
        }
    }
}
