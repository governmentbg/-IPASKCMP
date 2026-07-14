using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Kontrax.InfoCenter.DAL;
using Kontrax.InfoCenter.Portal.Utils;
using Kontrax.InfoCenter.Portal.Models;
using Newtonsoft.Json;
using System.Linq.Expressions;
using OfficeOpenXml;
using System.Drawing;
using OfficeOpenXml.Style;

namespace Kontrax.InfoCenter.Portal.Controllers
{
    [Authorize(Roles=Utils.InfoCenterRoles._SuperUser)]
    public class ScriptController : BaseController
    {
        //
        // GET: /Script/

        public ActionResult Index()
        {
            //return View(context.SCRIPTs.ToList());
            return View();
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
                sortExpression = "POSITION " + sord;
            }

            List<SCRIPT> searchResult = context.SCRIPTs.ToList();
            var records = (from script in searchResult
                           select new { ID = script.ID,
                                        POSITION = script.POSITION,
                                        NAME = script.NAME,
                                        LOCALIZED_NAME = script.LocalizedName.VALUE,
                                        CATEGORY = script.CATEGORY.LocalizedName.VALUE,
                                        CODE = script.CODE,
                                        COLOR = script.COLOR,
                                        MARK = script.MARK,
                                        CREATION_DATE = script.CREATION_DATE,
                                        CREATED_BY = script.CREATED_BY,
                                        FOR_SIGNAL = script.FOR_SIGNAL,
                                        FOR_INFO_REQUEST = script.FOR_INFO_REQUEST,
                                        FOR_PETITION = script.FOR_PETITION,
                                        FOR_WITHOUT_ADDRESS = script.FOR_WITHOUT_ADDRESS,
                                        EFECTIVE = script.EFECTIVE }).OrderBy(sortExpression).Skip(rowstart).Take(rows);

            var jsonData = new
            {
                total = (searchResult.Count > 0 ? (searchResult.Count + rows - 1) / rows : 1),
                page = page,
                records = searchResult.Count(),
                rows = records
            };
            return Json(jsonData, JsonRequestBehavior.AllowGet);
        }

        //
        // GET: /Script/Details/5

        public ActionResult Details(int id = 0)
        {
            SCRIPT script = context.SCRIPTs.Find(id);
            if (script == null)
            {
                return HttpNotFound();
            }
            return View(script);
        }

        //
        // GET: /Script/Create

        public ActionResult Create()
        {
            var script = new SCRIPT();
            script.CREATED_BY = User.Identity.Name;
            script.DATA = "[]";
            ViewBag.CATEGORY_ID = new SelectList(context.CATEGORies, "ID", "LocalizedName.VALUE", script.CATEGORY_ID);
            return View(script);
        }

        //
        // POST: /Script/Create

