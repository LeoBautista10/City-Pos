namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_POS_Fk_Swap : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_SA_POS", "SwapOriginPOSId_FK", c => c.Int());
            CreateIndex("dbo.Tb_SA_POS", "SwapOriginPOSId_FK");
            AddForeignKey("dbo.Tb_SA_POS", "SwapOriginPOSId_FK", "dbo.Tb_SA_POS", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_SA_POS", "SwapOriginPOSId_FK", "dbo.Tb_SA_POS");
            DropIndex("dbo.Tb_SA_POS", new[] { "SwapOriginPOSId_FK" });
            DropColumn("dbo.Tb_SA_POS", "SwapOriginPOSId_FK");
        }
    }
}
