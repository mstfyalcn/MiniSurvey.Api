using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniSurvey.Data.Models.Entities;
using MiniSurvey.Data.Models.Results;
using MiniSurvey.Service.Interfaces;
using System.Security.Claims;

namespace MiniSurvey.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class SurveysController : ControllerBase
    {
        private readonly ISurveyService _surveyService;
        public SurveysController(ISurveyService surveyService)
        {
            _surveyService = surveyService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateSurvey([FromBody] Survey newSurvey)
        {
            int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");
            newSurvey.CreatedBy = userId;

            SurveyResult result = await _surveyService.CreateSurveyAsync(newSurvey);

            if (result.Success)
                return Ok(new { surveyId = result.SurveyId });
            else
                return BadRequest(new { error = result.ErrorMessage });
        }

        [HttpPost("{surveyId}/vote/{optionId}")]
        public async Task<IActionResult> Vote(int surveyId, int optionId)
        {
            int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");
            VoteResult result = await _surveyService.VoteAsync(surveyId, optionId, userId);

            if (result.Success)
                return Ok(new { message = "Vote recorded." });
            else
                return BadRequest(new { error = result.ErrorMessage });
        }

        [HttpGet("{surveyId}/results")]
        public async Task<IActionResult> GetResults(int surveyId)
        {
            var results = await _surveyService.GetResultsAsync(surveyId);
            return Ok(results);
        }

        [HttpGet("my")]
        public async Task<IActionResult> GetMySurveys()
        {
            int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");
            var mySurveys = await _surveyService.GetSurveysByUserAsync(userId);
            return Ok(mySurveys);
        }
    }
}
