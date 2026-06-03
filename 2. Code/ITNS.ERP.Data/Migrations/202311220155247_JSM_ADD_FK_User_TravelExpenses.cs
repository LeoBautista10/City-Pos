namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_ADD_FK_User_TravelExpenses : DbMigration
    {
        public override void Up()
        {
            CreateIndex("dbo.Tb_TravelExpenses", "Created_User");
            AddForeignKey("dbo.Tb_TravelExpenses", "Created_User", "dbo.Tb_Admin_User", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_TravelExpenses", "Created_User", "dbo.Tb_Admin_User");
            DropIndex("dbo.Tb_TravelExpenses", new[] { "Created_User" });
        }
    }
}
