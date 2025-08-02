using System;
using System.Collections.Generic;
using Dapper;
using Npgsql;
using Microsoft.Extensions.Configuration;
using MiniSurvey.Data.Interfaces;
using MiniSurvey.Data.Models.Entities;

namespace MiniSurvey.Data.Repositories
{
    public class SurveyRepository : ISurveyRepository
    {
        private readonly string _connectionString;
        private readonly IOptionRepository _optionRepo;
        public SurveyRepository(IConfiguration configuration, IOptionRepository optionRepo)
        {
            _connectionString = configuration.GetConnectionString("MiniSurveyDb");
            _optionRepo = optionRepo;
        }

        public async Task<int> CreateSurveyAsync(Survey survey)
        {
            await using var connection = new NpgsqlConnection(_connectionString);
            await connection.OpenAsync();
            await using var transaction = await connection.BeginTransactionAsync();
            try
            { 
                string sqlSurvey = "INSERT INTO Surveys (Title, CreatedBy, CreatedAt) " +
                                   "VALUES (@Title, @CreatedBy, @CreatedAt) RETURNING Id;";
                int newSurveyId = await connection.ExecuteScalarAsync<int>(sqlSurvey, survey, transaction: transaction);

                 
                if (survey.Options != null)
                {
                    string sqlOption = "INSERT INTO Options (SurveyId, Text) VALUES (@SurveyId, @Text);";
                    foreach (var opt in survey.Options)
                    {
                        opt.SurveyId = newSurveyId;
                        await connection.ExecuteAsync(sqlOption, opt, transaction: transaction);
                    }
                }

                await transaction.CommitAsync();
                return newSurveyId;
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<Survey?> GetSurveyByIdAsync(int surveyId)
        {
            await using var connection = new NpgsqlConnection(_connectionString);
            string sql = "SELECT * FROM Surveys WHERE Id = @Id";
            var survey = await connection.QueryFirstOrDefaultAsync<Survey>(sql, new { Id = surveyId });
            if (survey != null)
            {
                survey.Options = await _optionRepo.GetOptionsBySurveyAsync(surveyId);
            }
            return survey;
        }

        public async Task<List<Survey>> GetSurveysByUserAsync(int userId)
        {
            await using var connection = new NpgsqlConnection(_connectionString);
            string sql = "SELECT * FROM Surveys WHERE CreatedBy = @UserId";
            var surveys = await connection.QueryAsync<Survey>(sql, new { UserId = userId });
            return surveys.AsList();
        }
    }
}
