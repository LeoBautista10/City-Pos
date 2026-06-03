using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.POSServices
{
    public interface ISpecialOfferService
    {
        void EndExpiredPromotions();
    }
    public class SpecialOfferService : ISpecialOfferService
    {
        #region Properties
        private readonly IEntityBaseRepository<SpecialOffer> _SpecialOfferRepository;
        protected readonly IUnitOfWork _unitOfWork;
        #endregion
        #region Contructor
        public SpecialOfferService(
            IEntityBaseRepository<SpecialOffer> SpecialOfferRepository, IUnitOfWork unitOfWork)
        {
            _SpecialOfferRepository = SpecialOfferRepository;
            _unitOfWork = unitOfWork;
        }
        #endregion
        public void EndExpiredPromotions()
        {
           var OffersToEnd= _SpecialOfferRepository.FindBy(a => a.DateEnd< DbFunctions.AddDays( DateTime.Now,1) && 
                                                                a.Active)
                                                  .ToList();

            foreach(var OfferData in OffersToEnd)
            {
                OfferData.Active = false;
                OfferData.Modified_User = 1;//admin
                OfferData.Modified_Date = DateTime.Now;
                _SpecialOfferRepository.Edit(OfferData);
            }
            _unitOfWork.Commit();
            
            
        }
    }
}
