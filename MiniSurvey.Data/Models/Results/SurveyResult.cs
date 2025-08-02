using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniSurvey.Data.Models.Results
{
    public class SurveyResult
    {
        public bool Success { get; set; }
        public int? SurveyId { get; set; }
        public string? ErrorMessage { get; set; }
    }
}
