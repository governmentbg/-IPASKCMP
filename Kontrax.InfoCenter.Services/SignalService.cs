using Kontrax.InfoCenter.DAL;
using Kontrax.InfoCenter.Models;
using Kontrax.InfoCenter.Models.Signal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kontrax.InfoCenter.Services
{
    public class SignalService : BaseService
    {

        public SignalViewModel Get(int id)
        {
            return List().Where(i => i.ID == id).FirstOrDefault();
        }

        public void Delete(int id)
        {
            try
            {
                var signal = context.SIGNALs.FirstOrDefault(i => i.ID == id);
                if (signal != null)
                {
                    context.SIGNALs.Remove(signal);
                    Save();
                }
            }
            catch (Exception ex)
            {

            }
        }

        public IQueryable<SignalViewModel> List()
        {
            var signals =
                from m in context.SIGNALs
                select new SignalViewModel()
                {
                    ID = m.ID,
                    NAME = m.NAME,
                    TIMESTAMP = m.TIMESTAMP
                };
            return signals;
        }

        public SignalDeleteModel GetDeleteModel(int id)
        {
            var signal = (
                from i in context.SIGNALs
                where i.ID == id
                select new SignalDeleteModel()
                {
                    Id = i.ID,
                    Name = i.NAME,
                    Timestamp = i.TIMESTAMP
                }
            )
            .FirstOrDefault();

            return signal;
        }

        public void Update(MessageModel model)
        {
            var message =
                (from m in context.MESSAGEs
                 where m.ID == model.Id
                 select m).FirstOrDefault();

            message.CONTENTS = model.Contents;
            message.DISTRICT_ID = model.DistrictId;
            message.IS_VALID = model.IsValid;
            message.SEVERITY = model.Severity;
            message.TITLE = model.Title;
            message.SUBTITLE = model.Subtitle;
            message.VALID_FROM = model.ValidFrom;
            message.VALID_TO = model.ValidTo;
            message.IsOutlineHidden = model.IsOutlineHidden;

            Save();
        }
    }
}
