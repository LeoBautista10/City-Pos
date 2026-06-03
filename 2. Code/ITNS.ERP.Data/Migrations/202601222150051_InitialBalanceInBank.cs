namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class InitialBalanceInBank : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Bk_Bank", "InitialBalance", c => c.Decimal(precision: 18, scale: 6));
            AddColumn("dbo.Tb_Bk_Bank", "IB_Date", c => c.DateTime());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Bk_Bank", "IB_Date");
            DropColumn("dbo.Tb_Bk_Bank", "InitialBalance");
        }
    }
}
