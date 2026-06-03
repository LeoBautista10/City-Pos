namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ValesLog : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Val_Vales", "Cat_CompanyId_FK", c => c.Int(nullable: false));
            AddColumn("dbo.Tb_Val_Vales", "UserAuthorizationId_Fk", c => c.Int());
            CreateIndex("dbo.Tb_Val_Vales", "Cat_CompanyId_FK");
            CreateIndex("dbo.Tb_Val_Vales", "UserAuthorizationId_Fk");
            CreateIndex("dbo.Tb_Val_Vales", "Created_User");
            AddForeignKey("dbo.Tb_Val_Vales", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company", "Id");
            AddForeignKey("dbo.Tb_Val_Vales", "UserAuthorizationId_Fk", "dbo.Tb_Admin_User", "Id");
            AddForeignKey("dbo.Tb_Val_Vales", "Created_User", "dbo.Tb_Admin_User", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Val_Vales", "Created_User", "dbo.Tb_Admin_User");
            DropForeignKey("dbo.Tb_Val_Vales", "UserAuthorizationId_Fk", "dbo.Tb_Admin_User");
            DropForeignKey("dbo.Tb_Val_Vales", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropIndex("dbo.Tb_Val_Vales", new[] { "Created_User" });
            DropIndex("dbo.Tb_Val_Vales", new[] { "UserAuthorizationId_Fk" });
            DropIndex("dbo.Tb_Val_Vales", new[] { "Cat_CompanyId_FK" });
            DropColumn("dbo.Tb_Val_Vales", "UserAuthorizationId_Fk");
            DropColumn("dbo.Tb_Val_Vales", "Cat_CompanyId_FK");
        }
    }
}
