using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kontrax.InfoCenter.DAL
{
    public partial class Survey
    {
        public List<string> Modifiers
        {
            get
            {
                return this.Survey_Answer.Where(i => i != null).Select(i => i.modifier).Distinct().ToList();
            }
        }
    }
}
