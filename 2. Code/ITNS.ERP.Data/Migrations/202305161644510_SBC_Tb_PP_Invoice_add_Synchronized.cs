namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_Tb_PP_Invoice_add_Synchronized : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_PP_Invoice", "Synchronized", c => c.Boolean());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_PP_Invoice", "Synchronized");
        }
    }
}
