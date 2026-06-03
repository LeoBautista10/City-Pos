namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_Add_virtual_User_Folio : DbMigration
    {
        public override void Up()
        {
            CreateIndex("dbo.Tb_Sv_Folios", "Created_User");
            AddForeignKey("dbo.Tb_Sv_Folios", "Created_User", "dbo.Tb_Admin_User", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Sv_Folios", "Created_User", "dbo.Tb_Admin_User");
            DropIndex("dbo.Tb_Sv_Folios", new[] { "Created_User" });
        }
    }
}
