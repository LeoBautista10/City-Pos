namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_SA_pos_Items_currenyFK : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_SA_POSPaymentsMethod", "Cat_CurrencyId_FK", c => c.Int(nullable: false,defaultValue:1));
            AddColumn("dbo.Tb_SA_POSPaymentsMethod", "ExchangeRate", c => c.Decimal(nullable: false, precision: 18, scale: 4));
            AddColumn("dbo.Tb_SA_POSPaymentsMethod", "AmountMXN", c => c.Decimal(nullable: false, precision: 18, scale: 6));
            AddColumn("dbo.Tb_SA_POSPaymentsMethod", "FolioINE", c => c.String(maxLength: 20));
            AddColumn("dbo.Tb_SA_POSPaymentsMethod", "Cat_TPVId_FK", c => c.Int());
            CreateIndex("dbo.Tb_SA_POSPaymentsMethod", "Cat_CurrencyId_FK");
            CreateIndex("dbo.Tb_SA_POSPaymentsMethod", "Cat_TPVId_FK");
            AddForeignKey("dbo.Tb_SA_POSPaymentsMethod", "Cat_TPVId_FK", "dbo.Tb_Cat_CompanyDevices", "Id");
            AddForeignKey("dbo.Tb_SA_POSPaymentsMethod", "Cat_CurrencyId_FK", "dbo.Tb_Cat_Currency", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_SA_POSPaymentsMethod", "Cat_CurrencyId_FK", "dbo.Tb_Cat_Currency");
            DropForeignKey("dbo.Tb_SA_POSPaymentsMethod", "Cat_TPVId_FK", "dbo.Tb_Cat_CompanyDevices");
            DropIndex("dbo.Tb_SA_POSPaymentsMethod", new[] { "Cat_TPVId_FK" });
            DropIndex("dbo.Tb_SA_POSPaymentsMethod", new[] { "Cat_CurrencyId_FK" });
            DropColumn("dbo.Tb_SA_POSPaymentsMethod", "Cat_TPVId_FK");
            DropColumn("dbo.Tb_SA_POSPaymentsMethod", "FolioINE");
            DropColumn("dbo.Tb_SA_POSPaymentsMethod", "AmountMXN");
            DropColumn("dbo.Tb_SA_POSPaymentsMethod", "ExchangeRate");
            DropColumn("dbo.Tb_SA_POSPaymentsMethod", "Cat_CurrencyId_FK");
        }
    }
}
