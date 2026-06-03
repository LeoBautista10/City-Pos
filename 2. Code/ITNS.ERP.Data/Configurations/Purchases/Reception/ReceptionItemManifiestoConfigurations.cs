using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
    public class ReceptionItemManifiestoConfigurations : EntityTypeConfiguration<ReceptionItemManifiesto>
    {
        public ReceptionItemManifiestoConfigurations()
        {
            this.ToTable("Tb_RE_ReceptionItemManifiesto");
            this.HasKey(m => m.Id);

            this.HasRequired(a => a.ReceptionItem)
                .WithMany(a => a.ReceptionItemManifiesto)
                .HasForeignKey(a => a.RE_ReceptionItemId_FK);

            this.HasRequired(a => a.Article)
             .WithMany(a => a.ReceptionItemManifiesto)
             .HasForeignKey(a => a.CatArticle_ItemId_FK);

            this.Property(a => a.NumberPallet).IsRequired();
            this.Property(a => a.NumberBox).IsRequired();

            this.Property(a => a.GrossWeight).IsRequired().HasPrecision(18, 6);
            this.Property(a => a.NetWeight).IsRequired().HasPrecision(18, 6);
            this.Property(a => a.PalletWeight).IsRequired().HasPrecision(18, 6);
            this.Property(a => a.BoxAverangeWeight).IsRequired().HasPrecision(18, 6);


            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();

        }
    }
}
