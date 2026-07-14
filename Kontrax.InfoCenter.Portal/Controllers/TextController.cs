using Kontrax.InfoCenter.Portal.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Kontrax.InfoCenter.Portal.Utils;

namespace Kontrax.InfoCenter.Portal.Controllers
{
    [Authorize(Roles = "Administrator")]
    public class TextController : BaseController
    {

        public ActionResult Index()
        {
            var texts = from i in context.Texts
                        orderby i.CODE
                        select new TextViewModel()
                        {
                            Code = i.CODE,
                            ID = i.ID,
                            Locale = i.LOCALE,
                            Value =  i.VALUE,
                            Description = i.DESCRIPTION
                        };
            return View(texts);
        }

        public JsonResult IndexJson(int page, int rows, string sidx, string sord, bool _search, string filters)
        {

            int rowstart = (page * rows) - rows;
            int rowend = page * rows;

            string sortExpression = String.Empty;
            if (!String.IsNullOrEmpty(sidx))
            {
                sortExpression = sidx + " " + sord;
            }
            else
            {
                sortExpression = "Code " + sord;
            }

            var searchResult = (from i in context.Texts
                                               orderby i.CODE
                                               select new TextViewModel()
                                               {
                                                   Code = i.CODE,
                                                   ID = i.ID,
                                                   Locale = i.LOCALE,
                                                   Value = i.VALUE,
                                                   Description = i.DESCRIPTION
                                               }).ToList().
                                               OrderBy(sortExpression).Skip(rowstart).Take(rows);

            var jsonData = new
            {
                total = (searchResult.Count() > 0 ? (searchResult.Count() + rows - 1) / rows : 1),
                page = page,
                records = searchResult.Count(),
                rows = searchResult
            };
            return Json(jsonData, JsonRequestBehavior.AllowGet);
        }

        public ActionResult Create()
        {
            ViewBag.LOCALE = new SelectList(context.LOCALEs, "CODE", "NAME");
            return View();
        }

        [HttpPost]
        public ActionResult Create(TextCreateModel model)
        {
            if (ModelState.IsValid)
            {
                var text = new DAL.Text()
                {
                    CODE = model.Code,
                    LOCALE = model.Locale,
                    VALUE = model.Value,
                    DESCRIPTION = model.Description
                };
                context.Texts.Add(text);
                context.SaveChanges();
                return RedirectToAction("Index");
            }
            else
            {
                ViewBag.LOCALE = new SelectList(context.LOCALEs, "CODE", "NAME");
                return View(model);
            }
        }

        public ActionResult Edit(int id)
        {
            var dbText = context.Texts.Find(id);
            var model = new TextEditModel()
            {
                Code = dbText.CODE,
                ID = dbText.ID,
                Locale = dbText.LOCALE,
                Value = dbText.VALUE,
                Description = dbText.DESCRIPTION

            };

            ViewBag.LOCALE = new SelectList(context.LOCALEs, "CODE", "NAME", model.Locale);
            return View(model);
        }

        [HttpPost]
        public ActionResult Edit(TextEditModel model)
        {
            if (ModelState.IsValid)
            {
                var dbText = context.Texts.Find(model.ID);
                //dbText.CODE = model.Code;
                dbText.LOCALE = model.Locale;
                dbText.VALUE = model.Value;
                dbText.DESCRIPTION = model.Description;

                context.SaveChanges();
                return RedirectToAction("Details", new { id = model.ID });                
            }
            else
            {
                ViewBag.LOCALE = new SelectList(context.LOCALEs, "CODE", "NAME", model.Locale);
                return View(model);
            }
        }

        public ActionResult Details(int id)
        {
            var dbText = context.Texts.Find(id);
            var model = new TextViewModel()
            {
                Code = dbText.CODE,
                ID = dbText.ID,
                Locale = dbText.LOCALE,
                Value = dbText.VALUE,
                Description =  dbText.DESCRIPTION
            };
            return View(model);
        }

        [AllowAnonymous]
        public ActionResult Show(string id)
        {

            var text = context.Texts.Where(i => i.CODE == id && i.LOCALE == System.Threading.Thread.CurrentThread.CurrentCulture.Name.Substring(0, 2)).FirstOrDefault();
            if (text == null)
            {
                text = context.Texts.Where(i => i.CODE == id && i.LOCALE == "bg").FirstOrDefault();
            }
            if (text != null)
            {
                var model = new TextViewModel()
                {
                    Code = text.CODE,
                    ID = text.ID,
                    Locale = text.LOCALE,
                    Value = text.VALUE,
                    Description = text.DESCRIPTION
                };
                return View(model);
            }
            else
            {
                return HttpNotFound();
            }

        }

    }
}
