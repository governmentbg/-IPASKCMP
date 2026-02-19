using Kontrax.InfoCenter.DAL;
using Kontrax.InfoCenter.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kontrax.InfoCenter.Services
{
    public class VaccinationService: BaseService
    {
        public int Add(VaccinationModel model)
        {
            model.StartDate = model.StartDate.Add(TimeSpan.Parse(model.Time));
            var vaccination = new VACCINATION()
            {
                AdditionalInformation = model.AdditionalInformation,
                EMPLOYEES = model.Employees,
                COMIRNATY = model.Comirnaty,
                Vaxzevrial = model.Vaxzevrial,
                Jansen = model.Jansen,
                Moderna = model.Moderna,
                COMPANY_NAME = model.CompanyName,
                CONTACT_NAME = model.ContactName,
                EIK = model.EIK,
                EMAIL = model.Email,
                FULL_NAME = model.FullName,
                HasAppropriatePremises = model.HasAppropriatePremises,
                HasComputer = model.HasComputer,
                HasFridge = model.HasFridge,
                HasPrinter = model.HasPrinter,
                PHONE = model.Phone,
                PremisesAddress = model.PremisesAddress,
                REPRESENTATIVE_TYPE = model.RepresentativeType,
                StartDate = model.StartDate,
                UserId = model.UserId,
                CreatedDate = DateTime.Now,
                Status = 1 // Нов
            };

            context.VACCINATIONs.Add(vaccination);

           Save();
            return vaccination.ID;
        }

        public VaccinationViewModel Get(int id)
        {
            return List().Where(i => i.Id == id).FirstOrDefault();
        }

        public int Send(int id, string description)
        {
            var vaccination = context.VACCINATIONs.FirstOrDefault(i => i.ID == id);
            if (vaccination != null)
            {
                // Изпращане към Акстър
                PETITION petition = new PETITION()
                {
                    NAME = "Заявление за ваксинация от " + vaccination.FULL_NAME,
                    UserID = vaccination.UserId,
                    DESCRIPTION = description,
                    SUBMITTER = new PETITION_SUBMITTER()
                    {
                        NAME = vaccination.FULL_NAME,
                        PHONE = vaccination.PHONE,
                        EMAIL = vaccination.EMAIL
                    },
                    CITY = "-",
                    NEIGHBOURHOOD = "-",
                    STREET = vaccination.PremisesAddress,
                    STREET_NO = "-",
                    TIMESTAMP = DateTime.Now,
                    PETITION_STATUS = context.PETITION_STATUS.Where(i => i.CODE == "New").FirstOrDefault(),
                    MODIFIED_ON = DateTime.Now,
                    CATEGORY_ID = context.CATEGORies.FirstOrDefault(i=>i.POSITION == "001").ID,
                    SCRIPT_ID = context.SCRIPTs.FirstOrDefault(i=>i.POSITION == "203").ID
                };
                context.PETITIONs.Add(petition);

                vaccination.Status = 2;
                vaccination.PetitionId = petition.ID;
                Save();
                return petition.ID;
            }
            else return -1;
        }

        public void Delete(int id)
        {
            var message = context.VACCINATIONs.FirstOrDefault(i => i.ID == id);
            if (message != null)
            {
                context.VACCINATIONs.Remove(message);
                Save();
            }
        }

        public IQueryable<VaccinationViewModel> List()
        {
            var messages =
                from m in context.VACCINATIONs
                select new VaccinationViewModel()
                {
                    Id = m.ID,
                    AdditionalInformation = m.AdditionalInformation,
                    Employees = m.EMPLOYEES,
                    Comirnaty = m.COMIRNATY,
                    Vaxzevrial = m.Vaxzevrial,
                    Jansen = m.Jansen,
                    Moderna = m.Moderna,
                    CompanyName = m.COMPANY_NAME,
                    ContactName = m.CONTACT_NAME,
                    EIK = m.EIK,
                    Email = m.EMAIL,
                    FullName = m.FULL_NAME,
                    HasAppropriatePremises = m.HasAppropriatePremises,
                    HasComputer = m.HasComputer,
                    HasFridge = m.HasFridge,
                    HasPrinter = m.HasPrinter,
                    Phone = m.PHONE,
                    PremisesAddress = m.PremisesAddress,
                    RepresentativeType = m.REPRESENTATIVE_TYPE,
                    StartDate = m.StartDate,
                    UserId = m.UserId,
                    CreatedDate = m.CreatedDate,
                    Status = m.Status,
                    PetitionId = m.PetitionId,
                    Petition = m.PETITION!= null ? m.PETITION.CLERK_NUMBER : ""
                };
            return messages;
        }

        public void Update(VaccinationModel model)
        {
            Save();
        }
    }
}
