using Kontrax.InfoCenter.Portal.Models;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Kontrax.InfoCenter.Portal.Utils
{
    public class ExcelUtils
    {
        public static byte[] DumpExcel<T>(IEnumerable<T> tbl, int StartRow = 1)
        {
            using (ExcelPackage pck = new ExcelPackage())
            {
                //Create the worksheet
                ExcelWorksheet ws = pck.Workbook.Worksheets.Add("Report");
                
                //Load the datatable into the sheet, starting from cell A1. Print the column names on row 1
                ws.Cells["A" + StartRow.ToString()].LoadFromCollectionWithHeaders(tbl, StartRow);


                if (tbl is IEnumerable<SearchResultModel>)
                {
                    using (ExcelRange all = ws.Cells[1, 1, (StartRow + 1 + tbl.Count()), 24])
                    {
                        all.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        all.AutoFitColumns();
                    }

                    using (ExcelRange rng = ws.Cells[StartRow, 1, StartRow, 1])
                    {
                        if (rng.Value.Equals("Време на подаване") || rng.Value.Equals("TimeStamp"))
                        {
                            using (ExcelRange col = ws.Cells[StartRow + 1, 1, (StartRow + 1 + tbl.Count()), 1])
                            {
                                col.Style.Numberformat.Format = "dd.mm.yy hh:mm:ss";
                            }
                        }
                        else
                        {
                            using (ExcelRange col = ws.Cells[StartRow + 1, 4, (StartRow + 1 + tbl.Count()), 4])
                            {
                                col.Style.Numberformat.Format = "dd.mm.yy hh:mm:ss";
                            }
                        }
                    }
                }

                if (tbl is IEnumerable<SearchIRResultModel>)
                {
                    using (ExcelRange all = ws.Cells[1, 1, (StartRow + 1 + tbl.Count()), 10])
                    {
                        all.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        all.AutoFitColumns();
                    }

                    using (ExcelRange rng = ws.Cells[StartRow, 1, StartRow, 1])
                    {
                        if (rng.Value.Equals("Време на подаване") || rng.Value.Equals("TimeStamp"))
                        {
                            using (ExcelRange col = ws.Cells[StartRow + 1, 1, (StartRow + 1 + tbl.Count()), 1])
                            {
                                col.Style.Numberformat.Format = "dd.mm.yy hh:mm:ss";
                            }
                        }
                        else
                        {
                            using (ExcelRange col = ws.Cells[StartRow + 1, 4, (StartRow + 1 + tbl.Count()), 4])
                            {
                                col.Style.Numberformat.Format = "dd.mm.yy hh:mm:ss";
                            }
                        }
                    }
                }

                if (tbl is IEnumerable<SearchPetitionResultModel>)
                {
                    using (ExcelRange all = ws.Cells[1, 1, (StartRow + 1 + tbl.Count()), 24])
                    {
                        all.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        all.AutoFitColumns();
                    }

                    using (ExcelRange rng = ws.Cells[StartRow, 1, StartRow, 1])
                    {
                        if (rng.Value.Equals("Време на подаване") || rng.Value.Equals("TimeStamp"))
                        {
                            using (ExcelRange col = ws.Cells[StartRow + 1, 1, (StartRow + 1 + tbl.Count()), 1])
                            {
                                col.Style.Numberformat.Format = "dd.mm.yy hh:mm:ss";
                            }
                        }
                        else
                        {
                            using (ExcelRange col = ws.Cells[StartRow + 1, 4, (StartRow + 1 + tbl.Count()), 4])
                            {
                                col.Style.Numberformat.Format = "dd.mm.yy hh:mm:ss";
                            }
                        }
                    }
                }

                return pck.GetAsByteArray();
            }
        }
    }
}