using ITNS.ERP.Data;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Script.Serialization;

namespace ITNS.ERP.Web.Helpers
{
    public class ZohoSync
    {
        public ZohoSync() { }

        //public void SyncData(int CurrentCompanyId, int CurrentUserId)
        //{
        //    try
        //    {
        //        using (ERPContext _context = new ERPContext())
        //        {

        //            var contracts = Helpers.Zoho.ZohoCRM(1,1);

        //            Root contratosRoot = Newtonsoft.Json.JsonConvert.DeserializeObject<Root>(contracts);

        //            foreach (var contract in contratosRoot.data)
        //            {

        //                Contract newContract = new Contract();

        //                ContractVM contractVM = new ContractVM()
        //                {

        //                    NoContract = contract.Autonumber,
        //                    StartDate = DateTime.Parse(contract.Fecha_de_firma),
        //                    EndDate = contract.Vigencia != null ? DateTime.Parse((string)contract.Vigencia) : DateTime.Now, //DateTime.Parse((string)contract.Vigencia),// DateTime.Parse((string)contract.Vigencia), la api me regresa null,
        //                    CustomerId_FK = 693,//int.Parse(contract.Cliente.id), si el cliente no existe?
        //                    PreventiveVisits = 0,
        //                    CorrectVisits = 0,
        //                    TypeContractId_FK = 1,
        //                    //ContractStatusId_FK = contract.Estatus == "Información de Contrato Validada"?1:2,     //contractLine.Estatus,  la api me devuelve un string
        //                    Created = CurrentUserId,
        //                    Companyd_FK = CurrentCompanyId,
        //                    Created_DateTime = DateTime.Now

        //                };
        //                switch (contract.Estatus)
        //                {
        //                    case "Información de Contrato Validada":
        //                        contractVM.ContractStatusId_FK = 1;
        //                        break;
        //                    default:
        //                        contractVM.ContractStatusId_FK = 2;
        //                        break;
        //                }


        //                newContract.UpdateContract(contractVM, CurrentUserId, CurrentCompanyId, true);
        //                _context.Contract.Add(newContract);
        //                _context.Commit();

        //            }
        //        }
        //    }
        //    catch (Exception E)
        //    {

        //        Console.WriteLine(E);
        //    }
        //}



        public class Cliente
        {
            public string name { get; set; }
            public string id { get; set; }
        }

        public class Datum
        {
            public string Fecha_de_firma { get; set; }
            public object Vigencia { get; set; }
            public string Autonumber { get; set; }
            public string id { get; set; }
            public string Estatus { get; set; }
            public Cliente Cliente { get; set; }
        }

        public class Info
        {
            public int per_page { get; set; }
            public object next_page_token { get; set; }
            public int count { get; set; }
            public string sort_by { get; set; }
            public int page { get; set; }
            public object previous_page_token { get; set; }
            public object page_token_expiry { get; set; }
            public string sort_order { get; set; }
            public bool more_records { get; set; }
        }

        public class Root
        {
            public List<Datum> data { get; set; }
            public Info info { get; set; }
        }

    }
}