namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_POS_Status : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_SA_POS", "Status", c => c.Int(nullable: false, defaultValue:1));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_SA_POS", "Status");
        }
    }
}
