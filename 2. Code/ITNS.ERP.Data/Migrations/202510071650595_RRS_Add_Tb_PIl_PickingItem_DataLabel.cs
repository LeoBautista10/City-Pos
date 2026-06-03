namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class RRS_Add_Tb_PIl_PickingItem_DataLabel : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_PiL_PickingItem_DataLabel",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        PIl_PickingItemId_FK = c.Int(nullable: false),
                        Weight = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_PiL_PickingListItem", t => t.PIl_PickingItemId_FK)
                .Index(t => t.PIl_PickingItemId_FK);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_PiL_PickingItem_DataLabel", "PIl_PickingItemId_FK", "dbo.Tb_PiL_PickingListItem");
            DropIndex("dbo.Tb_PiL_PickingItem_DataLabel", new[] { "PIl_PickingItemId_FK" });
            DropTable("dbo.Tb_PiL_PickingItem_DataLabel");
        }
    }
}
