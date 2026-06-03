namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_PJBalance_add_Indexes : DbMigration
    {
        public override void Up()
        {
            DropIndex("dbo.Tb_SA_POSPayJoyBalance", new[] { "Cat_CompanyId_FK", "Folio" });
            AddColumn("dbo.Tb_SA_POSPayJoyBalance", "LastSync", c => c.DateTime());
            CreateIndex("dbo.Tb_SA_POSPayJoyBalanceItems", new[] { "MerchantName", "Imei", "TransactionType" });
            CreateIndex("dbo.Tb_SA_POSPayJoyBalance", new[] { "Cat_CompanyId_FK", "Folio" }, unique: true);
        }
        
        public override void Down()
        {
            DropIndex("dbo.Tb_SA_POSPayJoyBalance", new[] { "Cat_CompanyId_FK", "Folio" });
            DropIndex("dbo.Tb_SA_POSPayJoyBalanceItems", new[] { "MerchantName", "Imei", "TransactionType" });
            DropColumn("dbo.Tb_SA_POSPayJoyBalance", "LastSync");
            CreateIndex("dbo.Tb_SA_POSPayJoyBalance", new[] { "Cat_CompanyId_FK", "Folio" });
        }
    }
}
