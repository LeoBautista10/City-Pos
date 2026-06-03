namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_AssetsServices_ADD_fk_AssetsManager : DbMigration
    {
        public override void Up()
        {
            CreateIndex("dbo.Tb_AssetsServices", "Assets_UserManagerId_FK");
            CreateIndex("dbo.Tb_AssetsServices", "Assets_UserNotificationId_FK");
            AddForeignKey("dbo.Tb_AssetsServices", "Assets_UserManagerId_FK", "dbo.Tb_Cat_FixedAssets_Managers", "Id");
            AddForeignKey("dbo.Tb_AssetsServices", "Assets_UserNotificationId_FK", "dbo.Tb_Cat_FixedAssets_Managers", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_AssetsServices", "Assets_UserNotificationId_FK", "dbo.Tb_Cat_FixedAssets_Managers");
            DropForeignKey("dbo.Tb_AssetsServices", "Assets_UserManagerId_FK", "dbo.Tb_Cat_FixedAssets_Managers");
            DropIndex("dbo.Tb_AssetsServices", new[] { "Assets_UserNotificationId_FK" });
            DropIndex("dbo.Tb_AssetsServices", new[] { "Assets_UserManagerId_FK" });
        }
    }
}
