namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_Add_Sys_GroupDays : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Sys_GroupDays",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false, maxLength: 120),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id);
            
            AddColumn("dbo.Tb_Cat_Group", "PreInventory", c => c.Boolean(nullable: false,defaultValue:false));
            AddColumn("dbo.Tb_Cat_Group", "Cat_SysGroupDaysId_FK", c => c.Int());
            AddColumn("dbo.Tb_Cat_SubGroup", "PreInventory", c => c.Boolean(nullable: false, defaultValue: false));
            AddColumn("dbo.Tb_Cat_SubGroup", "Cat_SysGroupDaysId_FK", c => c.Int());
            AddColumn("dbo.Tb_Cat_ThirdGroup", "PreInventory", c => c.Boolean(nullable: false, defaultValue: false));
            AddColumn("dbo.Tb_Cat_ThirdGroup", "Cat_SysGroupDaysId_FK", c => c.Int());
            CreateIndex("dbo.Tb_Cat_Group", "Cat_SysGroupDaysId_FK");
            CreateIndex("dbo.Tb_Cat_SubGroup", "Cat_SysGroupDaysId_FK");
            CreateIndex("dbo.Tb_Cat_ThirdGroup", "Cat_SysGroupDaysId_FK");
            AddForeignKey("dbo.Tb_Cat_SubGroup", "Cat_SysGroupDaysId_FK", "dbo.Tb_Sys_GroupDays", "Id");
            AddForeignKey("dbo.Tb_Cat_ThirdGroup", "Cat_SysGroupDaysId_FK", "dbo.Tb_Sys_GroupDays", "Id");
            AddForeignKey("dbo.Tb_Cat_Group", "Cat_SysGroupDaysId_FK", "dbo.Tb_Sys_GroupDays", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cat_Group", "Cat_SysGroupDaysId_FK", "dbo.Tb_Sys_GroupDays");
            DropForeignKey("dbo.Tb_Cat_ThirdGroup", "Cat_SysGroupDaysId_FK", "dbo.Tb_Sys_GroupDays");
            DropForeignKey("dbo.Tb_Cat_SubGroup", "Cat_SysGroupDaysId_FK", "dbo.Tb_Sys_GroupDays");
            DropIndex("dbo.Tb_Cat_ThirdGroup", new[] { "Cat_SysGroupDaysId_FK" });
            DropIndex("dbo.Tb_Cat_SubGroup", new[] { "Cat_SysGroupDaysId_FK" });
            DropIndex("dbo.Tb_Cat_Group", new[] { "Cat_SysGroupDaysId_FK" });
            DropColumn("dbo.Tb_Cat_ThirdGroup", "Cat_SysGroupDaysId_FK");
            DropColumn("dbo.Tb_Cat_ThirdGroup", "PreInventory");
            DropColumn("dbo.Tb_Cat_SubGroup", "Cat_SysGroupDaysId_FK");
            DropColumn("dbo.Tb_Cat_SubGroup", "PreInventory");
            DropColumn("dbo.Tb_Cat_Group", "Cat_SysGroupDaysId_FK");
            DropColumn("dbo.Tb_Cat_Group", "PreInventory");
            DropTable("dbo.Tb_Sys_GroupDays");
        }
    }
}
