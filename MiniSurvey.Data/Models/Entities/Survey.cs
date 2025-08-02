using Microsoft.VisualBasic.FileIO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniSurvey.Data.Models.Entities
{
    public class Survey
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public int CreatedBy { get; set; }    
        public DateTime CreatedAt { get; set; }
        public List<Option>? Options { get; set; }  
    }
}
