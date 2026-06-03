using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
    public class UserInChargeConfigurations: EntityTypeConfiguration<UserInCharge>
    {
        public UserInChargeConfigurations()
        {
            this.ToTable("Tb_Admin_User_UserInCharge");
            this.HasKey(m => m.Id);

            this.HasRequired(s => s.UserChild)
                .WithMany(c => c.UserInCharge_Child)
                .HasForeignKey(s => s.UserChildId_Fk);

            this.HasRequired(s => s.UserParent)
                .WithMany(c => c.UserInCharge_Parent)
                .HasForeignKey(s => s.UserParentId_FK);


            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired(); ;
            this.Property(u => u.Modified_Date).IsOptional();
            this.Property(u => u.Modified_User).IsOptional();
        }
    }
}
