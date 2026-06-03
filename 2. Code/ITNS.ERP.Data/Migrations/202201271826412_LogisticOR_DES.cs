namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class LogisticOR_DES : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_LO_Logistic", "OR_CityId_FK", c => c.Int());
            AddColumn("dbo.Tb_LO_Logistic", "OR_Street", c => c.String(maxLength: 120));
            AddColumn("dbo.Tb_LO_Logistic", "OR_OutdoorNumber", c => c.String(maxLength: 10));
            AddColumn("dbo.Tb_LO_Logistic", "OR_InteriorNumber", c => c.String(maxLength: 10));
            AddColumn("dbo.Tb_LO_Logistic", "OR_ReferenceStreet", c => c.String(maxLength: 300));
            AddColumn("dbo.Tb_LO_Logistic", "OR_Colony", c => c.String(maxLength: 120));
            AddColumn("dbo.Tb_LO_Logistic", "OR_PostalCode", c => c.String(maxLength: 10));
            AddColumn("dbo.Tb_LO_Logistic", "DES_CityId_FK", c => c.Int());
            AddColumn("dbo.Tb_LO_Logistic", "DES_Street", c => c.String(maxLength: 120));
            AddColumn("dbo.Tb_LO_Logistic", "DES_OutdoorNumber", c => c.String(maxLength: 10));
            AddColumn("dbo.Tb_LO_Logistic", "DES_InteriorNumber", c => c.String(maxLength: 10));
            AddColumn("dbo.Tb_LO_Logistic", "DES_ReferenceStreet", c => c.String(maxLength: 300));
            AddColumn("dbo.Tb_LO_Logistic", "DES_Colony", c => c.String(maxLength: 120));
            AddColumn("dbo.Tb_LO_Logistic", "DES_PostalCode", c => c.String(maxLength: 10));
            CreateIndex("dbo.Tb_LO_Logistic", "OR_CityId_FK");
            CreateIndex("dbo.Tb_LO_Logistic", "DES_CityId_FK");
            AddForeignKey("dbo.Tb_LO_Logistic", "DES_CityId_FK", "dbo.Tb_Cat_City", "Id");
            AddForeignKey("dbo.Tb_LO_Logistic", "OR_CityId_FK", "dbo.Tb_Cat_City", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_LO_Logistic", "OR_CityId_FK", "dbo.Tb_Cat_City");
            DropForeignKey("dbo.Tb_LO_Logistic", "DES_CityId_FK", "dbo.Tb_Cat_City");
            DropIndex("dbo.Tb_LO_Logistic", new[] { "DES_CityId_FK" });
            DropIndex("dbo.Tb_LO_Logistic", new[] { "OR_CityId_FK" });
            DropColumn("dbo.Tb_LO_Logistic", "DES_PostalCode");
            DropColumn("dbo.Tb_LO_Logistic", "DES_Colony");
            DropColumn("dbo.Tb_LO_Logistic", "DES_ReferenceStreet");
            DropColumn("dbo.Tb_LO_Logistic", "DES_InteriorNumber");
            DropColumn("dbo.Tb_LO_Logistic", "DES_OutdoorNumber");
            DropColumn("dbo.Tb_LO_Logistic", "DES_Street");
            DropColumn("dbo.Tb_LO_Logistic", "DES_CityId_FK");
            DropColumn("dbo.Tb_LO_Logistic", "OR_PostalCode");
            DropColumn("dbo.Tb_LO_Logistic", "OR_Colony");
            DropColumn("dbo.Tb_LO_Logistic", "OR_ReferenceStreet");
            DropColumn("dbo.Tb_LO_Logistic", "OR_InteriorNumber");
            DropColumn("dbo.Tb_LO_Logistic", "OR_OutdoorNumber");
            DropColumn("dbo.Tb_LO_Logistic", "OR_Street");
            DropColumn("dbo.Tb_LO_Logistic", "OR_CityId_FK");
        }
    }
}
