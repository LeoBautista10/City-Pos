using ITNS.ERP.Model.Catalog.Credit;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations.Catalog.Credit
{
    class Cre_WorkFlow_TypeEventConfiguration : EntityTypeConfiguration<Cre_WorkFlow_TypeEvent>
    {
        public Cre_WorkFlow_TypeEventConfiguration()
        {
            this.ToTable("Tb_Cre_WorkFlow_TypeEvent");
            this.HasKey(m => m.Id);
            this.HasIndex(m => new
            {
                m.Cat_CompanyId_FK
              ,
                m.Code
            }).IsUnique();

            this.HasRequired(a => a.Company)
            .WithMany(a => a.Cre_WorkFlowTypeEvent)
            .HasForeignKey(a => a.Cat_CompanyId_FK);

            this.HasRequired(a => a.Cre_WorkFlowType)
                .WithMany(a => a.Cre_WorkFlowTypeEvent)
                .HasForeignKey(a => a.Cre_CreWorkFlowTypeId_FK);

            this.Property(u => u.Code).IsRequired().HasMaxLength(20);
            this.Property(u => u.Name).IsRequired().HasMaxLength(300);
            this.Property(u => u.Description).IsOptional().HasMaxLength(300);
            this.Property(u => u.Active).IsRequired();


            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }

    }
}
