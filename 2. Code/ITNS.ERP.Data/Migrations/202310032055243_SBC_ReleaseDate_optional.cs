namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_ReleaseDate_optional : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Tb_Sv_Folios_Breathalyser", "ReleaseDate", c => c.DateTime());
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Tb_Sv_Folios_Breathalyser", "ReleaseDate", c => c.DateTime(nullable: false));
        }
    }
}
