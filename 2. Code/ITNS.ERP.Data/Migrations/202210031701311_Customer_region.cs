namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Customer_region : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_Customer", "Cat_RegionId_FK", c => c.Int());
            CreateIndex("dbo.Tb_Cat_Customer", "Cat_RegionId_FK");
            AddForeignKey("dbo.Tb_Cat_Customer", "Cat_RegionId_FK", "dbo.Tb_Cat_Region", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cat_Customer", "Cat_RegionId_FK", "dbo.Tb_Cat_Region");
            DropIndex("dbo.Tb_Cat_Customer", new[] { "Cat_RegionId_FK" });
            DropColumn("dbo.Tb_Cat_Customer", "Cat_RegionId_FK");
        }
    }
}
