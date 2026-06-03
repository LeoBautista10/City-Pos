namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ERPInvFisico_Conteo_Rastreo : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Inv_InventoryCount", "UserId_FK_Count1", c => c.Int());
            AddColumn("dbo.Tb_Inv_InventoryCount", "Date_Count1", c => c.DateTime());
            AddColumn("dbo.Tb_Inv_InventoryCount", "UserId_FK_Count2", c => c.Int());
            AddColumn("dbo.Tb_Inv_InventoryCount", "Date_Count2", c => c.DateTime());
            AddColumn("dbo.Tb_Inv_InventoryCount", "UserId_FK_Count3", c => c.Int());
            AddColumn("dbo.Tb_Inv_InventoryCount", "Date_Count3", c => c.DateTime());
            AddColumn("dbo.Tb_Inv_InventoryCount", "UserId_FK_CountFinal", c => c.Int());
            AddColumn("dbo.Tb_Inv_InventoryCount", "Date_CountFinal", c => c.DateTime());
            CreateIndex("dbo.Tb_Inv_InventoryCount", "UserId_FK_Count1");
            CreateIndex("dbo.Tb_Inv_InventoryCount", "UserId_FK_Count2");
            CreateIndex("dbo.Tb_Inv_InventoryCount", "UserId_FK_Count3");
            CreateIndex("dbo.Tb_Inv_InventoryCount", "UserId_FK_CountFinal");
            AddForeignKey("dbo.Tb_Inv_InventoryCount", "UserId_FK_Count1", "dbo.Tb_Admin_User", "Id");
            AddForeignKey("dbo.Tb_Inv_InventoryCount", "UserId_FK_Count2", "dbo.Tb_Admin_User", "Id");
            AddForeignKey("dbo.Tb_Inv_InventoryCount", "UserId_FK_Count3", "dbo.Tb_Admin_User", "Id");
            AddForeignKey("dbo.Tb_Inv_InventoryCount", "UserId_FK_CountFinal", "dbo.Tb_Admin_User", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Inv_InventoryCount", "UserId_FK_CountFinal", "dbo.Tb_Admin_User");
            DropForeignKey("dbo.Tb_Inv_InventoryCount", "UserId_FK_Count3", "dbo.Tb_Admin_User");
            DropForeignKey("dbo.Tb_Inv_InventoryCount", "UserId_FK_Count2", "dbo.Tb_Admin_User");
            DropForeignKey("dbo.Tb_Inv_InventoryCount", "UserId_FK_Count1", "dbo.Tb_Admin_User");
            DropIndex("dbo.Tb_Inv_InventoryCount", new[] { "UserId_FK_CountFinal" });
            DropIndex("dbo.Tb_Inv_InventoryCount", new[] { "UserId_FK_Count3" });
            DropIndex("dbo.Tb_Inv_InventoryCount", new[] { "UserId_FK_Count2" });
            DropIndex("dbo.Tb_Inv_InventoryCount", new[] { "UserId_FK_Count1" });
            DropColumn("dbo.Tb_Inv_InventoryCount", "Date_CountFinal");
            DropColumn("dbo.Tb_Inv_InventoryCount", "UserId_FK_CountFinal");
            DropColumn("dbo.Tb_Inv_InventoryCount", "Date_Count3");
            DropColumn("dbo.Tb_Inv_InventoryCount", "UserId_FK_Count3");
            DropColumn("dbo.Tb_Inv_InventoryCount", "Date_Count2");
            DropColumn("dbo.Tb_Inv_InventoryCount", "UserId_FK_Count2");
            DropColumn("dbo.Tb_Inv_InventoryCount", "Date_Count1");
            DropColumn("dbo.Tb_Inv_InventoryCount", "UserId_FK_Count1");
        }
    }
}
