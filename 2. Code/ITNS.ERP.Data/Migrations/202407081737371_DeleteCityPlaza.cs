namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class DeleteCityPlaza : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.Tb_Cat_Plaza", "Cat_CityId_FK", "dbo.Tb_Cat_City");
            DropIndex("dbo.Tb_Cat_Plaza", new[] { "Cat_CityId_FK" });
            DropColumn("dbo.Tb_Cat_Plaza", "Cat_CityId_FK");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Tb_Cat_Plaza", "Cat_CityId_FK", c => c.Int(nullable: false));
            CreateIndex("dbo.Tb_Cat_Plaza", "Cat_CityId_FK");
            AddForeignKey("dbo.Tb_Cat_Plaza", "Cat_CityId_FK", "dbo.Tb_Cat_City", "Id");
        }
    }
}
