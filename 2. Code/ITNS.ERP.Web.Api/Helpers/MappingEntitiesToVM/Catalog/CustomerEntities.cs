using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Api.Helpers.MappingEntitiesToVM.Catalog
{
    public static class CustomerEntities
    {
        public static void AddInternalCustomerWithCode(this Customer c, Company com, int UserId)
        {
            c.Cat_CompanyId_FK = com.Id;
            //c.Code = "-100";
            c.Name = com.Name;
            //c.RFC = com.RFC;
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

            c.InternalCustomerCompany = com.Id;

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

    }
}