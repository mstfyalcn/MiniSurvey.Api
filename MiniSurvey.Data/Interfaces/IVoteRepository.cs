using MiniSurvey.Data.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniSurvey.Data.Interfaces
{
    public interface IVoteRepository
    {
        Task<bool> HasUserVotedAsync(int userId, int surveyId);
        Task AddVoteAsync(Vote vote);
        Task<int> CountVotesByOptionAsync(int optionId);
        Task<int> CountVotesBySurveyAsync(int surveyId);
    }
}
