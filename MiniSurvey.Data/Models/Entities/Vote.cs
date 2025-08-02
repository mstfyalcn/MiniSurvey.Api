using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniSurvey.Data.Models.Entities
{
    public class Vote
    {
        public int Id { get; set; }
        public int SurveyId { get; set; }
        public int OptionId { get; set; }
        public int UserId { get; set; }
    }
}
