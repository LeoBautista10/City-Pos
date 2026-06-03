namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_PreInventorySchedule : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cat_PreInventory_Schedule",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Cat_CompanyId_FK = c.Int(nullable: false),
                        Day = c.Int(nullable: false),
                        Cat_GroupId_Fk = c.Int(nullable: false),
                        Version = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_Company", t => t.Cat_CompanyId_FK)
                .ForeignKey("dbo.Tb_Cat_Group", t => t.Cat_GroupId_Fk)
                .ForeignKey("dbo.Tb_Admin_User", t => t.Created_User)
                .Index(t => t.Cat_CompanyId_FK)
                .Index(t => t.Cat_GroupId_Fk)
                .Index(t => t.Created_User);
            
            CreateTable(
                "dbo.Tb_Cat_PreInventory_Schedule_Group2",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Cat_PreInventoryScheduleId_Fk = c.Int(nullable: false),
                        Cat_SubGroupId_Fk = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_SubGroup", t => t.Cat_SubGroupId_Fk)
                .ForeignKey("dbo.Tb_Cat_PreInventory_Schedule", t => t.Cat_PreInventoryScheduleId_Fk)
                .Index(t => t.Cat_PreInventoryScheduleId_Fk)
                .Index(t => t.Cat_SubGroupId_Fk);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cat_PreInventory_Schedule", "Created_User", "dbo.Tb_Admin_User");
            DropForeignKey("dbo.Tb_Cat_PreInventory_Schedule_Group2", "Cat_PreInventoryScheduleId_Fk", "dbo.Tb_Cat_PreInventory_Schedule");
            DropForeignKey("dbo.Tb_Cat_PreInventory_Schedule_Group2", "Cat_SubGroupId_Fk", "dbo.Tb_Cat_SubGroup");
            DropForeignKey("dbo.Tb_Cat_PreInventory_Schedule", "Cat_GroupId_Fk", "dbo.Tb_Cat_Group");
            DropForeignKey("dbo.Tb_Cat_PreInventory_Schedule", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropIndex("dbo.Tb_Cat_PreInventory_Schedule_Group2", new[] { "Cat_SubGroupId_Fk" });
            DropIndex("dbo.Tb_Cat_PreInventory_Schedule_Group2", new[] { "Cat_PreInventoryScheduleId_Fk" });
            DropIndex("dbo.Tb_Cat_PreInventory_Schedule", new[] { "Created_User" });
            DropIndex("dbo.Tb_Cat_PreInventory_Schedule", new[] { "Cat_GroupId_Fk" });
            DropIndex("dbo.Tb_Cat_PreInventory_Schedule", new[] { "Cat_CompanyId_FK" });
            DropTable("dbo.Tb_Cat_PreInventory_Schedule_Group2");
            DropTable("dbo.Tb_Cat_PreInventory_Schedule");
        }
    }
}
