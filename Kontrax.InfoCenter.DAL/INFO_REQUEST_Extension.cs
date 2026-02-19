using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
using OfficeOpenXml;
using OfficeOpenXml.Style;

namespace Kontrax.InfoCenter.DAL
{
    public partial class INFO_REQUEST
    {
        public byte[] toExcel(bool toCSV, string serverUrl)
        {
            using (ExcelPackage pck = new ExcelPackage())
            {

                ExcelWorksheet ws = pck.Workbook.Worksheets.Add("InfoRequest");

                #region SubmitterInfo

                using (ExcelRange rng = ws.Cells["A1:E1"])
                {
                    rng.Style.Font.Bold = true;
                }
                using (ExcelRange rng = ws.Cells["A1:A1"])
                {
                    rng.Value = Resources.Submitter.Name;
                }

                using (ExcelRange rng = ws.Cells["B1:B1"])
                {
                    rng.Value = Resources.Submitter.Email;
                }

                using (ExcelRange rng = ws.Cells["C1:C1"])
                {
                    rng.Value = Resources.Submitter.Phone;
                }

                using (ExcelRange rng = ws.Cells["D1:D1"])
                {
                    rng.Value = Resources.Signal.Status;
                }
                
                using (ExcelRange rng = ws.Cells["E1:E1"])
                {
                    rng.Value = Resources.Signal.DisplayLink;
                }


                using (ExcelRange rng = ws.Cells["A2:A2"])
                {
                    rng.Value = this.SUBMITTER.NAME;
                }

                using (ExcelRange rng = ws.Cells["B2:B2"])
                {
                    rng.Value = this.SUBMITTER.EMAIL;
                }

                using (ExcelRange rng = ws.Cells["C2:C2"])
                {
                    rng.Value = this.SUBMITTER.PHONE;
                }

                using (ExcelRange rng = ws.Cells["D2:D2"])
                {
                    if (this.STATUS != null)
                    {
                        rng.Value = this.STATUS.NAME;
                    }
                }

                using (ExcelRange rng = ws.Cells["E2:E2"])
                {
                    //TODO da vidia kakva shte e tochnia pat sled akto se napravi kontrolera.
                    rng.Value = serverUrl + this.DISPLAY_NUMBER;
                }
                #endregion
                
                #region InfoRequest Details
                using (ExcelRange rng = ws.Cells["B4:G4"])
                {
                    rng.Style.Font.Bold = true;
                }


                using (ExcelRange rng = ws.Cells["B4:B4"])
                {
                    rng.Value = Resources.Signal.TimeStamp;
                }
                using (ExcelRange rng = ws.Cells["C4:C4"])
                {
                    rng.Value = Resources.Signal.Name;
                }
                using (ExcelRange rng = ws.Cells["D4:D4"])
                {
                    rng.Value = Resources.Signal.Description;
                }
                using (ExcelRange rng = ws.Cells["E4:E4"])
                {
                    rng.Value = Resources.Signal.Category;
                }
                using (ExcelRange rng = ws.Cells["F4:F4"])
                {
                    rng.Value = Resources.Signal.Script;
                }

                using (ExcelRange rng = ws.Cells["B5:B5"])
                {
                    rng.Value = this.TIMESTAMP;
                    rng.Style.Numberformat.Format = "dd.mm.yy hh:mm:ss";
                }
                using (ExcelRange rng = ws.Cells["C5:C5"])
                {
                    rng.Value = this.NAME;
                }
                using (ExcelRange rng = ws.Cells["D5:D5"])
                {
                    rng.Value = this.DESCRIPTION;
                }
                using (ExcelRange rng = ws.Cells["E5:E5"])
                {
                    rng.Value = this.CATEGORY.NAME;
                }
                using (ExcelRange rng = ws.Cells["F5:F5"])
                {
                    if (this.SCRIPT != null)
                    {
                        rng.Value = this.SCRIPT.NAME;
                    }
                }

                #endregion

                using (ExcelRange all = ws.Cells["A1:F5"])
                {
                    all.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    all.AutoFitColumns();
                }


                if (!toCSV)
                    return pck.GetAsByteArray();

                string delimiter = ";";
                int maxColumnNumber = ws.Dimension.End.Column;
                int rowCount = ws.Dimension.End.Row;
                string result = string.Empty;

                for (int i = 1; rowCount + 1 > i; i++)
                {
                    string row = string.Empty;

                    for (int m = 1; maxColumnNumber + 1 > m; m++)
                    {
                        string val = string.Empty;

                        if (ws.Cells[i, m].Value != null)
                            val = ws.Cells[i, m].Value.ToString();

                        row = row + val + delimiter;
                    }
                    row = row + Environment.NewLine;
                    result = result + row;
                }

                return Encoding.UTF8.GetBytes(result);
            }
        }

        public string ToXML(string serverUrl)
        {
            var infoRequest = new XMLInfoRequest();

            infoRequest.Submitter = new InfoRequestSubmitter();
            infoRequest.Submitter.Name = this.SUBMITTER.NAME;
            infoRequest.Submitter.Email = this.SUBMITTER.EMAIL;
            infoRequest.Submitter.Phone = this.SUBMITTER.PHONE;
            if (this.NOTIFICATION.HasValue)
            {
                infoRequest.Submitter.Notification = this.NOTIFICATION.Value;
            }

            infoRequest.Subject = this.NAME;
            infoRequest.Description = this.DESCRIPTION;
            infoRequest.Timestamp = this.TIMESTAMP;

            infoRequest.Category = new InfoRequestCategory();
            infoRequest.Category.Name = this.CATEGORY.NAME;
            if (this.SCRIPT != null)
            {
                infoRequest.Category.SubType = this.SCRIPT.NAME;
            }

            infoRequest.DisplayLink = serverUrl + this.DISPLAY_NUMBER;
            XmlSerializer serializer =
                    new XmlSerializer(typeof(XMLInfoRequest));
            StringWriter textWriter = new StringWriter();

            serializer.Serialize(textWriter, infoRequest);
            return textWriter.ToString();
        }

    }
}
