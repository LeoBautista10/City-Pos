namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class BK_Transaction : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Bk_Transaction", "StatusEX", c => c.Int(nullable: false));
            AddColumn("dbo.Tb_Bk_Transaction", "Observation", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Bk_Transaction", "Observation");
            DropColumn("dbo.Tb_Bk_Transaction", "StatusEX");
        }
    }
}
