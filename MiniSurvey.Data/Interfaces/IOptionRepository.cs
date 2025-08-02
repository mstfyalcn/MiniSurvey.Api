using MiniSurvey.Data.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniSurvey.Data.Interfaces
{
    public interface IOptionRepository
    {
        Task CreateOptionAsync(Option option);
        Task<List<Option>> GetOptionsBySurveyAsync(int surveyId);
        Task<Option?> GetOptionByIdAsync(int optionId);
    }
}
