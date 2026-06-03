namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class LogisticUserManager : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_LO_Logistic", "UserManager_Id_FK", c => c.Int());
            CreateIndex("dbo.Tb_LO_Logistic", "UserManager_Id_FK");
            AddForeignKey("dbo.Tb_LO_Logistic", "UserManager_Id_FK", "dbo.Tb_Admin_User", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_LO_Logistic", "UserManager_Id_FK", "dbo.Tb_Admin_User");
            DropIndex("dbo.Tb_LO_Logistic", new[] { "UserManager_Id_FK" });
            DropColumn("dbo.Tb_LO_Logistic", "UserManager_Id_FK");
        }
    }
}
