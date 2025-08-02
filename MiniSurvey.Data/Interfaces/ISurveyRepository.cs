using MiniSurvey.Data.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniSurvey.Data.Interfaces
{
    public interface ISurveyRepository
    {
        Task<int> CreateSurveyAsync(Survey survey);
        Task<Survey?> GetSurveyByIdAsync(int surveyId);
        Task<List<Survey>> GetSurveysByUserAsync(int userId);
    }
}
