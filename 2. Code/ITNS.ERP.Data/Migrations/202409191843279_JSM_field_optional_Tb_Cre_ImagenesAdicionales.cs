namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_field_optional_Tb_Cre_ImagenesAdicionales : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.Tb_Cre_ImagenesAdicionales", "Created_User", "dbo.Tb_Admin_User");
            DropIndex("dbo.Tb_Cre_ImagenesAdicionales", new[] { "Created_User" });
            AlterColumn("dbo.Tb_Cre_ImagenesAdicionales", "Created_User", c => c.Int());
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Tb_Cre_ImagenesAdicionales", "Created_User", c => c.Int(nullable: false));
            CreateIndex("dbo.Tb_Cre_ImagenesAdicionales", "Created_User");
            AddForeignKey("dbo.Tb_Cre_ImagenesAdicionales", "Created_User", "dbo.Tb_Admin_User", "Id");
        }
    }
}
