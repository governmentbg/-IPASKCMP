using Kontrax.InfoCenter.DAL;
using Kontrax.InfoCenter.Models;
using Kontrax.InfoCenter.Portal.Filters;
using Kontrax.InfoCenter.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;
using System.Web.Http.Cors;
using WebMatrix.WebData;

namespace Kontrax.InfoCenter.Portal.Controllers.api
{
    [Authorize]
    [JwtAuthentication]
    [EnableCors(origins: "*", headers: "*", methods: "*")]
    public class MessageController: BaseApiController
    {
        private readonly InfoCenterEntities db;
        private readonly MessageService _messageService;

        public MessageController()
        {
            db = new InfoCenterEntities();
            _messageService = new MessageService();
        }

        [HttpGet]
        public IEnumerable<MessageViewModel> GetMessages(int takeCount = 10, int skipCount = 0)
        {
            var userId = WebSecurity.GetUserId(User.Identity.Name);
            var messages = _messageService.List()
                .Where(i => i.IsValid && i.ValidFrom <= DateTime.Now && (!i.ValidTo.HasValue || i.ValidTo.Value >= DateTime.Now))
                .OrderByDescending( i=> i.ValidFrom)
                .Skip(skipCount)
                .Take(takeCount);

            return messages;
        }

        [HttpGet]
        public MessageViewModel GetMessage(int id)
        {
            var userId = WebSecurity.GetUserId(User.Identity.Name);
            var message = _messageService.Get(id);

            return message;
        }
    }
}