using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
   public class PriceListConfigurations:EntityTypeConfiguration<PriceList>
    {
        public PriceListConfigurations()
        {
            this.ToTable("Tb_Cat_PriceList");
            this.HasKey(m => m.Id);

            this.HasIndex(m => new
            {
                m.Cat_CompanyId_FK,
                m.Folio
            }).IsUnique();

            this.HasRequired(m => m.Company)
                .WithMany(m => m.PriceList)
                .HasForeignKey(m => m.Cat_CompanyId_FK);

            this.HasOptional(m => m.PriceList_Parent)
                .WithMany(m => m.PriceList_Children)
                .HasForeignKey(m => m.ParentPriceListId_FK);

            this.Property(c => c.Folio).IsRequired();
            this.Property(c => c.Name).IsRequired().HasMaxLength(120);
            this.Property(u => u.Description).IsOptional().HasMaxLength(300);
            this.Property(c => c.DateStart).IsRequired();
            this.Property(c => c.DateEnd).IsRequired();
            this.Property(c => c.Version).IsRequired();
            this.Property(c => c.Active).IsRequired();
            this.Property(c => c.IsThisAPriceList).IsRequired();
            this.Property(c => c.POSMayoreo).IsRequired();

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }

    }
}
