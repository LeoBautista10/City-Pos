namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_Tb_Assets_Des_Ori_Manager_FK : DbMigration
    {
        public override void Up()
        {
            CreateIndex("dbo.Tb_AssetsTemExist", "Ori_AssetsManagerId_FK");
            CreateIndex("dbo.Tb_AssetsTemExist", "Des_AssetsManagerId_FK");
            AddForeignKey("dbo.Tb_AssetsTemExist", "Des_AssetsManagerId_FK", "dbo.Tb_Cat_FixedAssets_Managers", "Id");
            AddForeignKey("dbo.Tb_AssetsTemExist", "Ori_AssetsManagerId_FK", "dbo.Tb_Cat_FixedAssets_Managers", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_AssetsTemExist", "Ori_AssetsManagerId_FK", "dbo.Tb_Cat_FixedAssets_Managers");
            DropForeignKey("dbo.Tb_AssetsTemExist", "Des_AssetsManagerId_FK", "dbo.Tb_Cat_FixedAssets_Managers");
            DropIndex("dbo.Tb_AssetsTemExist", new[] { "Des_AssetsManagerId_FK" });
            DropIndex("dbo.Tb_AssetsTemExist", new[] { "Ori_AssetsManagerId_FK" });
        }
    }
}
