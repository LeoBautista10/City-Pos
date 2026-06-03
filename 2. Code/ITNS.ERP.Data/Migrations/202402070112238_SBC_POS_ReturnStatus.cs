namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_POS_ReturnStatus : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_SA_POS", "ReturnStatus", c => c.Int());
            AddColumn("dbo.Tb_SA_POSItems", "TotalReturn", c => c.Decimal(precision: 18, scale: 6));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_SA_POSItems", "TotalReturn");
            DropColumn("dbo.Tb_SA_POS", "ReturnStatus");
        }
    }
}
