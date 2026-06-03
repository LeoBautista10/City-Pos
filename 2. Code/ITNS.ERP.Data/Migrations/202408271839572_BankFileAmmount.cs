namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class BankFileAmmount : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_BK_BankFile", "Amount", c => c.Decimal(precision: 18, scale: 2));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_BK_BankFile", "Amount");
        }
    }
}
