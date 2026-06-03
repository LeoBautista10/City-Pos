namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class NoEmployeeAndTypeSaleWithdrawal : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Admin_User", "NoEmployee", c => c.String(maxLength: 250));
            AddColumn("dbo.Tb_Cat_RetailTypeSale", "Withdrawal", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cat_RetailTypeSale", "Withdrawal");
            DropColumn("dbo.Tb_Admin_User", "NoEmployee");
        }
    }
}
