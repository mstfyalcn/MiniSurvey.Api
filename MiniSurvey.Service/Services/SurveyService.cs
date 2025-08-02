using System;
using System.Collections.Generic;
using MiniSurvey.Data.Interfaces;
using MiniSurvey.Data.Models.Entities;
using MiniSurvey.Data.Models.Results;
using MiniSurvey.Service.Interfaces;

namespace MiniSurvey.Service.Services
{
    public class SurveyService : ISurveyService
    {
        private readonly ISurveyRepository _surveyRepo;
        private readonly IOptionRepository _optionRepo;
        private readonly IVoteRepository _voteRepo;

        public SurveyService(ISurveyRepository surveyRepo, IOptionRepository optionRepo, IVoteRepository voteRepo)
        {
            _surveyRepo = surveyRepo;
            _optionRepo = optionRepo;
            _voteRepo = voteRepo;
        }

        public async Task<SurveyResult> CreateSurveyAsync(Survey survey)
        {
            if (survey.Options == null || survey.Options.Count < 2 || survey.Options.Count > 5)
            {
                return new SurveyResult
                {
                    Success = false,
                    ErrorMessage = "Survey must have between 2 and 5 options."
                };
            }

            survey.CreatedAt = DateTime.UtcNow;
            int newId = await _surveyRepo.CreateSurveyAsync(survey);
            return new SurveyResult
            {
                Success = true,
                SurveyId = newId
            };
        }

        public async Task<VoteResult> VoteAsync(int surveyId, int optionId, int userId)
        {
            if (await _voteRepo.HasUserVotedAsync(userId, surveyId))
            {
                return new VoteResult
                {
                    Success = false,
                    ErrorMessage = "You have already voted for this survey."
                };
            }

            var option = await _optionRepo.GetOptionByIdAsync(optionId);
            if (option == null || option.SurveyId != surveyId)
            {
                return new VoteResult
                {
                    Success = false,
                    ErrorMessage = "Invalid option for this survey."
                };
            }

            var vote = new Vote { SurveyId = surveyId, OptionId = optionId, UserId = userId };
            await _voteRepo.AddVoteAsync(vote);
            return new VoteResult { Success = true };
        }


        public async Task<List<Option>> GetResultsAsync(int surveyId)
        {
            var options = await _optionRepo.GetOptionsBySurveyAsync(surveyId);
            var resultList = new List<Option>();
            foreach (var opt in options)
            {
                int count = await _voteRepo.CountVotesByOptionAsync(opt.Id);
                opt.Text = $"{opt.Text} - Votes: {count}";
                resultList.Add(opt);
            }
            return resultList;
        }

        public async Task<List<Survey>> GetSurveysByUserAsync(int userId)
        {
            return await _surveyRepo.GetSurveysByUserAsync(userId);
        }
    }
}
