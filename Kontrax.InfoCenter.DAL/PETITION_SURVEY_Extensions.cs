using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kontrax.InfoCenter.DAL
{
    public partial class PETITION_SURVEY
    {
        public List<string> Modifiers
        {
            get
            {
                return this.PETITION_SURVEY_ANSWER.Where(i => i != null).Select(i => i.modifier).Distinct().ToList();
            }
        }
    }
}
