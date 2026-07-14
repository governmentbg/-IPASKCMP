using Kontrax.InfoCenter.DAL;
using Kontrax.InfoCenter.Models;
using Kontrax.InfoCenter.Portal.Filters;
using Kontrax.InfoCenter.Portal.Models;
using Kontrax.InfoCenter.Portal.States;
using Kontrax.InfoCenter.Portal.Utils;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data.Entity.Spatial;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Http;
using System.Web.Http.Cors;
using System.Web.Security;
using WebMatrix.WebData;

namespace Kontrax.InfoCenter.Portal.Controllers.api
{
    [Authorize]
    [JwtAuthentication]
    [EnableCors(origins: "*", headers: "*", methods: "*")]
    public class SignalController : BaseApiController
    {
        private readonly InfoCenterEntities db;

        public SignalController()
        {
            db = new InfoCenterEntities();
        }

        [HttpPost]
        public HttpResponseMessage Add()
        {
            try
            {
                var model = PopulateSignalModel();
                AddSignalToDb(model);
                return Request.CreateResponse(HttpStatusCode.OK);
            }
            catch (Exception e)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, e.Message);
            }
        }

        [HttpPost]
        public HttpResponseMessage Feedback()
        {
            try
            {
                var model = PopulateFeedbackModel();
                AddFeedbackToDb(model);
                return Request.CreateResponse(HttpStatusCode.OK);
            }
            catch (Exception e)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, e.Message);
            }
        }

        [HttpGet]
        public IEnumerable<SignalGetModel> GetSignals(int takeCount = 10, int skipCount = 0)
        {
            var userId = WebSecurity.GetUserId(User.Identity.Name);
            var signals = db.SIGNALs
                .Where(x => x.UserID == userId)
                .OrderByDescending(x => x.ID)
                .Skip(skipCount)
                .Take(takeCount)
                .Select(x => new SignalGetModel
                {
                    Id = x.ID,
                    ShortDescription = x.NAME,
                    Timestamp = x.TIMESTAMP,
                    Category = x.CATEGORY.NAME,
                    StatusId = x.STATUS_ID,
                    StatusName = x.STATUS.NAME,
                    Answers = x.CLERK_ANSWER.Where(a => a.STATUS_ID == AnswerStatus.Аpproved).Count(),
                    Images = x.IMAGEs.Count,
                    Location = new LocationModel()
                    {
                        Lat = x.LOCATION.Latitude,
                        Lng = x.LOCATION.Longitude
                    }
                })
                .ToList();

            return signals;
        }

        /// <summary>
        /// Всички сигнали от последните 30 дни
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public IEnumerable<SignalGetModel> GetAllSignals(int? count)
        {
            var lastMonth = DateTime.Now.AddDays(-30);
            var signals = db.SIGNALs
                .OrderByDescending(x => x.ID)
                .Where(i => i.TIMESTAMP >= lastMonth)
                .Select(x => new SignalGetModel
                {
                    Id = x.ID,
                    ShortDescription = x.NAME,
                    Timestamp = x.TIMESTAMP,
                    Category = x.CATEGORY.NAME,
                    StatusId = x.STATUS_ID,
                    StatusName = x.STATUS.NAME,
                    Location = new LocationModel()
                    {
                        Lat = x.LOCATION.Latitude,
                        Lng = x.LOCATION.Longitude
                    }
                });

            if (count.HasValue)
            {
                signals = signals.Take(count.Value);
            }

            return signals.ToList();
        }

        [HttpGet]
        public HttpResponseMessage GetSignalDetails(int id)
        {
            try
            {
                var userId = WebSecurity.GetUserId(User.Identity.Name);
                var dbSignal = db.SIGNALs.Find(id);
                var signal = db.SIGNALs
                    .Where(s => s.ID == id)
                    .Select(s => new SignalDetailsModel
                    {
                        Id = id,
                        ShortDescription = s.NAME,
                        LongDescription = s.DESCRIPTION,
                        Category = s.CATEGORY.NAME,
                        Script = s.SCRIPT.NAME,
                        ClerkNumber = s.CLERK_NUMBER,
                        Address = s.CITY + ", " + s.STREET + " " + s.STREET_NO,
                        Location = new LocationModel
                        {
                            Lat = s.LOCATION.Latitude,
                            Lng = s.LOCATION.Longitude
                        },
                        Date = s.TIMESTAMP,
                        Status = s.STATUS.NAME,
                        StatusCode = s.STATUS.CODE,
                        Feedback = s.FEEDBACK,
                        FeedbackReason = s.FEEDBACK_REASON,
                        UserId = s.UserID,
                        History = (from h in s.STATUS_HISTORY
                                   orderby h.TIMESTAMP descending
                                   select new SignalInformationViewModel
                                   {
                                       TimestampFrom = h.MODIFIED_ON ?? DateTime.Now,
                                       TimestampTo = h.TIMESTAMP,
                                       Username = h.MODIFIED_BY,
                                       Reason = h.REASON,
                                       Change = h.STATUS.NAME
                                   }).ToList(),
                        Answers = (from a in s.CLERK_ANSWER
                                   where a.STATUS_ID == AnswerStatus.Аpproved
                                   orderby a.RegistrationDate descending
                                   select new ClerkAnswerModel
                                   {
                                       ID = a.ID,
                                       Annotation = a.Annotation,
                                       RegistrationDate = a.RegistrationDate,
                                       RegistrationNumber = a.RegistrationNumber,
                                       Creater = a.Organization + "-" + a.Employee,
                                       StartURL = a.StartURL,
                                       Status = a.ANSWER_STATUS.NAME,
                                       StatusChangeOn = a.StatusChangeOn,
                                       StatusChangeBy = a.StatusChangeBy,
                                       AttachedDocuments = a.CLERK_FILES.Count(),
                                       Documents = a.CLERK_FILES.Select(f => new Models.IDName()
                                       {
                                           Id = f.ID,
                                           Name = f.NAME
                                       }).ToList()
                                   }).ToList(),
                        Survey = (from survey_result in s.Surveys.OrderByDescending(i => i.StartDateTime).FirstOrDefault().Survey_Answer
                                  select new SurveyResult()
                                  {
                                      Answer = survey_result.Answer,
                                      Question = survey_result.Question
                                  }).ToList()
                    }).FirstOrDefault();

                var current_status = new SignalInformationViewModel
                {
                    TimestampFrom = dbSignal.MODIFIED_ON ?? DateTime.Now,
                    TimestampTo = null,
                    Username = dbSignal.MODIFIED_BY,
                    Reason = dbSignal.REASON,
                    Change = dbSignal.STATUS.NAME
                };
                signal.History.Insert(0, current_status);

                if (signal != null)
                {
                    var images = db.IMAGEs
                        .Where(p => p.SIGNAL_ID == id)
                        .ToList();

                    foreach (var image in images)
                    {
                        byte[] thumbnail;

                        if (image != null && image.DATA != null)
                        {
                            thumbnail = ImageUtils.ResizeImage(image.DATA, 100, 100, true, System.Web.Hosting.HostingEnvironment.MapPath("~"), image.CONTENT_TYPE);
                        }
                        else
                        {
                            var thumbnail_image = System.Drawing.Image.FromFile(System.Web.Hosting.HostingEnvironment.MapPath("~/Images/contentType/noImage.png"));
                            MemoryStream ms = new MemoryStream();
                            thumbnail_image.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);
                            thumbnail = ms.ToArray();
                        }

                        signal.Images.Add(new PictureDetailsModel
                        {
                            Id = image.ID,
                            Name = image.FILENAME,
                            ContentType = "image/jpeg",
                            Base64 = "data:image/jpeg;base64," + Convert.ToBase64String(thumbnail)
                        });
                    }
                    
                    if (!SystemSettings.Settings.ShowPublicAttachedDocuments)
                    {
                        // Ако отметката да показва публично прикачените файлове е изключена, то не се подават прикачени файлове
                        if (!(User.IsSuperUser() || userId == signal.UserId))
                        {
                            signal.Images = new List<PictureDetailsModel>();
                        }
                    }
                }

                return Request.CreateResponse(HttpStatusCode.OK, signal);
            }
            catch (Exception e)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, e.Message);
            }
        }

        private FeedbackPostModel PopulateFeedbackModel()
        {
            var model = new FeedbackPostModel();
            model.Id = int.Parse(HttpContext.Current.Request.Form["id"] ?? "0");
            model.Feedback = int.Parse(HttpContext.Current.Request.Form["feedback"] ?? "0");
            model.Reason = HttpContext.Current.Request.Form["reason"];

            return model;
        }

        private SignalPostModel PopulateSignalModel()
        {
            var model = new SignalPostModel();
            model.CategoryId = int.Parse(HttpContext.Current.Request.Form["categoryId"] ?? "0");
            model.ScriptId = int.Parse(HttpContext.Current.Request.Form["scriptId"] ?? "0");
            var surveyJson = HttpContext.Current.Request.Unvalidated.Form["surveyDataJson"];
            if (!string.IsNullOrWhiteSpace(surveyJson))
            {
                model.Survey = JsonConvert.DeserializeObject<SurveyModel>(surveyJson);
            }

            model.GeolocationAddress = HttpContext.Current.Request.Form["geolocationAddress"];

            var nearestSignalFormData = HttpContext.Current.Request.Form["nearestSignalId"];
            int nearestSignalOut;
            int? nearestSignalId =
                Int32.TryParse(nearestSignalFormData, out nearestSignalOut)
                ? Int32.Parse(nearestSignalFormData)
                : (int?)null;
            model.NearestSignalId = nearestSignalId;

            model.Location = new Location();
            model.Location.Longitude = HttpContext.Current.Request.Form["lng"];
            model.Location.Latitude = HttpContext.Current.Request.Form["lat"];

            model.ShortDescription = HttpContext.Current.Request.Form["shortDescription"];
            model.LongDescription = HttpContext.Current.Request.Form["longDescription"];

            model.IsNotificationAllowed = bool.Parse(HttpContext.Current.Request.Form["isNotificationAllowed"] ?? "false");

            model.Address = PopulateAddressModel();

            model.Files = new List<HttpPostedFile>();
            var files = HttpContext.Current.Request.Files;
            for (int i = 0; i < files.Count; i++)
            {
                model.Files.Add(files.Get(i));
            }

            return model;
        }

        private AddressModel PopulateAddressModel()
        {
            var address = new AddressModel();
            address.City = HttpContext.Current.Request.Form["city"];
            address.ResidentialArea = HttpContext.Current.Request.Form["residentialArea"];
            address.Street = HttpContext.Current.Request.Form["street"];
            address.StreetNumber = HttpContext.Current.Request.Form["streetNumber"];
            address.Neghbourhood = HttpContext.Current.Request.Form["neighbourhood"];
            //address.BuildingNumber = HttpContext.Current.Request.Form["buildingNumber"];
            address.Floor = HttpContext.Current.Request.Form["floor"];
            address.Appartment = HttpContext.Current.Request.Form["appartment"];

            return address;
        }

        private void AddFeedbackToDb(FeedbackPostModel model)
        {
            var signal = db.SIGNALs.FirstOrDefault(i => i.ID == model.Id);
            if (signal != null)
            {
                signal.FEEDBACK_REASON = model.Reason;
                signal.FEEDBACK = model.Feedback;
                db.SaveChanges();
            }
        }

        private void AddSignalToDb(SignalPostModel model)
        {
            var signal = new SIGNAL();
            // Сигналът идва през мобилно приложение
            signal.CHANNEL = 1;
            signal.TIMESTAMP = DateTime.Now;
            signal.STATUS = db.STATUS.Where(i => i.CODE == "New").FirstOrDefault();
            signal.CATEGORY_ID = model.CategoryId;
            signal.ASSOC_SIGNAL_ID = model.NearestSignalId;
            var script = db.SCRIPTs.Find(model.ScriptId);

            if (model.Survey != null)
            {
                var survey = new Survey
                {
                    Identifier = model.Survey.Identifier,
                    StartDateTime = DateTime.Now,
                    EndDateTime = DateTime.Now
                };

                if (!String.IsNullOrWhiteSpace(survey.Identifier)) 
                {
                    survey.Identifier = script.MARK + "." + survey.Identifier;
                }
                else
                {
                    survey.Identifier = script.MARK;
                }

                if (model.Survey.Answers != null)
                {
                    int index = 1;
                    foreach (var answer in model.Survey.Answers)
                    {
                        survey.Survey_Answer.Add(new Survey_Answer
                        {
                            Number = index++,
                            Question = answer.Question,
                            Answer = answer.Answer,
                            modifier = answer.Modifier
                        });
                    }
                }

                signal.Surveys.Add(survey);
                signal.HasSurvey = true;
            }
            else
            {
                signal.HasSurvey = false;
            }

            var userId = WebSecurity.GetUserId(User.Identity.Name);
            var user = db.UserProfiles.Find(userId);

            if (!User.IsExternal())
            {
                signal.UserID = userId;
            }

            if (HttpContext.Current.Request.UserAgent != null)
            {
                // Ограничаваме до първите 2000 знака
                signal.UserAgent = HttpContext.Current.Request.UserAgent.Substring(0, Math.Min(2000, HttpContext.Current.Request.UserAgent.Length));
            }
            string forwardedIP = HttpContext.Current.Request.Headers["X-Forwarded-For"] ?? HttpContext.Current.Request.UserHostAddress;
            if (forwardedIP != null)
            {
                var ipParts = forwardedIP.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                if (ipParts != null && ipParts.Length > 0)
                {
                    forwardedIP = ipParts[0].Trim().Substring(0, Math.Min(20, ipParts[0].Length));
                }
                else
                {
                    forwardedIP = "";
                }
            }
            else
            {
                forwardedIP = "";
            }
            signal.IP = forwardedIP;


            // Ако подаващия потребител е с роля External ("Външна система"), данните за подаващия ги взимаме от данните за сигнала
            if (!User.IsExternal())
            {
                signal.SUBMITTER.NAME = user.FullName;
                signal.SUBMITTER.PHONE = user.Phone;
                signal.SUBMITTER.EMAIL = user.Email;
            }
            else
            {
                signal.SUBMITTER.NAME = model.FullName;
                signal.SUBMITTER.PHONE = model.Phone;
                signal.SUBMITTER.EMAIL = model.Email;
            }

            signal.RELIABILITY_ID = script.RELIABILITY_ID;
            signal.FREQUENCY_ID = script.FREQUENCY_ID;
            signal.CRITICAL_ID = script.CRITICAL_ID;

            signal.LocationType = 0;

            signal.SCRIPT_ID = model.ScriptId;
            signal.LOCATION =
                DbGeography.PointFromText(String.Format("POINT({0} {1})",
                    model.Location.Longitude, model.Location.Latitude), 4326);
            Geography geo = new Geography();
            DISTRICT selectedDistrict = geo.Contains(String.Format("{1},{0}", model.Location.Longitude, model.Location.Latitude), "DISTRICT");
            if (selectedDistrict != null)
            {
                signal.DISTRICT_ID = selectedDistrict.ID;
            }

            signal.NAME = model.ShortDescription;
            signal.DESCRIPTION = model.LongDescription;
            signal.NOTIFICATION = !model.IsNotificationAllowed;
            signal.ADDRESS = model.GeolocationAddress;

            signal.CITY = model.Address.City;
            signal.RESIDENTIAL_DISTRICT = model.Address.ResidentialArea;
            signal.STREET = model.Address.Street;
            signal.STREET_NO = model.Address.StreetNumber;
            signal.NEIGHBOURHOOD = model.Address.Neghbourhood;
            signal.FLOOR = model.Address.Floor;
            signal.APARTMENT = model.Address.Appartment;
            signal.BUILDING_NO = model.Address.BuildingNumber;
            signal.ENTRANCE = model.Address.Entrance;

            foreach (var file in model.Files)
            {
                if (file != null && file.ContentLength > 0)
                {
                    IMAGE img = new IMAGE();
                    img.FILENAME = Path.GetFileName(file.FileName);
                    Match m = Regex.Match(file.FileName, @"([A-za-z0-9]*).(.*)\?id=(.+)&ext=(.+)");
                    if (m.Success)
                    {
                        // името на файла е от сорта на asset.JPG?id=2E8A281D-60B1-4745-BD19-2F45B66C550F&ext=JPG
                        if (m.Groups != null && m.Groups.Count == 5)
                        {
                            // би трябвало да стане asset.JPG
                            img.FILENAME = m.Groups[1].Value + "." + m.Groups[4].Value;
                        }
                    }

                    string extension = Path.GetExtension(img.FILENAME);
                    if (string.IsNullOrWhiteSpace(extension))
                    {
                        switch (file.ContentType)
                        {
                            case "image/jpeg":
                                img.FILENAME += ".jpeg";
                                break;
                            case "image/png":
                                img.FILENAME += ".png";
                                break;
                            case "application/pdf":
                                img.FILENAME += ".pdf";
                                break;
                            case "video/mp4":
                                img.FILENAME += ".mp4";
                                break;
                        }
                    }

                    MemoryStream target = new MemoryStream();
                    file.InputStream.CopyTo(target);
                    img.DATA = target.ToArray();

                    var resizedData = target.ToArray();
                    img.CONTENT_TYPE = file.ContentType;
                    if (img.CONTENT_TYPE == "image/jpeg")
                    {
                        resizedData = ImageUtils.Resize(target.ToArray(), 1024, 1024);
                        img.CONTENT_TYPE = "image/jpeg";
                    }
                    img.DATA = resizedData;

                    signal.IMAGEs.Add(img);
                }
            }

            signal.MODIFIED_ON = DateTime.Now;

            if (User != null && User.Identity.IsAuthenticated && !User.IsExternal())
            {
                signal.MODIFIED_BY = User.Identity.Name;
            }

            db.SIGNALs.Add(signal);
            db.SaveChanges();
        }
    }

    public class FeedbackPostModel
    {
        public int Id { get; set; }
        public int Feedback { get; set; }
        public string Reason { get; set; }
    }

    public class SignalPostModel
    {
        public int CategoryId { get; set; }
        public int ScriptId { get; set; }
        public string ShortDescription { get; set; }
        public string LongDescription { get; set; }
        public bool IsNotificationAllowed { get; set; }
        public string GeolocationAddress { get; set; }
        public int? NearestSignalId { get; set; }
        public SurveyModel Survey { get; set; }
        public Location Location { get; set; }
        public AddressModel Address { get; set; }
        public List<HttpPostedFile> Files { get; set; }
        // Данни за подателя
        public string FullName { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }  
    }

    public class Location
    {
        public string Longitude { get; set; }
        public string Latitude { get; set; }
    }

    public class AddressModel
    {
        public string City { get; set; }
        public string ResidentialArea { get; set; }
        public string Street { get; set; }
        public string StreetNumber { get; set; }
        public string Neghbourhood { get; set; }
        public string Floor { get; set; }
        public string Appartment { get; set; }
        public string BuildingNumber { get; set; }
        public string Entrance { get; set; }
    }

    public class SignalGetModel
    {
        public int Id { get; set; }
        public string ShortDescription { get; set; }
        public DateTime Timestamp { get; set; }
        public string Category { get; set; }
        public int StatusId { get; set; }
        public string StatusName { get; set; }
        public int Answers { get; set; }
        public int Images { get; set; }
        public LocationModel Location { get; set; }
    }

    public class SignalDetailsModel
    {
        public SignalDetailsModel()
        {
            Images = new List<PictureDetailsModel>();
            Survey = new List<SurveyResult>();
            Answers = new List<ClerkAnswerModel>();
            History = new List<SignalInformationViewModel>();
        }
        public int Id { get; set; }
        public string ShortDescription { get; set; }
        public string Category { get; set; }
        public string Script { get; set; }
        public string ClerkNumber { get; set; }
        public string LongDescription { get; set; }
        public string Address { get; set; }
        public LocationModel Location { get; set; }
        public DateTime Date { get; set; }
        public List<PictureDetailsModel> Images { get; set; }
        public string Status { get; set; }
        public string StatusCode { get; set; }
        public List<SignalInformationViewModel> History { get; set; }
        public List<ClerkAnswerModel> Answers { get; set; }
        public List<SurveyResult> Survey { get; set; }
        public string FeedbackReason { get; set; }
        public int? Feedback { get; set; }
        public int? UserId { get; set; }
    }

    public class PictureDetailsModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string ContentType { get; set; }
        public string Base64 { get; set; }
    }

    public class SurveyModel
    {
        public string Identifier { get; set; }
        public IEnumerable<SurveyAnswer> Answers { get; set; }
    }

    public class SurveyAnswer
    {
        public string Question { get; set; }
        public string Answer { get; set; }
        public string Modifier { get; set; }
    }

    public class SurveyResult
    {
        public string Question { get; set; }
        public string Answer { get; set; }
    }

    public class LocationModel
    {
        public double? Lng { get; set; }
        public double? Lat { get; set; }
    }
}
