using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kontrax.InfoCenter.Models
{
    public class StatsViewModel
    {
        public int Days { get; set; }
        public int AllSignals { get; set; }
        public int ResolvedSignals { get; set; }
        public int ClosedSignals { get; set; }
    }
}
