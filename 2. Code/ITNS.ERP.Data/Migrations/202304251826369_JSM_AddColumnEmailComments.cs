namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_AddColumnEmailComments : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Sv_Folios", "email", c => c.String(nullable: false));
            AddColumn("dbo.Tb_Sv_Folios_File", "Comment", c => c.String(nullable: false));
            AlterColumn("dbo.Tb_Sv_Folios_Comments", "Comment", c => c.String());
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Tb_Sv_Folios_Comments", "Comment", c => c.String(nullable: false));
            DropColumn("dbo.Tb_Sv_Folios_File", "Comment");
            DropColumn("dbo.Tb_Sv_Folios", "email");
        }
    }
}
