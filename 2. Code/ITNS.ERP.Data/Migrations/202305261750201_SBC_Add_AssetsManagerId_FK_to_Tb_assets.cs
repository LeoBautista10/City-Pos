namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_Add_AssetsManagerId_FK_to_Tb_assets : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Assets", "AssetsManagerId_FK", c => c.Int(nullable: false,defaultValue:1));
            CreateIndex("dbo.Tb_Assets", "AssetsManagerId_FK");
            AddForeignKey("dbo.Tb_Assets", "AssetsManagerId_FK", "dbo.Tb_Cat_FixedAssets_Managers", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Assets", "AssetsManagerId_FK", "dbo.Tb_Cat_FixedAssets_Managers");
            DropIndex("dbo.Tb_Assets", new[] { "AssetsManagerId_FK" });
            DropColumn("dbo.Tb_Assets", "AssetsManagerId_FK");
        }
    }
}
