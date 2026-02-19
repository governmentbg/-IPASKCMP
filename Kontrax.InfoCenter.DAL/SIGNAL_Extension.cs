using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.Net.Http;

namespace Kontrax.InfoCenter.DAL
{
    public partial class SIGNAL
    {

        public string AssignedUserName { get; set; }
        public byte[] toExcel(bool toCSV, string serverUrl)
        {
            using (ExcelPackage pck = new ExcelPackage())
            {

                ExcelWorksheet ws = pck.Workbook.Worksheets.Add("Signal");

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


                using (ExcelRange rng = ws.Cells["F1:F1"])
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
                    rng.Value = this.NOTIFICATION_PHONE;
                }

                using (ExcelRange rng = ws.Cells["E2:E2"])
                {
                    if (this.STATUS != null)
                    {
                        rng.Value = this.STATUS.NAME;
                    }
                }

                using (ExcelRange rng = ws.Cells["F2:F2"])
                {
                    rng.Value = serverUrl + this.DISPLAY_NUMBER;
                }
                #endregion

                #region Signal Details
                using (ExcelRange rng = ws.Cells["B4:M4"])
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
                    rng.Value = Resources.Signal.Address;
                }
                using (ExcelRange rng = ws.Cells["H4:H4"])
                {
                    rng.Value = Resources.Signal.DistrictID;
                }
                using (ExcelRange rng = ws.Cells["I4:I4"])
                {
                    rng.Value = Resources.Signal.TownID;
                }
                using (ExcelRange rng = ws.Cells["J4:J4"])
                {
                    rng.Value = Resources.Signal.City;
                }
                using (ExcelRange rng = ws.Cells["K4:K4"])
                {
                    rng.Value = Resources.Signal.Neighbourhood;
                }
                using (ExcelRange rng = ws.Cells["L4:L4"])
                {
                    rng.Value = Resources.Signal.Street;
                }
                using (ExcelRange rng = ws.Cells["M4:M4"])
                {
                    rng.Value = Resources.Signal.StreetNo;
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
                    rng.Value = this.ADDRESS;
                }
                using (ExcelRange rng = ws.Cells["H5:H5"])
                {
                    if (this.DISTRICT != null)
                    {
                        rng.Value = this.DISTRICT.NAME;
                    }
                }
                using (ExcelRange rng = ws.Cells["I5:I5"])
                {
                    if (this.Town != null)
                    {
                        rng.Value = this.Town.NAME;
                    }
                }
                using (ExcelRange rng = ws.Cells["J5:J5"])
                {
                    rng.Value = this.CITY;
                }
                using (ExcelRange rng = ws.Cells["K5:K5"])
                {
                    rng.Value = this.NEIGHBOURHOOD;
                }
                using (ExcelRange rng = ws.Cells["L5:L5"])
                {
                    rng.Value = this.STREET;
                }
                using (ExcelRange rng = ws.Cells["M5:M5"])
                {
                    rng.Value = this.STREET_NO;
                }
                #endregion

                using (ExcelRange all = ws.Cells["A1:M5"])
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

