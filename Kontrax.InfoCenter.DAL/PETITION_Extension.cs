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
    public partial class PETITION
    {
        public byte[] toExcel(bool toCSV, string serverUrl)
        {
            using (ExcelPackage pck = new ExcelPackage())
            {

                ExcelWorksheet ws = pck.Workbook.Worksheets.Add("Petition");

                #region SubmitterInfo

                using (ExcelRange rng = ws.Cells["A1:F1"])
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
                    rng.Value = Resources.Submitter.NotificationPhone;
                }

                using (ExcelRange rng = ws.Cells["E1:E1"])
                {
                    rng.Value = Resources.Signal.Status;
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
                    rng.Value = this.NOTIFICATION_PHONE;
                }

                using (ExcelRange rng = ws.Cells["E2:E2"])
                {
                    if (this.PETITION_STATUS != null)
                    {
                        rng.Value = this.PETITION_STATUS.NAME;
                    }
                }

                #endregion

                #region Signal Details
                using (ExcelRange rng = ws.Cells["B4:N4"])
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
                using (ExcelRange rng = ws.Cells["G4:G4"])
                {
                    rng.Value = Resources.Signal.DistrictID;
                }
                using (ExcelRange rng = ws.Cells["H4:H4"])
                {
                    rng.Value = Resources.Signal.City;
                }
                using (ExcelRange rng = ws.Cells["I4:I4"])
                {
                    rng.Value = Resources.Signal.Neighbourhood;
                }
                using (ExcelRange rng = ws.Cells["J4:J4"])
                {
                    rng.Value = Resources.Signal.Street;
                }
                using (ExcelRange rng = ws.Cells["K4:K4"])
                {
                    rng.Value = Resources.Signal.StreetNo;
                }
                using (ExcelRange rng = ws.Cells["L4:L4"])
                {
                    rng.Value = Resources.Signal.Entrance;
                }
                using (ExcelRange rng = ws.Cells["M4:M4"])
                {
                    rng.Value = Resources.Signal.Floor;
                }
                using (ExcelRange rng = ws.Cells["N4:N4"])
                {
                    rng.Value = Resources.Signal.Apartment;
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
                using (ExcelRange rng = ws.Cells["G5:G5"])
                {
                    if (this.DISTRICT != null)
                    {
                        rng.Value = this.DISTRICT.NAME;
                    }
                }
                using (ExcelRange rng = ws.Cells["H5:H5"])
                {
                    rng.Value = this.CITY;
                }
                using (ExcelRange rng = ws.Cells["I5:I5"])
                {
                    rng.Value = this.NEIGHBOURHOOD;
                }
                using (ExcelRange rng = ws.Cells["J5:J5"])
                {
                    rng.Value = this.STREET;
                }
                using (ExcelRange rng = ws.Cells["K5:K5"])
                {
                    rng.Value = this.STREET_NO;
                }
                using (ExcelRange rng = ws.Cells["L5:L5"])
                {
                    rng.Value = this.ENTRANCE;
                }
                using (ExcelRange rng = ws.Cells["M5:M5"])
                {
                    rng.Value = this.FLOOR;
                }
                using (ExcelRange rng = ws.Cells["N5:N5"])
                {
                    rng.Value = this.APARTMENT;
                }
                #endregion

                using (ExcelRange all = ws.Cells["A1:N5"])
                {
                    all.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    all.AutoFitColumns();
                }

                if(!toCSV)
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
            var petition = new XMLSignal();

            petition.ID = Convert.ToString(this.ID);

            petition.Submitter = new SignalSubmitter();
            petition.Submitter.Name = System.Net.WebUtility.HtmlEncode(this.SUBMITTER.NAME);
            petition.Submitter.Email = this.SUBMITTER.EMAIL;
            petition.Submitter.Phone = this.SUBMITTER.PHONE;
            petition.Submitter.NotificationPhone = this.NOTIFICATION_PHONE;
            petition.Submitter.UserName = new SignalSubmitterUserName();
            petition.Submitter.UserName.Value = this.UserProfile == null ? "" : System.Net.WebUtility.HtmlEncode(this.UserProfile.UserName);

            petition.Subject = this.NAME;
            petition.Description = this.DESCRIPTION;
            petition.Timestamp = this.TIMESTAMP;
            petition.TimestampSpecified = true;
            petition.ClerkID = this.CLERK_NUMBER;
            if (this.CLERK_DATE.HasValue)
            {
                petition.ClerkTimestampSpecified = true;
                petition.ClerkTimestamp = CLERK_DATE.Value;
            }

            petition.Address = new SignalAddress();
            if (this.DISTRICT != null)
            {
                petition.Address.District = this.DISTRICT.NAME;
            }

            petition.Address.City = this.CITY;
            petition.Address.Neighbourhood = this.NEIGHBOURHOOD;
            petition.Address.Street = this.STREET;
            petition.Address.StreetNo = this.STREET_NO;

            petition.Category = new SignalCategory();
            petition.Category.Value = this.CATEGORY.NAME;
            petition.Category.Code = this.CATEGORY.POSITION;
            
            petition.Script = new SignalScript();
            petition.Script.Code = this.SCRIPT.POSITION;
            petition.Script.Value = this.SCRIPT.NAME;

            if (this.SCRIPT.RESOLVE_MEAN_DURATION.HasValue)
            {
                petition.Script.MeanResolveDaysSpecified = true;
                petition.Script.MeanResolveDays = this.SCRIPT.RESOLVE_MEAN_DURATION.Value;
            }

            petition.Address.Apartment = this.APARTMENT;
            petition.Address.Block = this.BUILDING_NO;
            petition.Address.City = this.CITY;
            petition.Address.Entrance = this.ENTRANCE;
            petition.Address.Floor = this.FLOOR;
            petition.Address.Neighbourhood = this.NEIGHBOURHOOD;
            petition.Address.Street = this.STREET;
            petition.Address.StreetNo = this.STREET_NO;

            int counter = 0;
            var survey = this.PETITION_SURVEY.OrderByDescending(i => i.StartDateTime).FirstOrDefault();

            if (survey != null){
                petition.Survey = new SignalSurvey();
                petition.Survey.Result = new SignalSurveyResult[survey.PETITION_SURVEY_ANSWER.Count];

                foreach (var survey_answer in survey.PETITION_SURVEY_ANSWER)
                {
                    petition.Survey.Result[counter] = new SignalSurveyResult();
                    petition.Survey.Result[counter].Question = survey_answer.Question;
                    petition.Survey.Result[counter].Answer = survey_answer.Answer;
                    counter++;
                }
            }


            petition.DisplayLink = serverUrl + "/bg/Petition/Details/" + this.ID;
            petition.AttachedDocuments = Convert.ToString(this.ATTACHMENTS.Count());
            XmlSerializer serializer =
                    new XmlSerializer(typeof(XMLSignal));
            StringWriter textWriter = new StringWriter();

            serializer.Serialize(textWriter, petition);
            return textWriter.ToString();

        }


        /// <summary>
        /// Remove illegal XML characters from a string.
        /// </summary>
        private string SanitizeXmlString(string xml)
        {
            if (xml == null)
            {
                throw new ArgumentNullException("xml");
            }

            StringBuilder buffer = new StringBuilder(xml.Length);

            foreach (char c in xml)
            {
                if (IsLegalXmlChar(c))
                {
                    buffer.Append(c);
                }
            }

            return buffer.ToString();
        }

        /// <summary>
        /// Whether a given character is allowed by XML 1.0.
        /// </summary>
        private bool IsLegalXmlChar(int character)
        {
            return
            (
                 character == 0x9 /* == '\t' == 9   */          ||
                 character == 0xA /* == '\n' == 10  */          ||
                 character == 0xD /* == '\r' == 13  */          ||
                (character >= 0x20 && character <= 0xD7FF) ||
                (character >= 0xE000 && character <= 0xFFFD) ||
                (character >= 0x10000 && character <= 0x10FFFF)
            );
        }
    }
}
