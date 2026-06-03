namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Logistic_weekETD : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_LO_Logistic", "Week", c => c.Boolean(nullable: false));
            AddColumn("dbo.Tb_LO_Logistic", "ETD_WS", c => c.DateTime());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_LO_Logistic", "ETD_WS");
            DropColumn("dbo.Tb_LO_Logistic", "Week");
        }
    }
}
