namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SMB_Tb_Cat_BranchSalesWeb : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cat_BranchSalesWeb",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Cat_WarehouseId_FK = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_WHS_Warehouse", t => t.Cat_WarehouseId_FK)
                .Index(t => t.Cat_WarehouseId_FK);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cat_BranchSalesWeb", "Cat_WarehouseId_FK", "dbo.Tb_WHS_Warehouse");
            DropIndex("dbo.Tb_Cat_BranchSalesWeb", new[] { "Cat_WarehouseId_FK" });
            DropTable("dbo.Tb_Cat_BranchSalesWeb");
        }
    }
}
