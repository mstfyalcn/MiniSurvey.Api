using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniSurvey.Data.Models.DTOs
{
    public class OptionResultDto
    {
        public int OptionId { get; set; }
        public string Text { get; set; }
        public int VoteCount { get; set; }
    }
}
