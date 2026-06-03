namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_Add_Column_typechange_folioSubStatus : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Sys_FoliosSubStatus", "TypeChange", c => c.String(maxLength: 120));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Sys_FoliosSubStatus", "TypeChange");
        }
    }
}
