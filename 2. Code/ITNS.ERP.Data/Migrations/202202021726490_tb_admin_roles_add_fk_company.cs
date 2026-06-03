namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class tb_admin_roles_add_fk_company : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Admin_Role", "CompanyId_FK", c => c.Int());
            CreateIndex("dbo.Tb_Admin_Role", "CompanyId_FK");
            AddForeignKey("dbo.Tb_Admin_Role", "CompanyId_FK", "dbo.Tb_Cat_Company", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Admin_Role", "CompanyId_FK", "dbo.Tb_Cat_Company");
            DropIndex("dbo.Tb_Admin_Role", new[] { "CompanyId_FK" });
            DropColumn("dbo.Tb_Admin_Role", "CompanyId_FK");
        }
    }
}
