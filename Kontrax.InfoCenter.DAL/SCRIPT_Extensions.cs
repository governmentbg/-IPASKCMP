using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kontrax.InfoCenter.DAL
{
    public partial class SCRIPT
    {
        public LOCALIZATION LocalizedName
        {
            get
            {
                return this.GetLocalizedValue("NAME", this.ID);
            }

        }

        public LOCALIZATION LocalizedData
        {
            get
            {
                return this.GetLocalizedValue("DATA", this.ID);
            }
        }

        public IQueryable<LOCALIZATION> GetLocalizedValues()
        {
            using (InfoCenterEntities context = new InfoCenterEntities())
            {
                return context.GetLocalizedValues(CultureInfo.CurrentCulture.LCID, "SCRIPT", null, null);
            }
        }

        public IQueryable<LOCALIZATION> GetLocalizedValues(string column)
        {
            using (InfoCenterEntities context = new InfoCenterEntities())
            {
                return context.GetLocalizedValues(CultureInfo.CurrentCulture.LCID, "SCRIPT", column, null);
            }
        }

        public LOCALIZATION GetLocalizedValue(string column, int id)
        {
            using (InfoCenterEntities context = new InfoCenterEntities())
            {
                LOCALIZATION loc = context.GetLocalizedValues(CultureInfo.CurrentCulture.LCID, "SCRIPT", column, id).FirstOrDefault();
                if (loc != null)
                {
                    return loc;
                }
                return new LOCALIZATION() { LOCALE = CultureInfo.CurrentCulture.LCID, TABLE = "SCRIPT", COLUMN = column, KEY = id, VALUE = this.NAME };
            }
        }
    }
}
