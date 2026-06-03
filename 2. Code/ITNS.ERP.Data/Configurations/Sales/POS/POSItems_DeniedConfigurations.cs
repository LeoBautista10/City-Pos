using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
    public class POSItems_DeniedConfigurations : EntityTypeConfiguration<POSItems_Denied>
    {
        public POSItems_DeniedConfigurations()
        {
            this.ToTable("Tb_POSItems_Denied");
            this.HasKey(m => m.Id);

            this.HasOptional(a => a.Article)
                .WithMany(a => a.POSItems_Denied)
                .HasForeignKey(a => a.Cat_ItemId_FK);


            this.HasOptional(a => a.Customer)
               .WithMany(a => a.POSItems_Denied)
               .HasForeignKey(a => a.Cat_CustomerId_FK);

            this.HasOptional(a => a.Brand)
              .WithMany(a => a.POSItems_Denied)
              .HasForeignKey(a => a.Cat_BrandId_Fk);

            this.HasRequired(a => a.User)
              .WithMany(a => a.POSItems_Denied)
              .HasForeignKey(a => a.Created_User);

            this.HasRequired(a => a.Company)
              .WithMany(a => a.POSItems_Denied)
              .HasForeignKey(a => a.Cat_CompanyId_FK);

            this.HasRequired(a => a.Warehouse)
              .WithMany(a => a.POSItems_Denied)
              .HasForeignKey(a => a.Cat_WarehouseId_FK);

            this.HasOptional(a => a.Classification_1)
              .WithMany(a => a.POSItems_Denied)
              .HasForeignKey(a => a.Atributo_Cat_Classification1Id_FK);

            this.HasOptional(a => a.Classification_4)
              .WithMany(a => a.POSItems_Denied)
              .HasForeignKey(a => a.Model_Cat_Classification4Id_FK);

            this.HasOptional(a => a.SubGroup)
              .WithMany(a => a.POSItems_Denied)
              .HasForeignKey(a => a.Cat_SubGroupId_FK);

            this.HasOptional(a => a.ThirdGroup)
              .WithMany(a => a.POSItems_Denied)
              .HasForeignKey(a => a.Cat_ThirdGroupId_FK);


            this.Property(u => u.Code).IsOptional();
            this.Property(u => u.Name).IsOptional();
            this.Property(u => u.Observation).IsOptional();
            this.Property(u => u.Quantity).IsOptional();
            this.Property(u => u.Price).IsOptional();
            this.Property(u => u.ProductLine).IsOptional();
            this.Property(u => u.Category).IsOptional();
            this.Property(u => u.Model).IsOptional();
            this.Property(u => u.Description).IsOptional();



            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();

        }
    }
}
