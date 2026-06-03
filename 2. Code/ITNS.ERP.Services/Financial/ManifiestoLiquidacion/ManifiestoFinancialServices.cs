using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Financial
{
    public interface IManifiestoFinancialServices
    {
        void ReleaseValesFromInvoicesCancel();
        void ReleasePOFromSupplierInvoice();
        void ReleaseValeFromPurchaseCancel(int PurchaseId, int UserId);
        void ReleaseValeFromInvoiceCancel(int PurchaseId, int UserId);
        void ReleaseProviderInvoiceFromPicking(List<int> PickingIds);
        void ReleaseValeFromPicking(List<int> PickingIds, int UserId);
    }
    public class ManifiestoFinancialServices : IManifiestoFinancialServices
    {
        #region Properties
        
        private readonly IEntityBaseRepository<Model.CFDI_InvoiceItem> _InvoiceItemsRepository;
        private readonly IEntityBaseRepository<Model.Vales> _ValeRepository;
        private readonly IEntityBaseRepository<Model.Company> _CompanyRepository;
        private readonly IEntityBaseRepository<Model.PurchaseOrder> _PurchaseOrderRepository;
        private readonly IEntityBaseRepository<Model.PickingList> _PickingListRepository;
        private readonly IEntityBaseRepository<Model.PPInvoice> _ProviderInvoiceRepository;
        private readonly IEntityBaseRepository<Model.PPInvoicePIK> _ProvideInvoicePicRepository;
        protected readonly IUnitOfWork _unitOfWork;
        #endregion
        #region Constructor
        public ManifiestoFinancialServices(
            IEntityBaseRepository<Model.CFDI_InvoiceItem> InvoiceItemsRepository,
        IEntityBaseRepository<Model.Vales> ValeRepository,
        IEntityBaseRepository<Model.Company> CompanyRepository,
        IEntityBaseRepository<Model.PurchaseOrder> PurchaseOrderRepository,
        IEntityBaseRepository<Model.PickingList> PickingListRepository,
        IEntityBaseRepository<Model.PPInvoice> ProviderInvoiceRepository,
        IEntityBaseRepository<Model.PPInvoicePIK> ProvideInvoicePicRepository,
        IUnitOfWork unitOfWork
            )
        {
            
            _InvoiceItemsRepository = InvoiceItemsRepository;
            _ValeRepository = ValeRepository;
            _CompanyRepository = CompanyRepository;
            _PurchaseOrderRepository = PurchaseOrderRepository;
            _PickingListRepository = PickingListRepository;
            _ProviderInvoiceRepository = ProviderInvoiceRepository;
            _ProvideInvoicePicRepository = ProvideInvoicePicRepository;
            _unitOfWork = unitOfWork;
        }
        #endregion
        public void ReleasePOFromSupplierInvoice()
        {
            var CompanyIdsToProcess = _CompanyRepository.FindBy(a => a.Active && a.CompanySystemAlteration.IsManifiesto)
                                                       .Select(a => a.Id)
                                                       .ToList();

            DateTime DateStar = DateTime.Now.AddMonths(5);
            DateTime DateEnd = DateTime.Now.AddDays(1);

            var ValesToProcess = _ValeRepository.FindBy(a => 
            a.Created_Date>=DateStar && a.Created_Date<DateEnd &&
            CompanyIdsToProcess.Contains(a.Cat_CompanyId_FK) &&
                                                            a.PurchaseOrder.Sys_PurchaseStatusId_FK == 24).ToList();


            ReleaseVales(ValesToProcess, 1);

            //foreach (var item in ValesToProcess)
            //{
            //    item.PO_PurchaseOrderId_FK = null;
            //    item.Status = Model.System.enums.Vale.StatusVale.Unassigned;
            //    item.Modified_Date = DateTime.Now;
            //    item.Modified_User = 1;
            //}

            //_unitOfWork.Commit();


        }

        public void ReleaseValesFromInvoicesCancel()
        {
            var CompanyIdsToProcess = _CompanyRepository.FindBy(a => a.Active && a.CompanySystemAlteration.IsManifiesto)
                                                      .Select(a => a.Id)
                                                      .ToList();


            DateTime DateStar = DateTime.Now.AddMonths(5);
            DateTime DateEnd = DateTime.Now.AddDays(1);

            var ValesToProcess = _ValeRepository.FindBy(a => CompanyIdsToProcess.Contains(a.Cat_CompanyId_FK) &&
                                                             a.Created_Date >= DateStar && a.Created_Date < DateEnd &&
                                                           a.PickingList.PickingListItem
                                                             .Any(b => b.CFDI_InvoiceItem
                                                             .Any(c => c.Invoice.InvoiceStatusId_FK == 9)))
                .ToList();



            ReleaseVales(ValesToProcess, 1);
            //foreach(var item in ValesToProcess)
            //{
            //    item.PIC_PickingListId_FK = null;
            //    item.Status = Model.System.enums.Vale.StatusVale.Unassigned;
            //    item.Modified_Date = DateTime.Now;
            //    item.Modified_User = 1;
            //}

            //_unitOfWork.Commit();
        }
        public void ReleaseValeFromInvoiceCancel(int InvoiceId, int UserId)
        {

           var InvoiceToProcess= _InvoiceItemsRepository.GetSingle(a => a.InvoiceId_FK == InvoiceId && 
                                                                     a.Invoice.Company.CompanySystemAlteration.IsManifiesto &&
                                                                     a.PickingListItem.PickingList.Vales.Any());

            if (InvoiceToProcess==null)
                return;

            var ValesToProcess = InvoiceToProcess.PickingListItem.PickingList.Vales
                                                 .ToList();

           var PickingIds= ValesToProcess.Where(a=>a.PIC_PickingListId_FK!=null)
                                         .Select(a => a.PIC_PickingListId_FK.Value)
                                          .ToList();
            ReleaseProviderInvoiceFromPicking(PickingIds);

            ReleaseVales(ValesToProcess, UserId);
            //foreach(var item in ValesToProcess)
            //{
            //    item.PIC_PickingListId_FK = null;
            //    item.Status = Model.System.enums.Vale.StatusVale.Unassigned;
            //    item.Modified_Date = DateTime.Now;
            //    item.Modified_User = UserId;

            //}
            //_unitOfWork.Commit();



        }

        public void ReleaseValeFromPurchaseCancel(int PurchaseOrderId, int UserId)
        {

            var PurchaseToProcess = _PurchaseOrderRepository.GetSingle(a => a.Id == PurchaseOrderId &&
                                                                            a.Company.CompanySystemAlteration.IsManifiesto &&
                                                                            a.Sys_PurchaseStatusId_FK == 26 && 
                                                                            a.Vales.Any());

            if (PurchaseToProcess == null)
                return;
            
            var ValesToProcess = PurchaseToProcess.Vales.ToList();
            ReleaseVales(ValesToProcess, UserId);
            //foreach (var item in ValesToProcess)
            //{
            //    item.PO_PurchaseOrderId_FK = null;

            //    item.Status = Model.System.enums.Vale.StatusVale.Unassigned;
            //    item.Modified_Date = DateTime.Now;
            //    item.Modified_User = UserId;

            //}
            //_unitOfWork.Commit();



        }

        public void ReleaseProviderInvoiceFromPicking(List<int> PickingIds)
        {
           var PInvoicesData= _ProvideInvoicePicRepository.FindBy(a => PickingIds.Contains( a.PIK_PickingListId_FK)).ToList();

            if (PInvoicesData == null)
                return;

            _ProvideInvoicePicRepository.RemoveRange(PInvoicesData);
            _unitOfWork.Commit();
     
        }
        public void ReleaseValeFromPicking(List<int> PickingIds, int UserId)
        {
            var ValesToProcess = _PickingListRepository.FindBy(a => PickingIds.Contains(a.Id) &&
                                                                    a.Vales.Any())
                                                        .SelectMany(a => a.Vales)
                                                        .ToList();
            
            ReleaseVales(ValesToProcess, UserId);
            //foreach (var item in ValesToProcess)
            //{
            //    item.PIC_PickingListId_FK = null;
            //    item.Status = Model.System.enums.Vale.StatusVale.Unassigned;
            //    item.Modified_Date = DateTime.Now;
            //    item.Modified_User = UserId;

            //}
            //_unitOfWork.Commit();
        }

        private void ReleaseVales(List<Model.Vales> ValesToProcess, int UserId)
        {
            if (ValesToProcess==null || !ValesToProcess.Any())
                return;

            foreach (var item in ValesToProcess)
            {
                item.PIC_PickingListId_FK = null;
                item.PO_PurchaseOrderId_FK = null;

                if(item.Status!=Model.System.enums.Vale.StatusVale.Created)
                    item.Status = Model.System.enums.Vale.StatusVale.Unassigned;

                item.Modified_Date = DateTime.Now;
                item.Modified_User = UserId;

            }
            _unitOfWork.Commit();
        }
    }
}
