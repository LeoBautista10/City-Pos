namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Logisic_NationalTerrestre : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_LO_Logistic", "National_Terr", c => c.Boolean());
            AddColumn("dbo.Tb_LO_Logistic", "Cat_ProviderId_FK", c => c.Int());
            AddColumn("dbo.Tb_LO_Logistic", "Destiny", c => c.String());
            AddColumn("dbo.Tb_LO_Logistic", "Cost", c => c.Decimal(precision: 18, scale: 2));
            CreateIndex("dbo.Tb_LO_Logistic", "Cat_ProviderId_FK");
            AddForeignKey("dbo.Tb_LO_Logistic", "Cat_ProviderId_FK", "dbo.Tb_Cat_Provider", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_LO_Logistic", "Cat_ProviderId_FK", "dbo.Tb_Cat_Provider");
            DropIndex("dbo.Tb_LO_Logistic", new[] { "Cat_ProviderId_FK" });
            DropColumn("dbo.Tb_LO_Logistic", "Cost");
            DropColumn("dbo.Tb_LO_Logistic", "Destiny");
            DropColumn("dbo.Tb_LO_Logistic", "Cat_ProviderId_FK");
            DropColumn("dbo.Tb_LO_Logistic", "National_Terr");
        }
    }
}
