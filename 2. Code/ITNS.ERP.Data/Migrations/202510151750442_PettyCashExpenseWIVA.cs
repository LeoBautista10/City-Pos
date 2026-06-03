namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class PettyCashExpenseWIVA : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_BK_BankFile", "Wthi_IVA", c => c.Boolean(nullable: false));
            AddColumn("dbo.Tb_BK_BankFile", "IVA", c => c.Decimal(precision: 18, scale: 2));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_BK_BankFile", "IVA");
            DropColumn("dbo.Tb_BK_BankFile", "Wthi_IVA");
        }
    }
}
