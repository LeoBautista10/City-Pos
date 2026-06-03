namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_data_returns_POS : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_SA_POS", "TotalReturned", c => c.Decimal(precision: 18, scale: 6));
            AddColumn("dbo.Tb_SA_POS", "CommentsReturned", c => c.String(maxLength: 250));
            AddColumn("dbo.Tb_SA_POSItems", "QuantityReturn", c => c.Decimal(precision: 18, scale: 6));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_SA_POSItems", "QuantityReturn");
            DropColumn("dbo.Tb_SA_POS", "CommentsReturned");
            DropColumn("dbo.Tb_SA_POS", "TotalReturned");
        }
    }
}
