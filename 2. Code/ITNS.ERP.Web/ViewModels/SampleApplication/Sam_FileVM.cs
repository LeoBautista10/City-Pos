using ITNS.ERP.Model;

namespace ITNS.ERP.Web.ViewModels.SampleApplication
{
    public class Sam_FileVM
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Department { get; set; }

        public Sam_FileVM(SampleApplicationFile saf)
        {
            this.Id = saf.Id;
            this.Name = string.Format("{0}", saf.Name);
            this.Department = saf.Department;
        }

        public Sam_FileVM() { }
    }
}