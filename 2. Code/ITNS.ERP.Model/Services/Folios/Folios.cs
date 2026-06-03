using ITNS.ERP.Model.System.enums;
using System;
using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class Folios : CommonTableTrackingWithId
    {
        public Folios()
        {
            this.Folio_File = new HashSet<Folios_File>();
            this.Folio_Comments = new HashSet<Folios_Comments>();
            this.AssignedTechnicians = new HashSet<AssignedTechnicians>();
            this.Appoiment_Folios = new HashSet<Appoiment_Folios>();
            this.Folios_Log = new HashSet<Folios_Log>();
            this.Folios_Diagnostics_Solution = new HashSet<Folios_Diagnostics_Solution>();
            this.Folios_File_Support = new HashSet<Folios_File_Support>();
            this.Folio_Questions_Answer = new HashSet<Folios_Questions_Answer>();
            this.Folios_Breathalyser = new HashSet<Folios_Breathalyser>();
            this.PettyCashRequestsFolios = new HashSet<PettyCashRequestsFolios>();
            this.Folios_SpareParts = new HashSet<Folios_SpareParts>();

        }

        public string Full_Name { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public ResponsibleDepartment ResponsibleDepartment { get; set; }
        public int? Cat_CustomerId_FK { get; set; }

        public string Full_NameCustomer { get; set; }
        //public int? ContractId_FK { get; set; }
        public int? Contract_SeriesId_Fk { get; set; }
        public string Comment { get; set; }
        public int? ChannelId_FK { get; set; }
        public int? Type_ServiceId_FK { get; set; }
        public string Initial_Diagnostic { get; set; }
        public int CompanyId_FK { get; set; }
        public int? EstatusId_Fk { get; set; }
        public int Folio { get; set; }
        public int? SubEstatusId_Fk { get; set; }

        public virtual FoliosStatus Estatus { get; set; }
        public virtual FoliosSubStatus SubEstatus { get; set; }
        public virtual Company Company { get; set; }
        //public virtual Contract Contract { get; set; }
        public virtual Contract_Series Contract_Series { get; set; }
        public virtual Channel Channel { get; set; }
        public virtual TypeServices TypeService { get; set; }
        public virtual Customer Customer { get; set; }
        public virtual User User { get; set; }

        public virtual ICollection<Folios_File> Folio_File { get; set; }
        public virtual ICollection<Folios_Comments> Folio_Comments { get; set; }
        public virtual ICollection<AssignedTechnicians> AssignedTechnicians { get; set; }
        public virtual ICollection<Appoiment_Folios> Appoiment_Folios { get; set; }
        public virtual ICollection<Folios_Log> Folios_Log { get; set; }
        public virtual ICollection<Folios_Diagnostics_Solution> Folios_Diagnostics_Solution { get; set; }
        public virtual ICollection<Folios_File_Support> Folios_File_Support { get; set; }
        public virtual ICollection<Folios_Questions_Answer> Folio_Questions_Answer { get; set; }
        public virtual ICollection<Folios_Breathalyser> Folios_Breathalyser { get; set; }
        public virtual ICollection<PettyCashRequestsFolios> PettyCashRequestsFolios { get; set; }
        public virtual ICollection<TravelExpensesTickets> TravelExpensesTickets { get; set; }
        public virtual ICollection<Folios_SpareParts> Folios_SpareParts { get; set; }
    }
}
