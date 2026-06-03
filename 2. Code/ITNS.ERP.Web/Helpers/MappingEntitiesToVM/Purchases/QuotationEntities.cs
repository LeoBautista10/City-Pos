using ITNS.ERP.Model;
using ITNS.ERP.Web.ViewModels.Purchases.Quotations;
using System;
using System.Collections.Generic;

namespace ITNS.ERP.Web.Helpers.MappingEntitiesToVM
{
    public static class QuotationEntities
    {
        public static void AddQuotation(this Quotation q, QuotationVM vm, int Folio, int CompanyId, int UserId)
        {
            q.Cat_CompanyId_FK = CompanyId;
            q.Folio = Folio;
            q.Name = vm.Name;
            q.Sys_PurchaseStatusId_FK = 10;
            q.Cat_GroupId_FK = vm.GroupId.Value;
            q.Cat_CurrencyId_FK = vm.CurrencyId.Value;
            q.ExpirationDate = vm.ExpirationDate.Value;
            q.Observations = vm.Observations;
            q.Direct = false;

            if (vm.ProvidersIds != null)
            {
                ICollection<QuotationProvider> QP = new List<QuotationProvider>();
                foreach (var item in vm.ProvidersIds)
                {
                    QP.Add(new QuotationProvider()
                    {
                        Qtn_QuotationId_FK = q.Id
                        ,Cat_ProviderId_FK = item
                        ,Created_User = UserId
                        ,Created_Date = DateTime.Now
                    });
                }

                q.QuotationProvider = QP;
            }

            q.Created_User = UserId;
            q.Created_Date = DateTime.Now;
        }

        public static void AddDirectQuotation(this Quotation q, DirectQuotationVM vm, int Folio, bool Direct, int CompanyId, int UserId)
        {
            q.Cat_CompanyId_FK = CompanyId;
            q.Folio = Folio;
            q.Name = "";
            q.Sys_PurchaseStatusId_FK = 12;
            q.Cat_GroupId_FK = vm.GroupId.Value;
            q.Cat_CurrencyId_FK = vm.CurrencyId.Value;
            q.ExpirationDate = DateTime.Now;
            q.Observations = "";
            q.Direct = Direct;

            ICollection<QuotationProvider> QP = new List<QuotationProvider>
            {
                new QuotationProvider()
                {
                    Qtn_QuotationId_FK = q.Id
                    ,Cat_ProviderId_FK = vm.ProviderId.Value
                    ,Created_User = UserId
                    ,Created_Date = DateTime.Now
                }
            };

            q.QuotationProvider = QP;

            q.Created_User = UserId;
            q.Created_Date = DateTime.Now;
        }

        public static void AddFile(this QuotationFile qf, int QuotationId, string FileName, int UserId)
        {
            qf.Qtn_QuotationId_FK = QuotationId;
            qf.Name = FileName;

            qf.Created_User = UserId;
            qf.Created_Date = DateTime.Now;
        }
    }
}