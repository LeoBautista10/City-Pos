namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_Warehouse_Fk_customer : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_WHS_Warehouse", "Cat_CustomerId_Fk", c => c.Int());
            CreateIndex("dbo.Tb_WHS_Warehouse", "Cat_CustomerId_Fk");
            AddForeignKey("dbo.Tb_WHS_Warehouse", "Cat_CustomerId_Fk", "dbo.Tb_Cat_Customer", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_WHS_Warehouse", "Cat_CustomerId_Fk", "dbo.Tb_Cat_Customer");
            DropIndex("dbo.Tb_WHS_Warehouse", new[] { "Cat_CustomerId_Fk" });
            DropColumn("dbo.Tb_WHS_Warehouse", "Cat_CustomerId_Fk");
        }
    }
}
