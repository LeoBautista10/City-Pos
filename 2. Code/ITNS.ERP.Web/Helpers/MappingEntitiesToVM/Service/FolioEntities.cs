using ITNS.ERP.Model;
using ITNS.ERP.Model.System.enums;
using ITNS.ERP.Model.System.enums.Services;
using ITNS.ERP.Web.ViewModels;
using System;
using System.Collections.Generic;

namespace ITNS.ERP.Web.Helpers.MappingEntitiesToVM
{
    public static class FolioEntities
    {
        public static void UpdateFolio(this Folios mi, FoliosVM vm,int? Folio, int UserId, int CompanyId, bool Create)
        {
           
            mi.Full_Name = vm.Full_Name;
            mi.Phone = vm.Phone;
            mi.Email = vm.Email;
            mi.ResponsibleDepartment =(ResponsibleDepartment)vm.ResponsibleDepartment;
            

            if (mi.ResponsibleDepartment != ResponsibleDepartment.Alcoholimetros)
            {
                mi.Full_NameCustomer = vm.Full_NameCustomer;
                mi.Contract_SeriesId_Fk = vm.ContractId; // se agrega la serie al folio
                mi.Comment = vm.Comment;
                mi.ChannelId_FK = vm.ChannelId.Value;
                mi.Type_ServiceId_FK = vm.TypeServiceId.Value;
                mi.Initial_Diagnostic = vm.InitialDiagnostic;
            }
            else
            {
                mi.Cat_CustomerId_FK = vm.CustomerId;
            }
     


            ICollection<Folios_Comments> Items = new List<Folios_Comments>();
            if (vm.Item != null)
            {
                foreach (var item in vm.Item)
                {
                    if (item.Id == null || vm.Id==null)
                    {
                        Folios_Comments _item = new Folios_Comments()
                        {
                            FolioId_FK = mi.Id,
                            Date = item.Date + item.Hours,
                            UserId_Fk = item.UserId,
                            Comment = item.Comment,
                            Created_User = UserId,
                            Created_Date = DateTime.Now
                        };
                        mi.Folio_Comments.Add(_item);
                    }
                  
                    
                }
            }


            ICollection<Folios_Comments> Items_Diagnostics = new List<Folios_Comments>();
            if (vm.ItemDiagnostic != null )
            {
                foreach (var item in vm.ItemDiagnostic)
                {
                    if (item.Id == null || vm.Id == null)
                    {
                        Folios_Diagnostics_Solution _item = new Folios_Diagnostics_Solution()
                        {
                            FolioId_FK =  mi.Id,
                            Date = item.Date + item.hours,
                            UserId_Fk = item.UserId_FK,
                            Diagnostic = item.Comment,
                            Created_User = UserId,
                            Created_Date = DateTime.Now
                        };
                        mi.Folios_Diagnostics_Solution.Add(_item);
                    }


                }
            }

            ICollection<Folios_SpareParts> Items_SpareParts = new List<Folios_SpareParts>();
            if (vm.LstSpareParts != null)
            {
                foreach (var item in vm.LstSpareParts)
                {
                    
                        Folios_SpareParts _item = new Folios_SpareParts()
                        {
                            FolioId_Fk = mi.Id,
                            SaleOrderId_FK=item.SO_Id.Value,
                            Created_User = UserId,
                            Created_Date = DateTime.Now
                        };
                        mi.Folios_SpareParts.Add(_item);
                    


                }
            }


            //ICollection<Folios_Questions_Answer> FQA = new List<Folios_Questions_Answer>();
            //if (vm.Lst_Answers != null)
            //{
            //    foreach (var item in vm.Lst_Answers)
            //    {
            //        Folios_Questions_Answer _answers = new Folios_Questions_Answer()
            //        {
            //            FolioId_FK = mi.Id,
            //            QuestionId_Fk = item.QuestionId_Fk.Value,
            //            Questions_String = item.Questions_String,
            //            Answer = (item.Level != null) ? (bool?)null : item.Answer,
            //            Level =  item.Level,

            //        };
            //        mi.Folio_Questions_Answer.Add(_answers);
            //    }
            //}



            if (Create)
            {

                Folios_Diagnostics_Solution _item = new Folios_Diagnostics_Solution()
                {
                    FolioId_FK =  mi.Id,
                    Date = DateTime.Now,
                    UserId_Fk = UserId,
                    Diagnostic = vm.InitialDiagnostic,
                    Created_User = UserId,
                    Created_Date = DateTime.Now
                };
                mi.Folio = Folio.Value;
                mi.Folios_Diagnostics_Solution.Add(_item);

                mi.Created_User = UserId;
                mi.Created_Date = DateTime.Now;
                mi.CompanyId_FK = CompanyId;
                mi.EstatusId_Fk = 1;
                mi.SubEstatusId_Fk = 1;

                if (vm.Lst_Breathalysers != null)
                {
                    var Folios_Breathalysers = new List<Folios_Breathalyser>();

                    vm.Lst_Breathalysers.ForEach(b => Folios_Breathalysers.Add(new Folios_Breathalyser()
                    {
                        FolioId_FK = mi.Id,
                        WarehouseLotItemId_FK = b.WarehouseLotItemId.Value,
                        Status = Create ?BreathalyzerStatus.Recibido : (BreathalyzerStatus)b.Status,
                        NoSerie = b.NoSerie,
                        Model = b.Model,
                        Comments=b.Comments,
                        DischargeDate = b.DischargeDate.Value,
                        ReleaseDate =null, //b.ReleaseDate,
                        Created_Date = DateTime.Now,
                        Created_User = UserId
                    }));

                    mi.Folios_Breathalyser = Folios_Breathalysers;
                }
            }
            else
            {
                mi.Modified_User = UserId;
                mi.Modified_Date = DateTime.Now;
            }

        }
    }
}