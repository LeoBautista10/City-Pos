namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_saleDeleteItem : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_SA_SaleItem", "Deleted", c => c.Boolean(defaultValue:false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_SA_SaleItem", "Deleted");
        }
    }
}
