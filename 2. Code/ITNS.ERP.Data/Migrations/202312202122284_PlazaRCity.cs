namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class PlazaRCity : DbMigration
    {
        public override void Up()
        {
            DropIndex("dbo.Tb_Cat_Plaza", new[] { "City_Id" });
            DropColumn("dbo.Tb_Cat_Plaza", "Cat_CityId_FK");
            RenameColumn(table: "dbo.Tb_Cat_Plaza", name: "City_Id", newName: "Cat_CityId_FK");
            AlterColumn("dbo.Tb_Cat_Plaza", "Cat_CityId_FK", c => c.Int(nullable: false));
            CreateIndex("dbo.Tb_Cat_Plaza", "Cat_CityId_FK");
        }
        
        public override void Down()
        {
            DropIndex("dbo.Tb_Cat_Plaza", new[] { "Cat_CityId_FK" });
            AlterColumn("dbo.Tb_Cat_Plaza", "Cat_CityId_FK", c => c.Int());
            RenameColumn(table: "dbo.Tb_Cat_Plaza", name: "Cat_CityId_FK", newName: "City_Id");
            AddColumn("dbo.Tb_Cat_Plaza", "Cat_CityId_FK", c => c.Int(nullable: false));
            CreateIndex("dbo.Tb_Cat_Plaza", "City_Id");
        }
    }
}
