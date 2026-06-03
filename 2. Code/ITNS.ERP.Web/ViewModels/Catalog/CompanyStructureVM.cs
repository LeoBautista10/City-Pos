using ITNS.ERP.Model;

namespace ITNS.ERP.Web.ViewModels.Catalog
{
    public class CompanyStructureVM
    {
        public int CompanyStructureId { get; set; }
        public int LocationId { get; set; }
        public string Location { get; set; }
        public int DepartmentId { get; set; }
        public string Department { get; set; }
        public int UserId { get; set; }
        public string User { get; set; }
        public bool Active { get; set; }


        public CompanyStructureVM(CompanyStructure cs)
        {
            this.CompanyStructureId = cs.Id;
            this.LocationId = cs.Cat_LocationId_FK;
            this.Location = string.Format("{0} | {1}", cs.Location.Code, cs.Location.Name);
            this.DepartmentId = cs.Cat_DepartmentId_FK;
            this.Department = string.Format("{0} | {1}", cs.Department.Code, cs.Department.Name);
            this.UserId = cs.Admin_UserId_FK;
            this.User = cs.User.FullName;
            this.Active = cs.Active;
        }

        public CompanyStructureVM() { }
    }
}