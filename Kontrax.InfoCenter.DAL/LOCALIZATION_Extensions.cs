using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kontrax.InfoCenter.DAL
{
    public partial class LOCALIZATION
    {
        public string OriginalValue
        {
             get {
                var query = String.Format("SELECT {0} from {1} where ID={2}", this.COLUMN, this.TABLE, this.KEY);
                using (var context = new InfoCenterEntities())
                {
                    return context.Database.SqlQuery<string>(query).FirstOrDefault();
                }
            }
        }
    }
}
