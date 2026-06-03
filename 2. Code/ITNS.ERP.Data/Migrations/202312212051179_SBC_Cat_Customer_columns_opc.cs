namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_Cat_Customer_columns_opc : DbMigration
    {
        public override void Up()
        {
            DropIndex("dbo.Tb_Cat_Customer", new[] { "Cat_IncotermId_FK" });
            DropIndex("dbo.Tb_Cat_Customer", new[] { "Cat_PaymentTermsId_FK" });
            DropIndex("dbo.Tb_Cat_Customer", new[] { "Cat_SAT_WayToPayId_FK" });
            DropIndex("dbo.Tb_Cat_Customer", new[] { "Cat_SAT_UseCFDIId_FK" });
            DropIndex("dbo.Tb_Cat_Customer", new[] { "Cat_SAT_PaymentMethodId_FK" });
            DropIndex("dbo.Tb_Cat_Customer", new[] { "Cat_CurrencyId_FK" });
            DropIndex("dbo.Tb_Cat_Customer", new[] { "Cat_CityId_FK" });
            AlterColumn("dbo.Tb_Cat_Customer", "Cat_IncotermId_FK", c => c.Int());
            AlterColumn("dbo.Tb_Cat_Customer", "Cat_PaymentTermsId_FK", c => c.Int());
            AlterColumn("dbo.Tb_Cat_Customer", "Cat_SAT_WayToPayId_FK", c => c.Int());
            AlterColumn("dbo.Tb_Cat_Customer", "Cat_SAT_UseCFDIId_FK", c => c.Int());
            AlterColumn("dbo.Tb_Cat_Customer", "Cat_SAT_PaymentMethodId_FK", c => c.Int());
            AlterColumn("dbo.Tb_Cat_Customer", "Cat_CurrencyId_FK", c => c.Int());
            AlterColumn("dbo.Tb_Cat_Customer", "Cat_CityId_FK", c => c.Int());
            AlterColumn("dbo.Tb_Cat_Customer", "Street", c => c.String(maxLength: 120));
            AlterColumn("dbo.Tb_Cat_Customer", "OutdoorNumber", c => c.String(maxLength: 10));
            AlterColumn("dbo.Tb_Cat_Customer", "Colony", c => c.String(maxLength: 120));
            AlterColumn("dbo.Tb_Cat_Customer", "PostalCode", c => c.String(maxLength: 10));
            CreateIndex("dbo.Tb_Cat_Customer", "Cat_IncotermId_FK");
            CreateIndex("dbo.Tb_Cat_Customer", "Cat_PaymentTermsId_FK");
            CreateIndex("dbo.Tb_Cat_Customer", "Cat_SAT_WayToPayId_FK");
            CreateIndex("dbo.Tb_Cat_Customer", "Cat_SAT_UseCFDIId_FK");
            CreateIndex("dbo.Tb_Cat_Customer", "Cat_SAT_PaymentMethodId_FK");
            CreateIndex("dbo.Tb_Cat_Customer", "Cat_CurrencyId_FK");
            CreateIndex("dbo.Tb_Cat_Customer", "Cat_CityId_FK");
        }
        
        public override void Down()
        {
            DropIndex("dbo.Tb_Cat_Customer", new[] { "Cat_CityId_FK" });
            DropIndex("dbo.Tb_Cat_Customer", new[] { "Cat_CurrencyId_FK" });
            DropIndex("dbo.Tb_Cat_Customer", new[] { "Cat_SAT_PaymentMethodId_FK" });
            DropIndex("dbo.Tb_Cat_Customer", new[] { "Cat_SAT_UseCFDIId_FK" });
            DropIndex("dbo.Tb_Cat_Customer", new[] { "Cat_SAT_WayToPayId_FK" });
            DropIndex("dbo.Tb_Cat_Customer", new[] { "Cat_PaymentTermsId_FK" });
            DropIndex("dbo.Tb_Cat_Customer", new[] { "Cat_IncotermId_FK" });
            AlterColumn("dbo.Tb_Cat_Customer", "PostalCode", c => c.String(nullable: false, maxLength: 10));
            AlterColumn("dbo.Tb_Cat_Customer", "Colony", c => c.String(nullable: false, maxLength: 120));
            AlterColumn("dbo.Tb_Cat_Customer", "OutdoorNumber", c => c.String(nullable: false, maxLength: 10));
            AlterColumn("dbo.Tb_Cat_Customer", "Street", c => c.String(nullable: false, maxLength: 120));
            AlterColumn("dbo.Tb_Cat_Customer", "Cat_CityId_FK", c => c.Int(nullable: false));
            AlterColumn("dbo.Tb_Cat_Customer", "Cat_CurrencyId_FK", c => c.Int(nullable: false));
            AlterColumn("dbo.Tb_Cat_Customer", "Cat_SAT_PaymentMethodId_FK", c => c.Int(nullable: false));
            AlterColumn("dbo.Tb_Cat_Customer", "Cat_SAT_UseCFDIId_FK", c => c.Int(nullable: false));
            AlterColumn("dbo.Tb_Cat_Customer", "Cat_SAT_WayToPayId_FK", c => c.Int(nullable: false));
            AlterColumn("dbo.Tb_Cat_Customer", "Cat_PaymentTermsId_FK", c => c.Int(nullable: false));
            AlterColumn("dbo.Tb_Cat_Customer", "Cat_IncotermId_FK", c => c.Int(nullable: false));
            CreateIndex("dbo.Tb_Cat_Customer", "Cat_CityId_FK");
            CreateIndex("dbo.Tb_Cat_Customer", "Cat_CurrencyId_FK");
            CreateIndex("dbo.Tb_Cat_Customer", "Cat_SAT_PaymentMethodId_FK");
            CreateIndex("dbo.Tb_Cat_Customer", "Cat_SAT_UseCFDIId_FK");
            CreateIndex("dbo.Tb_Cat_Customer", "Cat_SAT_WayToPayId_FK");
            CreateIndex("dbo.Tb_Cat_Customer", "Cat_PaymentTermsId_FK");
            CreateIndex("dbo.Tb_Cat_Customer", "Cat_IncotermId_FK");
        }
    }
}
