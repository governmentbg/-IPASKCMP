using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kontrax.InfoCenter.Models
{
    public class SurveyViewModel
    {
        public DateTime StartDateTime { get; set; }
        public List<SurveyAnswerViewModel> Survey_Answer { get; set; }

    }
}
