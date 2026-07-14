using Kontrax.InfoCenter.DAL;
using Kontrax.InfoCenter.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kontrax.InfoCenter.Services
{
    public class FeedbackService : BaseService
    {
        public int Add(FeedbackModel model)
        {
            var feedback = new Feedback()
            {
                Contents = model.Contents,
                CreateDate = model.CreateDate,
                Status = model.Status,
                UserId = model.UserId
            };

            context.Feedbacks.Add(feedback);
            Save();

            return feedback.Id;
        }

        public FeedbackViewModel GetById(int id)
        {
            var feedback = (from f in context.Feedbacks
                            where f.Id == id
                            select new FeedbackViewModel()
                            {
                                Id = f.Id,
                                Contents = f.Contents,
                                Status = f.Status,
                                CreateDate = f.CreateDate,
                                UserId = f.UserId,
                                User = f.UserProfile.UserName
                            }).FirstOrDefault();

            return feedback;
        }

        public IQueryable<FeedbackViewModel> List(int? userId)
        {
            var feedbacks = (
                from f in context.Feedbacks
                where (userId == null || f.UserId == userId)
                select new FeedbackViewModel()
                {
                    Id = f.Id,
                    Contents = f.Contents,
                    Status = f.Status,
                    CreateDate = f.CreateDate,
                    UserId = f.UserId,
                    User = f.UserProfile.UserName,
                });

            return feedbacks;
        }
    }
}
