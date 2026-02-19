using Kontrax.InfoCenter.Portal.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Kontrax.InfoCenter.Portal.AcstreWebReference;
using System.Data.Entity.SqlServer;
using Kontrax.InfoCenter.Portal.States;
using Kontrax.InfoCenter.Portal.Filters;
using System.IO;

namespace Kontrax.InfoCenter.Portal.Controllers
{
    public class ClerkAnswerController : BaseController
    {
        //
        // GET: /ClerkAnswer/

        public JsonResult IndexJson(int id, int page, int rows, string sidx, string sord)
        {
            int rowstart = (page * rows) - rows;
            int rowend = page * rows;

            string sortExpression = string.Empty;
            if (!String.IsNullOrEmpty(sidx))
            {
                sortExpression = sidx + " " + sord;
            }
            else
            {
                sortExpression = "ID " + sord;
            }                      

            var clerk_answers = (from i in context.CLERK_ANSWER
                                 where i.SIGNAL_ID == id
                                 orderby i.RegistrationDate descending
                                 select new ClerkAnswerModel
                                 {
                                     ID = i.ID,
                                     Annotation= i.Annotation,
                                     RegistrationDate = i.RegistrationDate,
                                     RegistrationNumber = i.RegistrationNumber,
                                     Creater = i.Organization + "-" + i.Employee,
                                     StartURL = i.StartURL,
                                     Status = i.ANSWER_STATUS.NAME,
                                     StatusChangeOn = i.StatusChangeOn,
                                     StatusChangeBy = i.StatusChangeBy,
                                     AttachedDocuments = i.CLERK_FILES.Count()
                                 }).ToList();
            
            if (!User.IsElevated() && SystemSettings.Settings.PREVIEW_ANSWERS)
            {
                var stat = context.ANSWER_STATUS.Find(AnswerStatus.Аpproved);
                clerk_answers = clerk_answers.Where(i => i.Status == stat.NAME).ToList();
            }

            return Json(clerk_answers, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult GetFiles(int id)
        {
            var rows = (from i in context.CLERK_FILES
                              where i.ANSWER_ID == id
                              select new
                              {
                                  cell = new List<string>{
                                   i.NAME,
                                   "<div data-val='" +
                                   i.ID
                                   +"' class='clerkFile' onclick='openLink(this);'>Отвори</a>"
                                  }
                              }).ToArray();

            return Json(new { rows = rows }, JsonRequestBehavior.AllowGet);
        }

        [AllowCors]
        public FileContentResult GetFile(int ID)
        {
            FileContentResult file_result = null;
            var clerkFile = context.CLERK_FILES.Find(ID);

            if (clerkFile != null)
            {
                try
                {
                    Logger.Info("Trying to get data from ACSTRE for file " + clerkFile.ID);
                    using (CallRegistrationService crs = new CallRegistrationService())
                    {
                        var file = crs.GetFile(clerkFile.CLERK_ANSWER.AnswerGUID, clerkFile.FILE_ID, true);
                        if (file != null)
                        {
                            string content_type = "application/unknown";
                            string extension = System.IO.Path.GetExtension(clerkFile.NAME);
                            switch (extension.ToLower())
                            {
                                case ".pdf": content_type = "application/pdf";
                                    break;
                                case ".doc":
                                    content_type = "application/msword";
                                    break;
                                case ".docx":
                                    content_type = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
                                    break;
                                case ".jpeg":
                                case ".jpg":
                                    content_type = "image/jpeg";
                                    break;
                                case ".png":
                                    content_type = "image/png";
                                    break;
                            }

                            file_result = File(file, content_type, clerkFile.NAME);
                        }
                    }
                }
                catch (Exception ex)
                {
                    Logger.Error("Error geting data from ACSTRE for file " + clerkFile.ID, ex);
                }
            }

            return file_result;
        }

        [HttpPost]
        public JsonResult GetPetitionFiles(int id)
        {
            var rows = (from i in context.PETITION_ANSWER_FILES
                        where i.ANSWER_ID == id
                        select new
                        {
                            cell = new List<string>{
                                   i.NAME,
                                   "<div data-val='" +
                                   SqlFunctions.StringConvert((decimal)i.ID).Trim()
                                   +"' class='clerkFile' onclick='openLink(this);'>Отвори</a>"
                                  }
                        }).ToArray();

            return Json(new { rows = rows }, JsonRequestBehavior.AllowGet);
        }

        public FileContentResult GetPetitionFile(int ID)
        {
            FileContentResult file_result = null;
            var clerkFile = context.PETITION_ANSWER_FILES.Find(ID);

            if (clerkFile != null)
            {
                try
                {
                    Logger.Info("Trying to get data from ACSTRE for petition file " + clerkFile.ID);
                    using (CallRegistrationService crs = new CallRegistrationService())
                    {
                        var file = crs.GetFile(clerkFile.PETITION_ANSWER.AnswerGUID, clerkFile.FILE_ID, true);
                        if (file != null)
                            file_result = File(file, "application/unknown", clerkFile.NAME);
                    }
                }
                catch (Exception ex)
                {
                    Logger.Error("Error geting data from ACSTRE for petition file " + clerkFile.ID, ex);
                }
            }

            return file_result;
        }

        public JsonResult IndexPetitionJson(int id, int page, int rows, string sidx, string sord)
        {
            int rowstart = (page * rows) - rows;
            int rowend = page * rows;

            string sortExpression = string.Empty;
            if (!String.IsNullOrEmpty(sidx))
            {
                sortExpression = sidx + " " + sord;
            }
            else
            {
                sortExpression = "ID " + sord;
            }

            var clerk_answers = (from i in context.PETITION_ANSWER
                                 where i.PETITION_ID == id
                                 orderby i.RegistrationDate descending
                                 select new ClerkAnswerModel
                                 {
                                     ID = i.ID,
                                     Annotation = i.Annotation,
                                     RegistrationDate = i.RegistrationDate,
                                     RegistrationNumber = i.RegistrationNumber,
                                     Creater = i.Organization + "-" + i.Employee,
                                     StartURL = i.StartURL,
                                     AttachedDocuments = i.PETITION_ANSWER_FILES.Count(),
                                     Status = i.ANSWER_STATUS.NAME
                                 }).ToList();

            if (!User.IsElevated() && SystemSettings.Settings.PREVIEW_ANSWERS)
            {
                var stat = context.ANSWER_STATUS.Find(AnswerStatus.Аpproved);
                clerk_answers = clerk_answers.Where(i => i.Status == stat.NAME).ToList();
            }

            return Json(clerk_answers, JsonRequestBehavior.AllowGet);
        }
    }

}
