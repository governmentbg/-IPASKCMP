using Kontrax.InfoCenter.DAL;
using Kontrax.InfoCenter.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kontrax.InfoCenter.Services
{
    public class MessageService : BaseService
    {
        public int Add(MessageModel model)
        {
            var message = new MESSAGE()
            {
                CONTENTS = model.Contents,
                DISTRICT_ID = model.DistrictId,
                IS_VALID = model.IsValid,
                SEVERITY = model.Severity,
                TITLE = model.Title,
                SUBTITLE = model.Subtitle,
                UserID = model.UserId,
                VALID_FROM = model.ValidFrom,
                VALID_TO = model.ValidTo,
                IsOutlineHidden = model.IsOutlineHidden
            };

            context.MESSAGEs.Add(message);

            Save();
            return message.ID;
        }

        public MessageViewModel Get(int id)
        {
            return List().Where(i => i.Id == id).FirstOrDefault();
        }

        public void Delete(int id)
        {
            var message = context.MESSAGEs.FirstOrDefault(i => i.ID == id);
            if (message != null)
            {
                context.MESSAGEs.Remove(message);
                Save();
            }
        }

        public IQueryable<MessageViewModel> List()
        {
            var messages =
                from m in context.MESSAGEs
                select new MessageViewModel()
                {
                    Id = m.ID,
                    Title = m.TITLE,
                    Subtitle = m.SUBTITLE,
                    Contents = m.CONTENTS,
                    DistrictId = m.DISTRICT_ID,
                    District = m.DISTRICT.NAME,
                    ValidFrom = m.VALID_FROM,
                    ValidTo = m.VALID_TO,
                    IsValid = m.IS_VALID,
                    Severity = m.SEVERITY,
                    UserId = m.UserID,
                    IsOutlineHidden = m.IsOutlineHidden
                };
            return messages;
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
