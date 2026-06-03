namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_Comments_Breathalyser : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Sv_Folios_Breathalyser", "Comments", c => c.String(maxLength: 120));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Sv_Folios_Breathalyser", "Comments");
        }
    }
}
