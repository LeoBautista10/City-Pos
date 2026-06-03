namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_RetailPaymentMethods_add_currency_FK : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_RetailPaymentMethod", "Cat_CurrencyId_FK", c => c.Int(nullable: false, defaultValue:1));
            CreateIndex("dbo.Tb_Cat_RetailPaymentMethod", "Cat_CurrencyId_FK");
            AddForeignKey("dbo.Tb_Cat_RetailPaymentMethod", "Cat_CurrencyId_FK", "dbo.Tb_Cat_Currency", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cat_RetailPaymentMethod", "Cat_CurrencyId_FK", "dbo.Tb_Cat_Currency");
            DropIndex("dbo.Tb_Cat_RetailPaymentMethod", new[] { "Cat_CurrencyId_FK" });
            DropColumn("dbo.Tb_Cat_RetailPaymentMethod", "Cat_CurrencyId_FK");
        }
    }
}
