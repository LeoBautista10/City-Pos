namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Folios_Log_remove_company : DbMigration
    {
        public override void Up()
        {
            DropColumn("dbo.Tb_Sv_Folios_Log", "CompanyId_FK");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Tb_Sv_Folios_Log", "CompanyId_FK", c => c.Int());
        }
    }
}
