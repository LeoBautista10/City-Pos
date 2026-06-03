namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_Maintenance_FK_OPTIONAL_Priority : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_MA_Maintenance", "Cat_PriorityId_Fk", c => c.Int());
            CreateIndex("dbo.Tb_MA_Maintenance", "Cat_PriorityId_Fk");
            AddForeignKey("dbo.Tb_MA_Maintenance", "Cat_PriorityId_Fk", "dbo.Tb_Cat_Priority", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_MA_Maintenance", "Cat_PriorityId_Fk", "dbo.Tb_Cat_Priority");
            DropIndex("dbo.Tb_MA_Maintenance", new[] { "Cat_PriorityId_Fk" });
            DropColumn("dbo.Tb_MA_Maintenance", "Cat_PriorityId_Fk");
        }
    }
}
