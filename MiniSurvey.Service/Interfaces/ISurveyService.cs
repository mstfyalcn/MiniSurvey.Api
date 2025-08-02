using System.Collections.Generic;
using MiniSurvey.Data.Models.Entities;
using MiniSurvey.Data.Models.Results;
namespace MiniSurvey.Service.Interfaces
{
    public interface ISurveyService
    {
        Task<SurveyResult> CreateSurveyAsync(Survey survey);
        Task<VoteResult> VoteAsync(int surveyId, int optionId, int userId);
        Task<List<Option>> GetResultsAsync(int surveyId);
        Task<List<Survey>> GetSurveysByUserAsync(int userId);
    }
}
