using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Invoices
{
    public interface ItestService
    {
         void HolaMundo();
    }
    public class testService : ItestService
    {
        private readonly IUnitOfWork _unitOfWork;
        public readonly IEntityBaseRepository<Company> _CompanyRepository;
     

        public testService(
          IEntityBaseRepository<Model.Company> CompanyRepository
          , IUnitOfWork unitOfWork
          )
        {
            _CompanyRepository = CompanyRepository;
            _unitOfWork = unitOfWork;
            
        }

       


        public void HolaMundo()
        {
            Console.WriteLine("Hooli");
            
        }
    }
}
