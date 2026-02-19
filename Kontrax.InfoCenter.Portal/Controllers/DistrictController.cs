using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Kontrax.InfoCenter.DAL;
using Kontrax.InfoCenter.Portal.Models;
using Newtonsoft.Json;
using System.Data.Entity.Spatial;
using Kontrax.InfoCenter.Portal.Utils;

namespace Kontrax.InfoCenter.Portal.Controllers
{
    [Authorize(Roles = Utils.InfoCenterRoles._SuperUser)]
    public class DistrictController : BaseController
    {

        //
        // GET: /District/

        public ActionResult Index()
        {
            //return View(context.DISTRICTs.ToList());
            return View();

        }

        [HttpPost]
        public JsonResult IndexJson(int page, int rows, string sidx, string sord)
        {
            List<DISTRICT> searchResult = context.DISTRICTs.ToList();

            int rowstart = (page * rows) - rows;
            int rowend = page * rows;

            string sortExpression = string.Empty;
            if (!String.IsNullOrEmpty(sidx))
            {
                sortExpression = sidx + " " + sord;
            }
            else
            {
                sord = "id " + sord;
            }

            var records = (from district in searchResult
                           select new
                           {
                               ID = district.ID,
                               CODE = district.CODE,
                               NAME = district.NAME,
                               ADDRESS = district.ADDRESS,
                               DISTRICT_TYPE = district.DISTRICT_TYPE.NAME,
                               ZIP = district.ZIP,
                               EFECTIVE = district.EFECTIVE,
                               LOCALIZED_NAME = district != null ? district.LocalizedName.VALUE : ""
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
        // GET: /District/Details/5

        public ActionResult Details(int id = 0)
        {
            DISTRICT district = context.DISTRICTs.Find(id);
            if (district == null)
            {
                return HttpNotFound();
            }
            return View(district);
        }

        //
        // GET: /District/Create

        public ActionResult Create()
        {
            ViewBag.DISTRICT_TYPE_ID = new SelectList(context.DISTRICT_TYPE, "ID", "NAME");
            return View();
        }

        //
        // POST: /District/Create

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(DISTRICT district)
        {
            if (ModelState.IsValid)
            {
                district.EFECTIVE = true;

                context.DISTRICTs.Add(district);
                context.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.DISTRICT_TYPE_ID = new SelectList(context.DISTRICT_TYPE, "ID", "NAME");
            return View(district);
        }

        //
        // GET: /District/Edit/5

        public ActionResult Edit(int id = 0)
        {
            DISTRICT district = context.DISTRICTs.Find(id);
            ViewBag.DistrictTypeId = new SelectList(context.DISTRICT_TYPE, "ID", "NAME", district.DISTRICT_TYPE_ID);
            if (district == null)
            {
                return HttpNotFound();
            }
            return View(new District() { ID = district.ID, Name = district.NAME, LocalizedName = district.LocalizedName.VALUE, Address = district.ADDRESS, Zip = district.ZIP, DistrictTypeId = district.DISTRICT_TYPE_ID, Code = district.CODE, Effective = district.EFECTIVE });
        }


        [AllowAnonymous]
        public JsonResult GetPoints(int district)
        {
            var points = from i in context.DISTRICT_POINT
                         where i.DISTRICT_ID == district
                         select new SinglePoint
                         {
                             Lat = i.NODE.Latitude.Value,
                             Lng = i.NODE.Longitude.Value
                         };

            return Json(points, JsonRequestBehavior.AllowGet);
        }

        [AllowAnonymous]
        public JsonResult GetAllPoints(string CODE)
        {
            var districts = context.DISTRICTs.ToList();
            var singleDistricts = new List<SingleDistrict>();

            foreach (var district in districts)
            {
                var points = from i in context.DISTRICT_POINT
                             where i.DISTRICT_ID == district.ID
                             && (CODE == "ALL" || i.DISTRICT.DISTRICT_TYPE.CODE == CODE)
                             select new SinglePoint
                             {
                                 Lat = i.NODE.Latitude.Value,
                                 Lng = i.NODE.Longitude.Value
                             };
                SingleDistrict singleDistrict = new SingleDistrict();
                singleDistrict.Name = district.NAME;
                singleDistrict.Points = points.ToList();

                singleDistricts.Add(singleDistrict);
            }

            var result = Json(singleDistricts, JsonRequestBehavior.AllowGet);
            result.MaxJsonLength = 4 * 1024 * 1024;
            return result;
        }


        [AllowAnonymous]
        public JsonResult Contains(string point, string CODE)
        {
            Geography geography = new Geography();

            var selected_district = geography.Contains(point, CODE);

            if (selected_district != null)
            {
                return Json(selected_district.LocalizedName.VALUE, JsonRequestBehavior.AllowGet);
            }
            else
            {
                return Json("", JsonRequestBehavior.AllowGet);
            }
        }


        //
        // POST: /District/Edit/5

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(District district, string points)
        {
            if (ModelState.IsValid)
            {
                var dbDistrict = context.DISTRICTs.Include(p => p.DISTRICT_POINT).Single(p => p.ID == district.ID);
                //context.Entry(dbDistrict).CurrentValues.SetValues(district);
                dbDistrict.NAME = district.Name;
                dbDistrict.ADDRESS = district.Address;
                dbDistrict.CODE = district.Code;
                dbDistrict.DISTRICT_TYPE_ID = district.DistrictTypeId;
                dbDistrict.EFECTIVE = district.Effective;
                dbDistrict.ZIP = district.Zip;

                var pts = (string[])JsonConvert.DeserializeObject(points, typeof(string[]));

                foreach (var point in dbDistrict.DISTRICT_POINT.ToList())
                    context.DISTRICT_POINT.Remove(point);

                Geography geo = new Geography();
                var isClockWise = geo.IsClockwisePolygon(pts);
                if (isClockWise)
                {
                    pts = pts.Reverse().ToArray();
                }

                foreach (var point in pts)
                {
                    var coordinates = point.Split(',');
                    // 4326 e WGS84
                    var item = DbGeography.PointFromText(String.Format("POINT({0} {1})", coordinates[1], coordinates[0]), 4326);

                    var district_point = new DISTRICT_POINT();
                    district_point.NODE = item;
                    dbDistrict.DISTRICT_POINT.Add(district_point);
                }

                var all_points = from i in dbDistrict.DISTRICT_POINT
                                 select i.NODE;

                var mem_points = from i in all_points.ToList()
                                 select String.Format("{0} {1}", i.Longitude.Value, i.Latitude.Value).Replace(",", ".");

                var list_points = mem_points.ToList();
                if (list_points.Count() > 0)
                {
                    list_points.Add(list_points[0]);


                    var array_points = String.Join(",", list_points.ToArray());
                    try
                    {

                        var polygon = DbGeography.PolygonFromText("POLYGON((" + array_points + "))", 4326);
                        dbDistrict.POLYGON = polygon;
                    }
                    catch
                    {
                    }

                }

                context.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.DISTRICT_TYPE_ID = new SelectList(context.DISTRICT_TYPE, "ID", "NAME", district.DistrictTypeId);
            return View(district);
        }

        //
        // GET: /District/Delete/5

        public ActionResult Delete(int id = 0)
        {
            DISTRICT district = context.DISTRICTs.Find(id);
            if (district == null)
            {
                return HttpNotFound();
            }
            return View(district);
        }

        //
        // POST: /District/Delete/5

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            DISTRICT district = context.DISTRICTs.Find(id);
            district.EFECTIVE = false;
            context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}