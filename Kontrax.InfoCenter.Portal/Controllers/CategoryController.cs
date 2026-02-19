using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Kontrax.InfoCenter.DAL;
using Kontrax.InfoCenter.Portal.Utils;
using Kontrax.InfoCenter.Portal.Models;

namespace Kontrax.InfoCenter.Portal.Controllers
{
    [Authorize(Roles = Utils.InfoCenterRoles._SuperUser)]
    public class CategoryController : BaseController
    {
        private InfoCenterEntities db = new InfoCenterEntities();

        public ActionResult Index()
        {
            return View(db.CATEGORies.ToList());
        }

        [HttpPost]
        public JsonResult IndexJson(int page, int rows, string sidx, string sord)
        {
            List<CATEGORY> searchResult = db.CATEGORies.ToList();

            int rowstart = (page * rows) - rows;
            int rowend = page * rows;

            string sortExpression = String.Empty;
            if (!String.IsNullOrEmpty(sidx))
            {
                sortExpression = sidx + " " + sord;
            }
            else
            {
                sortExpression = "POSITION " + sord;
            }

            var records = (from category in searchResult
                           select new
                           {
                               ID = category.ID,
                               POSITION = category.POSITION,
                               NAME = category.NAME,
                               CODE = category.CODE,
                               COLOR = category.COLOR,
                               LOCALIZED_NAME = category.LocalizedName,
                               EFECTIVE = category.EFECTIVE
                           }).OrderBy(sortExpression).Skip(rowstart).Take(rows);


            var jsonData = new
            {
                total = (searchResult.Count() > 0 ? (searchResult.Count() + rows - 1) / rows : 1),
                page = page,
                records = searchResult.Count(),
                rows = records
            };
            return Json(jsonData, JsonRequestBehavior.AllowGet);
        }

        //
        // GET: /Category/Details/5

        public ActionResult Details(int id = 0)
        {
            CATEGORY category = db.CATEGORies.Find(id);
            if (category == null)
            {
                return HttpNotFound();
            }
            return View(category);
        }

        //
        // GET: /Category/Create

        public ActionResult Create()
        {
            return View();
        }

        //
        // POST: /Category/Create

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(CATEGORY category)
        {
            if (ModelState.IsValid)
            {
                category.EFECTIVE = true;
                db.CATEGORies.Add(category);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(category);
        }

        //
        // GET: /Category/Edit/5

        public ActionResult Edit(int id = 0)
        {
            CATEGORY category = db.CATEGORies.Find(id);
            ViewBag.Code = new SelectList(Constants.FontAwesomeProClasses.Select(i => new { ID = i, Value = i }).ToList(), "ID", "Value", category.CODE);
            if (category == null)
            {
                return HttpNotFound();
            }
            return View(new Category() { ID = category.ID, 
                                            Name = category.NAME, 
                                            LocalizedName = category.LocalizedName.VALUE,
                                            Position = category.POSITION, 
                                            Code = category.CODE,
                                            Color = category.COLOR,
                                            Effective = category.EFECTIVE 
                                        });
        }

        //
        // POST: /Category/Edit/5

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Category model)
        {
            if (ModelState.IsValid)
            {
                CATEGORY category = db.CATEGORies.Find(model.ID);
                category.NAME = model.Name;
                category.POSITION = model.Position;
                category.EFECTIVE = model.Effective;
                category.CODE = model.Code;
                category.COLOR = model.Color;
                db.Entry(category).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.Code = new SelectList(Constants.FontAwesomeProClasses, model.Code);
            return View(model);
        }


        public ActionResult Delete(int id = 0)
        {
            CATEGORY category = db.CATEGORies.Find(id);
            if (category == null)
            {
                return HttpNotFound();
            }
            return View(category);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {

            CATEGORY category = db.CATEGORies.Find(id);
            category.EFECTIVE = false;
            //db.CATEGORies.Remove(category);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}