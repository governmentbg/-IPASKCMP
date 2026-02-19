using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection;
using System.Web;
using OfficeOpenXml;
using System.Globalization;
using System.Threading;

namespace Kontrax.InfoCenter.Portal.Utils
{
    public static class ExcelExtensions
    {
        public static ExcelRangeBase LoadFromCollectionWithHeaders<T>(this ExcelRange excelRange, IEnumerable<T> list, int Row = 1)
        {
            excelRange.LoadFromCollection<T>(list, true);

            int ColumnsCount = 0;

            if (list.Count() > 0)
            {
                ColumnsCount = excelRange.Worksheet.Cells.Count() / list.Count();
            }
            else
            {
                ColumnsCount = excelRange.Worksheet.Cells.Count();
            }
            for (int Column = 1; Column <= ColumnsCount; Column++)
            {
                string IncorrectHeader = (((OfficeOpenXml.ExcelRangeBase)(excelRange.Worksheet.Cells[Row, Column]))).Text;

                PropertyInfo[] Properties = typeof(T).GetProperties();
                var Property = Properties.Where(i => i.Name.Replace("_", " ") == IncorrectHeader).FirstOrDefault();
                if (Property != null)
                {
                    object[] DisplayAttributes = Property.GetCustomAttributes(typeof(DisplayAttribute), true);

                    if (DisplayAttributes.Length == 1)
                    {
                        var attribute = (DisplayAttribute)(DisplayAttributes[0]);
                        (((OfficeOpenXml.ExcelRangeBase)(excelRange.Worksheet.Cells[Row, Column]))).Value = attribute.GetName();
                    }
                }
            }

            return excelRange;
        }
    }
}