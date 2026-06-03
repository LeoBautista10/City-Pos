using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ITNS.ERP.Data.Extensions
{
    public static class CompanyExtensions
    {
        public static bool CodeExists(this IEntityBaseRepository<Company> _CompanyRepository, string Code, int? Id)
        {
            bool CodeExists = false;

            CodeExists = _CompanyRepository.GetAll()
                .Any(a => a.Code == Code && (Id == null || a.Id != Id));

            return CodeExists;
        }
     

        public static string CompanyPrefix(this IEntityBaseRepository<Company> _company,int companyId , PrefixCompany Prefix)
        {
            var DataPrefixes= _company.GetSingle(a => a.Id == companyId);
            if (DataPrefixes == null)
                return "N/A";

            switch (Prefix)
            {
                case PrefixCompany.PrefixRequisition:
                    return DataPrefixes.CompanyStartFolio.PrefixRequisition;
                case PrefixCompany.PrefixQuotation:
                    return DataPrefixes.CompanyStartFolio.PrefixQuotation;
                case PrefixCompany.PrefixDirectQuotation:
                    return DataPrefixes.CompanyStartFolio.PrefixDirectQuotation;
                case PrefixCompany.PrefixPurchaseOrder:
                    return DataPrefixes.CompanyStartFolio.PrefixPurchaseOrder;
                case PrefixCompany.PrefixSale:
                    return DataPrefixes.CompanyStartFolio.PrefixSale;
                case PrefixCompany.PrefixPickingList:
                    return DataPrefixes.CompanyStartFolio.PrefixPickingList;
                case PrefixCompany.PrefixReception:
                    return DataPrefixes.CompanyStartFolio.PrefixReception;
                case PrefixCompany.PrefixInvoice:
                    return DataPrefixes.CompanyStartFolio.PrefixInvoice;
                case PrefixCompany.PrefixAdjust:
                    return DataPrefixes.CompanyStartFolio.PrefixAdjust;
                case PrefixCompany.PrefixBankTran:
                    return DataPrefixes.CompanyStartFolio.PrefixBankTran;
                case PrefixCompany.PrefixPlanning:
                    return DataPrefixes.CompanyStartFolio.PrefixPlanning;
                case PrefixCompany.PrefixReturnDocumentWarehouse:
                    return DataPrefixes.CompanyStartFolio.PrefixReturnDocumentWarehouse;
                case PrefixCompany.PrefixCreditNote:
                    return DataPrefixes.CompanyStartFolio.PrefixCreditNote;
                case PrefixCompany.PrefixDocumentWarehouse:
                    return DataPrefixes.CompanyStartFolio.PrefixDocumentWarehouse;
                case PrefixCompany.PrefixFinishedProduct:
                    return DataPrefixes.CompanyStartFolio.PrefixFinishedProduct;
                case PrefixCompany.PrefixConvertMP:
                    return DataPrefixes.CompanyStartFolio.PrefixConvertMP;
                case PrefixCompany.PrefixTransferWarehouse:
                    return DataPrefixes.CompanyStartFolio.PrefixTransferWarehouse;
                default:
                    return "N/A";
            }
        }


        public static void AddCustomerWithCode(this Customer c, Company com, int UserId)
        {
            c.Cat_CompanyId_FK = com.Id; 
            c.Name = c.RFC; 
            c.Cat_CityId_FK = com.Cat_CityId_FK;
            c.Street = com.Street;
            c.OutdoorNumber = com.OutdoorNumber;
            c.InteriorNumber = com.InteriorNumber;
            c.ReferenceStreet = com.ReferenceStreet;
            c.Colony = com.Colony;
            c.PostalCode = com.PostalCode.ToString();
            c.PhoneNumber = com.PhoneNumber;
            c.Active = false;
            c.Contact_Name = com.Name;
            c.Email = "xxx@xxx.xxx";
            c.Foreign = false;
            c.ReportES_IN = false;
            c.Suspended = false;
            c.SuspendedOVRequerid = false;
            c.Factoring = false;

            c.InternalCustomerCompany = null;

            ICollection<CustomerShipTo> NewShipTo = new List<CustomerShipTo>
            {
                new CustomerShipTo()
                {
                    Cat_CustomerId_FK = c.Id
                ,
                    Name = "Default"
                ,
                    Cat_CityId_FK = com.Cat_CityId_FK
                ,
                    Street = com.Street
                ,
                    OutdoorNumber = com.OutdoorNumber
                ,
                    InteriorNumber = com.InteriorNumber
                ,
                    ReferenceStreet = com.ReferenceStreet
                ,
                    Colony = com.Colony
                ,
                    PostalCode = com.PostalCode.ToString()
                ,
                    PhoneNumber = com.PhoneNumber
                ,
                    Active = com.Active
                ,
                    CodeImmex = ""
                ,
                    TAxId = ""
                ,
                    Created_User = UserId
                ,
                    Created_Date = DateTime.Now
                }
            };

            c.CustomerShipTo = NewShipTo;


            c.Created_User = UserId;
            c.Created_Date = DateTime.Now;
        }

        public enum PrefixCompany
        {
            PrefixRequisition = 1,
            PrefixQuotation = 2,
            PrefixDirectQuotation = 3,
            PrefixPurchaseOrder = 4,
            PrefixSale = 5,
            PrefixPickingList = 6,
            PrefixReception = 7,
            PrefixInvoice = 8,
            PrefixAdjust = 9,
            PrefixBankTran = 10,
            PrefixPlanning = 11,
            PrefixDocumentWarehouse=12,
            PrefixCreditNote=13,
            PrefixReturnDocumentWarehouse=14,
            PrefixFinishedProduct=15,
            PrefixConvertMP=16,
            PrefixTransferWarehouse = 17
        }
    }
}
