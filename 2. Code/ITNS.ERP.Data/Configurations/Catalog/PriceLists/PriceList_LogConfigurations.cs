using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
   public class PriceList_LogConfigurations: EntityTypeConfiguration<PriceList_Log>
    {
        public PriceList_LogConfigurations()
    {
        this.ToTable("Tb_Cat_PriceListItemsLog");
        this.HasKey(m => m.Id);

       
            this.HasRequired(m => m.PriceList)
               .WithMany(m => m.PriceList_Log)
               .HasForeignKey(m => m.Cat_PriceListId_FK);

            this.HasRequired(m => m.Article)
                .WithMany(m => m.PriceList_Log)
                .HasForeignKey(m => m.Cat_ArticleId_FK);


            this.HasRequired(m => m.User)
            .WithMany(m => m.PriceList_Log)
            .HasForeignKey(m => m.Created_User);

            this.Property(a => a.OldPrice).IsRequired().HasPrecision(18, 6);
            this.Property(a => a.NewPrice).IsRequired().HasPrecision(18, 6);

            this.Property(u => u.Created_User).IsRequired();
        this.Property(u => u.Created_Date).IsRequired();
        this.Property(u => u.Modified_User).IsOptional();
        this.Property(u => u.Modified_Date).IsOptional();

    }
}
}
