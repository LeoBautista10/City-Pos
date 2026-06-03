using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace ITNS.ERP.Services.CatalogsServices
{
    public interface ICustomerServices
    {
        void CloseSales(DateTime DateEnd);
        void CloseSOUpdateCustomerCredit(DateTime DateEnd);
    }
   public class CustomerServices: ICustomerServices
    {
        private readonly IEntityBaseRepository<Customer> _CustomerRepository;
        private readonly IEntityBaseRepository<Sale> _SaleRepository;
        private readonly IEntityBaseRepository<SaleItem> _SaleItemRepository;
        protected readonly IUnitOfWork _unitOfWork;

        public CustomerServices(IEntityBaseRepository<Customer> CustomerRepository,
            IEntityBaseRepository<Sale> SaleRepository,
            IEntityBaseRepository<SaleItem> SaleItemRepository, IUnitOfWork unitOfWork) 
        {
            _CustomerRepository = CustomerRepository;
            _SaleRepository = SaleRepository;
            _SaleItemRepository = SaleItemRepository;
            _unitOfWork = unitOfWork;
        }


        public void CloseSales(DateTime DateEnd)
        {
            throw new NotImplementedException();
        }

        public void CloseSOUpdateCustomerCredit(DateTime DateEnd)
        {
            try
            {
                using (TransactionScope scope = new TransactionScope(TransactionScopeOption.RequiresNew, new TimeSpan(0, 5, 0)))
                {
                    //SaleItems con estado 4 y fecha anterior a hace 5 meses
                    var saleItems = _SaleItemRepository.FindBy(a => a.Sale.SA_StatusId_FK == 4 &&
                                                                 a.Sale.Created_Date < DateEnd &&
                                                                 a.Sale.Customer.CreditLimit)
                                                    .AsNoTracking()
                                                    .ToList();

                    // agupar por el cliente y sumar lo encointrado
                    var customerRebajas = saleItems
                        .GroupBy(x => x.Sale.Cat_CustomerId_FK)
                        .Select(group => new
                        {
                            CustomerId = group.Key,
                            TotalToDeduct = group.Sum(a => (a.Quantity - a.QuantityPickingList) * a.UnitPrice)
                        });


                    foreach (var rebaja in customerRebajas)
                    {
                        var customer = _CustomerRepository.GetSingle(a => a.Id == rebaja.CustomerId && a.CreditLimit);
                        if (customer == null)
                            continue;


                        customer.CreditUsed -= rebaja.TotalToDeduct;
                        if (customer.CreditUsed < 0)
                            customer.CreditUsed = 0;

                        _CustomerRepository.Edit(customer);

                    }

                    // se actualizan los pedidos

                    var SalesIdToUpdate = saleItems.Select(a => a.SA_SaleId_FK).Distinct();

                    var salesToUpdate = _SaleRepository.FindBy(a => SalesIdToUpdate.Contains(a.Id))
                                                       .ToList();


                    foreach (var sale in salesToUpdate)
                    {
                        sale.SA_StatusId_FK = 5;
                        _SaleRepository.Edit(sale);
                    }


                    _unitOfWork.Commit();
                    scope.Complete();
                }
                   
            }
            catch (Exception e)
            {
                _Utils._Utilities.AddLog2("Error cerrar ventas con picking parcial y actualizar creito usado");
                _Utils._Utilities.AddLog2(e.Message);
                _Utils._Utilities.AddLog2(e.InnerException?.Message);
            }

        }
    }
}
