namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class TALuserupload_Relation_PPinvoice : DbMigration
    {
        public override void Up()
        {
            CreateIndex("dbo.Tb_PP_Invoice", "Created_User");
            AddForeignKey("dbo.Tb_PP_Invoice", "Created_User", "dbo.Tb_Admin_User", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_PP_Invoice", "Created_User", "dbo.Tb_Admin_User");
            DropIndex("dbo.Tb_PP_Invoice", new[] { "Created_User" });
        }
    }
}
