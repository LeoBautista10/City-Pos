namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_BankTransaction_add_status : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Bk_Transaction", "Status", c => c.Int(nullable: false, defaultValue:2));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Bk_Transaction", "Status");
        }
    }
}
