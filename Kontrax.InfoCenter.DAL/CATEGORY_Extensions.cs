using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kontrax.InfoCenter.DAL
{
    public partial class CATEGORY
    {
        public LOCALIZATION LocalizedName
        {
            get
            {
                return this.GetLocalizedValue("NAME", this.ID);
            }
            
        }

        public IQueryable<LOCALIZATION> GetLocalizedValues()
        {
            using (InfoCenterEntities context = new InfoCenterEntities())
            {
                return context.GetLocalizedValues(CultureInfo.CurrentCulture.LCID, "CATEGORY", null, null);
            }
        }

        public IQueryable<LOCALIZATION> GetLocalizedValues(string column)
        {
            using (InfoCenterEntities context = new InfoCenterEntities())
            {
                return context.GetLocalizedValues(CultureInfo.CurrentCulture.LCID, "CATEGORY", column, null);
            }
        }

        public LOCALIZATION GetLocalizedValue(string column, int id)
        {
            using (InfoCenterEntities context = new InfoCenterEntities())
            {
                LOCALIZATION loc = context.GetLocalizedValues(CultureInfo.CurrentCulture.LCID, "CATEGORY", column, id).FirstOrDefault();
                if (loc != null)
                {
                    return loc;
                }
                return new LOCALIZATION() { LOCALE = CultureInfo.CurrentCulture.LCID, TABLE = "CATEGORY", COLUMN = column, KEY = id, VALUE = this.NAME };
            }
        }
    }
}
