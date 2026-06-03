
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;
using System.Runtime.CompilerServices;

namespace ITNS.ERP.Data.Configurations
{
    public class ArticleConfigurations : EntityTypeConfiguration<Article>
    {
        public ArticleConfigurations()
        {
            this.ToTable("Tb_Cat_Article");
            this.HasKey(m => m.Id);
            this.HasIndex(m => new
            {
                m.Cat_CompanyId_FK
                ,m.Code
            }).IsUnique();

            this.HasRequired(a => a.Company)
                .WithMany(a => a.Article)
                .HasForeignKey(a => a.Cat_CompanyId_FK);

            this.HasRequired(a => a.UnitOfMeasure)
                .WithMany(a => a.Article)
                .HasForeignKey(a => a.Cat_UnitOfMeasureId_FK);

            this.HasRequired(a => a.Type)
                .WithMany(a => a.Article)
                .HasForeignKey(a => a.Cat_TypeId_FK);

            this.HasRequired(a => a.Class)
                .WithMany(a => a.Article)
                .HasForeignKey(a => a.Cat_ClassId_FK);

            this.HasRequired(a => a.SubGroup)
                .WithMany(a => a.Article)
                .HasForeignKey(a => a.Cat_SubgroupId_FK);
             
            this.HasOptional(a => a.ThirdGroup)
                .WithMany(a => a.Article)
                .HasForeignKey(a => a.Cat_ThirdGroupId_FK);

            this.HasOptional(a => a.Account)
                .WithMany(a => a.Article)
                .HasForeignKey(a => a.Cat_AccountId_FK);

            this.HasOptional(a => a.SAT_CustomsUnitMeasurement)
                 .WithMany(a => a.Article)
                 .HasForeignKey(a => a.SAT_CustomsUnitOfMeasureId_FK);


            this.HasOptional(a => a.Cat_Brand)
                .WithMany(a => a.Article)
                .HasForeignKey(a => a.Cat_BrandId_FK);

            this.HasOptional(a => a.ItemTypeTaxes)
                .WithMany(a => a.Article)
                .HasForeignKey(a => a.Sys_TypeTaxeId_FK);
             
            this.HasOptional(a => a.Classification_1)
                 .WithMany(a => a.Article)
                 .HasForeignKey(a => a.Cat_Classification_1Id_FK);

            this.HasOptional(a => a.Classification_2)
                 .WithMany(a => a.Article)
                 .HasForeignKey(a => a.Cat_Classification_2Id_FK);

            this.HasOptional(a => a.Classification_3)
                 .WithMany(a => a.Article)
                 .HasForeignKey(a => a.Cat_Classification_3Id_FK);

            this.HasOptional(a => a.Classification_4)
                 .WithMany(a => a.Article)
                 .HasForeignKey(a => a.Cat_Classification_4Id_FK);

            this.HasOptional(a => a.Classification_5)
                 .WithMany(a => a.Article)
                 .HasForeignKey(a => a.Cat_Classification_5Id_FK);

            this.HasOptional(a => a.Classification_6)
                 .WithMany(a => a.Article)
                 .HasForeignKey(a => a.Cat_Classification_6Id_FK);

            this.HasOptional(a => a.Classification_7)
                 .WithMany(a => a.Article)
                 .HasForeignKey(a => a.Cat_Classification_7Id_FK);

            this.HasOptional(a => a.Classification_8)
                 .WithMany(a => a.Article)
                 .HasForeignKey(a => a.Cat_Classification_8Id_FK);

            this.HasOptional(a => a.Classification_9)
                 .WithMany(a => a.Article)
                 .HasForeignKey(a => a.Cat_Classification_9Id_FK);


            this.HasOptional(a => a.Classification_10)
                 .WithMany(a => a.Article)
                 .HasForeignKey(a => a.Cat_Classification_10Id_FK);

            this.HasOptional(a => a.Classification_11)
                 .WithMany(a => a.Article)
                 .HasForeignKey(a => a.Cat_Classification_11Id_FK);

            this.HasOptional(a => a.Classification_12)
                 .WithMany(a => a.Article)
                 .HasForeignKey(a => a.Cat_Classification_12Id_FK);

            this.HasOptional(a => a.Classification_13)
                 .WithMany(a => a.Article)
                 .HasForeignKey(a => a.Cat_Classification_13Id_FK);

            this.HasOptional(a => a.Classification_14)
                 .WithMany(a => a.Article)
                 .HasForeignKey(a => a.Cat_Classification_14Id_FK);

            this.HasOptional(a => a.Classification_15)
                 .WithMany(a => a.Article)
                 .HasForeignKey(a => a.Cat_Classification_15Id_FK);

            this.HasOptional(a => a.TypeCount)
                 .WithMany(a => a.Article)
                 .HasForeignKey(a => a.Sys_TypeCount_Id_FK);

            this.HasOptional(a => a.SAT_CPorte_MaterialPeligroso)
                 .WithMany(a => a.Article)
                 .HasForeignKey(a => a.Sys_SAT_CPorte_HazardousMaterialId_FK);

            this.HasOptional(a => a.SAT_CPorte_TipoEmbalaje)
                 .WithMany(a => a.Article)
                 .HasForeignKey(a => a.Sys_SAT_CPorte_PackagingTypeId_FK);

            this.HasOptional(a => a.CreArticulo)
                 .WithMany(a => a.Article)
                 .HasForeignKey(a => a.Cat_CreArticuloId_Fk);

            this.Property(u => u.Code).IsRequired().HasMaxLength(50);
            this.Property(u => u.Name).IsRequired().HasMaxLength(300);
            this.Property(u => u.NameUS).IsOptional().HasMaxLength(300);
            this.Property(u => u.Description).IsOptional().HasMaxLength(300);
            this.Property(u => u.DescriptionUS).IsOptional().HasMaxLength(300);
            this.Property(u => u.AverageCost).IsRequired().HasPrecision(18, 6);
            this.Property(u => u.OCCost).IsRequired().HasPrecision(18, 6);
            this.Property(u => u.Active).IsRequired();

            this.Property(u => u.Expire).IsRequired();
            this.Property(u => u.Serialized).IsRequired();
            this.Property(u => u.Inventory).IsRequired();
            this.Property(u => u.IsAsset).IsRequired();
            this.Property(u => u.Gift).IsRequired();

            this.Property(u => u.LotProvider).IsRequired();
            this.Property(u => u.Packaging).IsRequired();

            this.Property(u => u.SAT_ProdServ_Key).IsRequired().HasMaxLength(120);
            this.Property(u => u.SAT_ProdServ_KeyDescription).IsRequired().HasMaxLength(300);
            this.Property(u => u.TariffFraction).IsOptional().HasMaxLength(60);
            this.Property(u => u.Brand).IsOptional().HasMaxLength(35);
            this.Property(U => U.StandardMeasurement).IsOptional().HasPrecision(18, 8);


            this.Property(U => U.ArtForBox).IsOptional();
            this.Property(U => U.Volume).IsOptional().HasPrecision(18, 8);
            this.Property(U => U.Weight).IsOptional().HasPrecision(18, 8);
            this.Property(u => u.ConditionWarehouse).IsOptional().HasMaxLength(500); 

            this.Property(a => a.NumberDays).IsOptional();

            this.Property(u => u.SafetyStock).IsRequired();
            this.Property(U => U.SafetyStock_Value).IsOptional().HasPrecision(18, 6);
            this.Property(u => u.UPC).IsOptional().HasMaxLength(256);

            this.Property(u => u.HazardousMaterial).IsOptional();
            this.Property(a => a.ExpirationDays).IsOptional();
            this.Property(a => a.StandarLabels).IsOptional();

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