        [HttpPost]
        public ActionResult Create(SCRIPT script)
        {
            if (ModelState.IsValid)
            {
                string categoryPos = context.CATEGORies.Find(script.CATEGORY_ID).POSITION;

                script.CREATION_DATE = DateTime.Now;
                script.CREATED_BY = User.Identity.Name;
                script.RESOLVE_MEAN_DURATION = 7;
                script.DATA = "[]";
                script.EFECTIVE = true;
                script.MARK = categoryPos + "." + script.POSITION;
                context.SCRIPTs.Add(script);
                context.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.CATEGORY_ID = new SelectList(context.CATEGORies, "ID", "LocalizedName.Value", script.CATEGORY_ID);
            return View(script);
        }

        public FileContentResult Export()
        {
            using (ExcelPackage pck = new ExcelPackage())
            {
                var scripts = from script in context.SCRIPTs
                              group script by script.CATEGORY into g
                              orderby g.Key.POSITION
                              select new
                              {
                                  CATEGORY = g.Key,
                                  Scripts = g.OrderBy(s => s.POSITION).Select(s => new { POSITION = s.POSITION, NAME = s.NAME, MARK = s.MARK, RESP_ENT = s.RESPONSIBLE_ENTITY })
                              };
                ExcelWorksheet ws = pck.Workbook.Worksheets.Add("Скрипт");
                int currentRow = 1;
                ws.Cells["A1"].Value = "Код";
                ws.Cells["B1"].Value = "Име";
                ws.Cells["C1"].Value = "Идентификатор";
                ws.Cells["D1"].Value = "Отговорна структура";
                currentRow++;


                foreach (var CategoryScripts in scripts.ToList())
                {
                    ws.Cells[currentRow, 1].Value = CategoryScripts.CATEGORY.POSITION;
                    
                    ws.Cells[currentRow, 2, currentRow, 4].Merge = true;
                    ws.Cells[currentRow, 2, currentRow, 4].Value = CategoryScripts.CATEGORY.NAME;

                    ws.Cells[currentRow, 1, currentRow, 4].Style.Font.Bold = true;
                    ws.Cells[currentRow, 1, currentRow, 4].Style.Fill.PatternType = ExcelFillStyle.Solid;
                    ws.Cells[currentRow, 1, currentRow, 4].Style.Fill.BackgroundColor.SetColor(Color.LightGray);

                    currentRow++;
                    foreach (var s in CategoryScripts.Scripts)
                    {
                        ws.Cells[currentRow, 1].Value = s.POSITION;
                        ws.Cells[currentRow, 2].Value = s.NAME;
                        ws.Cells[currentRow, 3].Value = s.MARK;
                        ws.Cells[currentRow, 4].Value = s.RESP_ENT;
                        currentRow++;
                    }
                }
                ws.Cells[ws.Dimension.Address].AutoFitColumns();
                return File(pck.GetAsByteArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Scripts.xlsx");
            }
           
        }


        [AllowAnonymous]
        public JsonResult GetScript(int script_id)
        {
            var script = context.SCRIPTs.Find(script_id);
            return Json(script.DATA, JsonRequestBehavior.AllowGet);
        }

        //
        // GET: /Script/Edit/5

        public ActionResult Edit(int id = 0)
        {
            SCRIPT script = context.SCRIPTs.Find(id);
            ViewBag.CriticalId = new SelectList(context.SEVERITies, "ID", "VALUE", script.CRITICAL_ID);
            ViewBag.FrequencyId = new SelectList(context.SEVERITies, "ID", "VALUE", script.FREQUENCY_ID);
            ViewBag.ReliabilityId = new SelectList(context.SEVERITies, "ID", "VALUE", script.RELIABILITY_ID);
            ViewBag.CategoryId = new SelectList(context.CATEGORies.OrderBy(i => i.POSITION), "ID", "LocalizedName.Value", script.CATEGORY_ID);
            ViewBag.Code = new SelectList(Constants.FontAwesomeProClasses.Select(i=> new { ID = i, Value = i }).ToList(), "ID", "Value", script.CODE);

            ViewBag.CategoryPosition = script.CATEGORY.POSITION; 

            bool? modifier = null;
            if(script.MODIFIER != null)
                modifier = script.MODIFIER.Equals("district");

            if (script == null)
            {
                return HttpNotFound();
            }
            return View(new Script() {
                AdditionalInformation = script.ADDITIONAL_INFORMATION,
                CategoryId = script.CATEGORY_ID,
                ContactInformation = script.CONTACT_INFORMATION,
                CreatedBy = script.CREATED_BY,
                CreationDate = script.CREATION_DATE,
                CriticalId = script.CRITICAL_ID,
                Code = script.CODE,
                Color = script.COLOR,
                Data = script.DATA,
                Effective = script.EFECTIVE,
                ForInfoRequest = script.FOR_INFO_REQUEST,
                ForPetition = script.FOR_PETITION,
                ForWithoutAddress = script.FOR_WITHOUT_ADDRESS,
                ForSignal = script.FOR_SIGNAL,
                FrequencyId = script.FREQUENCY_ID,
                ID = script.ID,
                Mark = script.MARK,
                Modifiers = modifier,
                Name = script.NAME,
                LocalizedName = script.LocalizedName.VALUE,
                Position = script.POSITION,
                ReliabilityId = script.RELIABILITY_ID,
                ResolveMeanDuration = script.RESOLVE_MEAN_DURATION,
                ResponsibleEntity = script.RESPONSIBLE_ENTITY,
                Url = script.URL });
        }

        //
        // POST: /Script/Edit/5

        [HttpPost]
        [ValidateInput(false)]
        public ActionResult Edit(Script model)
        {
            if (ModelState.IsValid)
            {
                SCRIPT script = context.SCRIPTs.Find(model.ID);

                string categoryPos = script.CATEGORY.POSITION??"";
                string neWcategoryPos = String.Empty;
                bool change = false;

                if (script.CATEGORY_ID != model.CategoryId)
                {
                    neWcategoryPos = context.CATEGORies.Find(model.CategoryId).POSITION;
                    change = true;
                }

                //context.Entry(script).State = EntityState.Modified;
                script.CODE = model.Code;
                script.COLOR = model.Color;
                script.ADDITIONAL_INFORMATION = model.AdditionalInformation;
                script.CATEGORY_ID = model.CategoryId;
                script.CONTACT_INFORMATION = model.ContactInformation;
                script.CREATED_BY = model.CreatedBy;
                script.CREATION_DATE = model.CreationDate;
                script.CRITICAL_ID = model.CriticalId;
                script.DATA = model.Data;
                script.EFECTIVE = model.Effective;
                script.FOR_INFO_REQUEST = model.ForInfoRequest;
                script.FOR_PETITION = model.ForPetition;
                script.FOR_WITHOUT_ADDRESS = model.ForWithoutAddress;
                script.FOR_SIGNAL = model.ForSignal;
                script.FREQUENCY_ID = model.FrequencyId;

                if (model.Mark.StartsWith(categoryPos))
                {
                    if (change)
                    {
                        script.MARK = neWcategoryPos + "." + model.Position;
                    }
                    else
                    {
                        script.MARK = categoryPos + "." + model.Position;
                    }
                }
                else
                {
                    script.MARK = model.Mark;
                }

                script.NAME = model.Name;
                script.POSITION = model.Position;
                script.RELIABILITY_ID = model.ReliabilityId;
                script.RESOLVE_MEAN_DURATION = model.ResolveMeanDuration;
                script.RESPONSIBLE_ENTITY = model.ResponsibleEntity;
                script.URL = model.Url;
                
                if ((model.Modifiers.HasValue) && (model.Modifiers.Value))
                    script.MODIFIER = "district";
                else
                    script.MODIFIER = null;

                context.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.CriticalId = new SelectList(context.SEVERITies, "ID", "VALUE", model.CriticalId);
            ViewBag.FrequencyId = new SelectList(context.SEVERITies, "ID", "VALUE", model.FrequencyId);
            ViewBag.ReliabilityId = new SelectList(context.SEVERITies, "ID", "VALUE", model.ReliabilityId);
            ViewBag.CategoryId = new SelectList(context.CATEGORies.OrderBy(i => i.POSITION), "ID", "LocalizedName.VALUE", model.CategoryId);
            ViewBag.Code = new SelectList(Constants.FontAwesomeProClasses, model.Code);
            return View(model);
        }

        //
        // GET: /Script/Delete/5

        public ActionResult Delete(int id = 0)
        {
            SCRIPT script = context.SCRIPTs.Find(id);
            if (script == null)
            {
                return HttpNotFound();
            }
            return View(script);
        }

        //
        // POST: /Script/Delete/5

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(int id)
        {
            SCRIPT script = context.SCRIPTs.Find(id);
            script.EFECTIVE = false;
            //context.SCRIPTs.Remove(script);
            context.SaveChanges();
            return RedirectToAction("Index");
        }

    }
}
