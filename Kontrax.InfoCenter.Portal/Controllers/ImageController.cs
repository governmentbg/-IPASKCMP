using Kontrax.InfoCenter.DAL;
using Kontrax.InfoCenter.Portal.Utils;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Kontrax.InfoCenter.Portal.Controllers
{
    public class ImageController : BaseController
    {
        //
        // GET: /Image/

        public ActionResult Index(int id)
        {
            var image = context.IMAGEs.Find(id);
            var thumbnail = ImageUtils.ResizeImage(image.DATA, 800, 800, true, Server.MapPath("~"), image.CONTENT_TYPE);
            return new FileContentResult(thumbnail, "image/jpeg");
        }

        public FileResult Download(int id)
        {
            var image = context.IMAGEs.Find(id);
            string content_type = image.CONTENT_TYPE ?? "application/octet-stream";
            
            return File(image.DATA, content_type, image.FILENAME);
        }

        [Authorize(Roles = Utils.InfoCenterRoles.AdminRoles)]
        public ActionResult Remove(int id)
        {
            if (User.IsAdminGroup())
            {
                var image = context.IMAGEs.Find(id);
                int signal_id = image.SIGNAL_ID;

                context.IMAGEs.Remove(image);
                context.SaveChanges();

                return RedirectToAction("Details", "Signal", new { id = signal_id });
            }
            
            return RedirectToAction("NotAuthorized", "Signal");
        }

        public FileContentResult Thumbnail(int id)
        {
            var image = context.IMAGEs.Find(id);

            if (image != null && image.DATA != null)
            {
                var thumbnail = ImageUtils.ResizeImage(image.DATA, 100, 100, true, Server.MapPath("~"), image.CONTENT_TYPE);
                return File(thumbnail, "image/jpeg", image.FILENAME);
            }
            else
            {
                var thumbnail_image = System.Drawing.Image.FromFile(Server.MapPath("~/Images/contentType/noImage.png"));
                MemoryStream ms = new MemoryStream();
                thumbnail_image.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                var thumbnail = ms.ToArray();
                return File(thumbnail, "image/png", "noImage.png");
            }

        }



        public ActionResult IndexPetition(int id)
        {
            var image = context.ATTACHMENTS.Find(id);
            var thumbnail = ImageUtils.ResizeImage(image.DATA, 800, 800, true, Server.MapPath("~"), image.CONTENT_TYPE);
            return new FileContentResult(thumbnail, "image/jpeg");
        }

        public FileResult DownloadAttachment(int id)
        {
            var image = context.ATTACHMENTS.Find(id);
            string content_type = image.CONTENT_TYPE ?? "application/octet-stream";

            return File(image.DATA, content_type, image.FILENAME);
        }

        public FileContentResult ThumbnailAttachment(int id)
        {
            var image = context.ATTACHMENTS.Find(id);


            if (image != null && image.DATA != null)
            {
                var thumbnail = ImageUtils.ResizeImage(image.DATA, 100, 100, true, Server.MapPath("~"), image.CONTENT_TYPE);
                return File(thumbnail, "image/jpeg", image.FILENAME);
            }
            else
            {
                var thumbnail_image = System.Drawing.Image.FromFile(Server.MapPath("~/Images/contentType/noImage.png"));
                MemoryStream ms = new MemoryStream();
                thumbnail_image.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                var thumbnail = ms.ToArray();
                return File(thumbnail, "image/png", "noImage.png");
            }

        }

        [Authorize(Roles = Utils.InfoCenterRoles.AdminRoles)]
        public ActionResult RemoveAttachment(int id)
        {
            if (User.IsAdminGroup())
            {
                var att = context.ATTACHMENTS.Find(id);
                int petition_id = att.Petition_ID;

                context.ATTACHMENTS.Remove(att);
                context.SaveChanges();

                return RedirectToAction("Details", "Petition", new { id = petition_id });
            }

            return RedirectToAction("NotAuthorized", "Petition");
        }
    }
}
