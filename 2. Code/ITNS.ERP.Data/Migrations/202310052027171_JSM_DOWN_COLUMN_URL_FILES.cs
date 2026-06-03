namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_DOWN_COLUMN_URL_FILES : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Tb_Sv_Folios_File", "Comment", c => c.String());
            AlterColumn("dbo.Tb_Sv_Folios_File_Support", "Comment", c => c.String());
            DropColumn("dbo.Tb_Sv_Folios_File", "URL");
            DropColumn("dbo.Tb_Sv_Folios_File_Support", "URL");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Tb_Sv_Folios_File_Support", "URL", c => c.String(nullable: false));
            AddColumn("dbo.Tb_Sv_Folios_File", "URL", c => c.String(nullable: false));
            AlterColumn("dbo.Tb_Sv_Folios_File_Support", "Comment", c => c.String(nullable: false));
            AlterColumn("dbo.Tb_Sv_Folios_File", "Comment", c => c.String(nullable: false));
        }
    }
}