        public string ToXML(string serverUrl)
        {
            var signal = new XMLSignal();

            signal.ID = Convert.ToString(this.ID);

            signal.Submitter = new SignalSubmitter();
            signal.Submitter.Name = SanitizeXmlString(System.Net.WebUtility.HtmlEncode(this.SUBMITTER.NAME) ?? "");
            signal.Submitter.Email = this.SUBMITTER.EMAIL;
            signal.Submitter.Phone = this.SUBMITTER.PHONE;
            signal.Submitter.NotificationPhone = this.NOTIFICATION_PHONE;
            signal.Submitter.UserName = new SignalSubmitterUserName();
            signal.Submitter.UserName.Value = this.UserProfile == null ? "" : System.Net.WebUtility.HtmlEncode(this.UserProfile.UserName);

            signal.Subject = SanitizeXmlString(this.NAME ?? "");
            signal.Description = SanitizeXmlString(this.DESCRIPTION ?? "");
            signal.Timestamp = this.TIMESTAMP;
            signal.TimestampSpecified = true;
            signal.ClerkID = this.CLERK_NUMBER;
            if (this.CLERK_DATE.HasValue)
            {
                signal.ClerkTimestampSpecified = true;
                signal.ClerkTimestamp = CLERK_DATE.Value;
            }

            signal.Address = new SignalAddress();
            signal.Address.Approximate = this.ADDRESS;
            if (this.DISTRICT != null)
            {
                signal.Address.District = this.DISTRICT.NAME;
            }
            if (this.Town != null)
            {
                signal.Address.Town = this.Town.NAME;
            }

            signal.Address.City = this.CITY;
            signal.Address.Neighbourhood = this.NEIGHBOURHOOD;
            signal.Address.Street = this.STREET;
            signal.Address.StreetNo = this.STREET_NO;

            signal.Category = new SignalCategory();
            signal.Category.Value = this.CATEGORY.NAME;
            signal.Category.Code = this.CATEGORY.POSITION;

            signal.Script = new SignalScript();
            signal.Script.Code = this.SCRIPT.POSITION;
            signal.Script.Value = this.SCRIPT.NAME;

            if (this.SCRIPT.RESOLVE_MEAN_DURATION.HasValue)
            {
                signal.Script.MeanResolveDaysSpecified = true;
                signal.Script.MeanResolveDays = this.SCRIPT.RESOLVE_MEAN_DURATION.Value;
            }

            signal.Address.Coordinates = new SignalAddressCoordinates();
            signal.Address.Coordinates.Lattitude = this.LOCATION.Latitude.Value.ToString().Replace(",", ".");
            signal.Address.Coordinates.Longtitude = this.LOCATION.Longitude.Value.ToString().Replace(",", ".");
            signal.Address.Apartment = this.APARTMENT;
            signal.Address.Approximate = this.ADDRESS;
            signal.Address.Block = this.BUILDING_NO;
            signal.Address.City = this.CITY;
            signal.Address.District = this.DISTRICT.NAME;
            signal.Address.Entrance = this.ENTRANCE;
            signal.Address.Floor = this.FLOOR;
            signal.Address.Neighbourhood = this.NEIGHBOURHOOD;
            signal.Address.Street = this.STREET;
            signal.Address.StreetNo = this.STREET_NO;

            if (this.POLYGON != null)
            {
                signal.Address.TypeOfFigure = 2;
            }
            else
                if (this.POLYLINE != null)
            {
                signal.Address.TypeOfFigure = 1;
            }
            else
            {
                signal.Address.TypeOfFigure = 0;
            }

            try
            {
                using (HttpClient client = new HttpClient())
                {
                    using (var context = new InfoCenterEntities())
                    {
                        var settings = context.SETTINGS.FirstOrDefault();

                        var url = "https://maps.googleapis.com/maps/api/staticmap?center={0},{1}&markers=color:red|{0},{1}&zoom=16&size=640x480&key={2}";
                        url = String.Format(url, signal.Address.Coordinates.Lattitude, signal.Address.Coordinates.Longtitude, settings.GOOGLE_MAPS_KEY);

                        byte[] image = client.GetByteArrayAsync(url).Result;
                        signal.Address.StaticMap = Convert.ToBase64String(image);
                    }
                }
            }
            catch (Exception ex) 
            {
                // Записваме кода на грешката, за да се подаде към 
                signal.Address.StaticMap = $"Грешка при извличане на статична карта: {ex.Message}";
            }

            int counter = 0;
            var survey = this.Surveys.OrderByDescending(i => i.StartDateTime).FirstOrDefault();

            if (survey != null)
            {
                signal.Survey = new SignalSurvey();
                signal.Survey.Result = new SignalSurveyResult[survey.Survey_Answer.Count];

                foreach (var survey_answer in survey.Survey_Answer)
                {
                    signal.Survey.Result[counter] = new SignalSurveyResult();
                    signal.Survey.Result[counter].Question = survey_answer.Question;
                    signal.Survey.Result[counter].Answer = survey_answer.Answer;
                    counter++;
                }
            }

            signal.DisplayLink = serverUrl + "/bg/Signal/Details/" + this.ID;
            signal.AttachedDocuments = Convert.ToString(this.IMAGEs.Count());
            XmlSerializer serializer =
                    new XmlSerializer(typeof(XMLSignal));
            StringWriter textWriter = new StringWriter();

            serializer.Serialize(textWriter, signal);
            return textWriter.ToString();
        }
    }
}
