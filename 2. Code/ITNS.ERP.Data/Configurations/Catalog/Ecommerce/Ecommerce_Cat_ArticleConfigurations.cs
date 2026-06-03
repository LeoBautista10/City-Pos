using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
    public class Ecommerce_Cat_ArticleConfigurations : EntityTypeConfiguration<Ecommerce_Cat_Article>
    {
        public Ecommerce_Cat_ArticleConfigurations()
        {
            this.ToTable("Tb_Ecommerce_Cat_Article");
            this.HasKey(m => m.Id);
            this.HasIndex(m => new
            {
                m.Cat_CompanyId_FK
                ,
                m.Code
            }).IsUnique();

            this.HasRequired(a => a.Company)
                .WithMany(a => a.Ecommerce_Cat_Article)
                .HasForeignKey(a => a.Cat_CompanyId_FK);

            this.HasRequired(a => a.Ecommerce_Cat_SubGroup)
                .WithMany(a => a.Ecommerce_Cat_Article)
                .HasForeignKey(a => a.Ecommerce_Cat_SubGroupId_FK);

            this.HasOptional(a => a.Ecommerce_Cat_ThirdGroup)
                .WithMany(a => a.Ecommerce_Cat_Article)
                .HasForeignKey(a => a.Ecommerce_Cat_ThirdGroupId_FK);

            this.HasOptional(a => a.Ecommerce_Classification_1)
                 .WithMany(a => a.Ecommerce_Cat_Article)
                 .HasForeignKey(a => a.Ecommerce_Cat_Classification_1Id_FK);

            this.HasOptional(a => a.Ecommerce_Classification_2)
               .WithMany(a => a.Ecommerce_Cat_Article)
               .HasForeignKey(a => a.Ecommerce_Cat_Classification_2Id_FK);

            this.HasOptional(a => a.Ecommerce_Classification_3)
               .WithMany(a => a.Ecommerce_Cat_Article)
               .HasForeignKey(a => a.Ecommerce_Cat_Classification_3Id_FK);

            this.HasOptional(a => a.Ecommerce_Classification_4)
               .WithMany(a => a.Ecommerce_Cat_Article)
               .HasForeignKey(a => a.Ecommerce_Cat_Classification_4Id_FK);

            this.HasOptional(a => a.Ecommerce_Classification_5)
               .WithMany(a => a.Ecommerce_Cat_Article)
               .HasForeignKey(a => a.Ecommerce_Cat_Classification_5Id_FK);

            this.HasOptional(a => a.Ecommerce_Classification_6)
               .WithMany(a => a.Ecommerce_Cat_Article)
               .HasForeignKey(a => a.Ecommerce_Cat_Classification_6Id_FK);

            this.HasOptional(a => a.Ecommerce_Classification_7)
               .WithMany(a => a.Ecommerce_Cat_Article)
               .HasForeignKey(a => a.Ecommerce_Cat_Classification_7Id_FK);

            this.HasOptional(a => a.Ecommerce_Classification_8)
               .WithMany(a => a.Ecommerce_Cat_Article)
               .HasForeignKey(a => a.Ecommerce_Cat_Classification_8Id_FK);

            this.HasOptional(a => a.Ecommerce_Classification_9)
               .WithMany(a => a.Ecommerce_Cat_Article)
               .HasForeignKey(a => a.Ecommerce_Cat_Classification_9Id_FK);

            this.HasOptional(a => a.Ecommerce_Classification_10)
               .WithMany(a => a.Ecommerce_Cat_Article)
               .HasForeignKey(a => a.Ecommerce_Cat_Classification_10Id_FK);

            this.HasOptional(a => a.Ecommerce_Classification_11)
               .WithMany(a => a.Ecommerce_Cat_Article)
               .HasForeignKey(a => a.Ecommerce_Cat_Classification_11Id_FK);

            this.HasOptional(a => a.Ecommerce_Classification_12)
               .WithMany(a => a.Ecommerce_Cat_Article)
               .HasForeignKey(a => a.Ecommerce_Cat_Classification_12Id_FK);

            this.HasOptional(a => a.Ecommerce_Classification_13)
               .WithMany(a => a.Ecommerce_Cat_Article)
               .HasForeignKey(a => a.Ecommerce_Cat_Classification_13Id_FK);

            this.HasOptional(a => a.Ecommerce_Classification_14)
               .WithMany(a => a.Ecommerce_Cat_Article)
               .HasForeignKey(a => a.Ecommerce_Cat_Classification_14Id_FK);

            this.HasOptional(a => a.Ecommerce_Classification_15)
               .WithMany(a => a.Ecommerce_Cat_Article)
               .HasForeignKey(a => a.Ecommerce_Cat_Classification_15Id_FK);



            this.HasRequired(e => e.Article)
                .WithMany()
                .HasForeignKey(e => e.Cat_ArticleOriginalId_FK)
                .WillCascadeOnDelete(false);


            this.Property(u => u.Code).IsRequired().HasMaxLength(50);
            this.Property(u => u.Name).IsRequired().HasMaxLength(300);
            this.Property(u => u.NameUS).IsOptional().HasMaxLength(300);
            this.Property(u => u.Description).IsOptional().HasMaxLength(1500);
            this.Property(u => u.DescriptionUS).IsOptional().HasMaxLength(1500);

            this.Property(U => U.Existence).IsOptional().HasPrecision(18, 6);
            this.Property(u => u.Active).IsRequired();



            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
