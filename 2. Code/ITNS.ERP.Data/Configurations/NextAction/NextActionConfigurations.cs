using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class NextActionConfigurations : EntityTypeConfiguration<NextAction>
    {
        public NextActionConfigurations()
        {
            this.ToTable("Tb_NA_NextAction");
            this.HasKey(m => m.Id); 

            this.HasRequired(m => m.User)
                .WithMany(m => m.NextAction)
                .HasForeignKey(m => m.Assigned_UserID);

            this.HasOptional(m => m.PurchaseOrder)
                .WithMany(m => m.NextAction)
                .HasForeignKey(m => m.PurchaseOrderId);

            this.Property(u => u.Completed).IsRequired();
            this.Property(u => u.RequeridDate).IsRequired();
            this.Property(a => a.CompletedDate).IsOptional(); 
            this.Property(a => a.Description).IsOptional(); 


            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
