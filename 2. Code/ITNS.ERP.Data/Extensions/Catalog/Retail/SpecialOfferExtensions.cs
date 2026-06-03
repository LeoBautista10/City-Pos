using ITNS.ERP.Data.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Extensions.Catalog.Retail
{
    public static class SpecialOfferExtensions
    {
        public static IQueryable<Model.SpecialOffer> GetSpecialOffers(
        this IEntityBaseRepository<Model.SpecialOffer> _SpecialOffersRepository
            , bool? Active

        ){
            return _SpecialOffersRepository.FindBy(a => (Active == null || a.Active == Active));
        }
    }
}
