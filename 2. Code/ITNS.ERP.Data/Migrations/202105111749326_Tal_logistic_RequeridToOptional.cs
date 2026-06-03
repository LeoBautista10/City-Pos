namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Tal_logistic_RequeridToOptional : DbMigration
    {
        public override void Up()
        {
            DropIndex("dbo.Tb_LO_Logistic", new[] { "Cat_CargoShip_CId_FK" });
            DropIndex("dbo.Tb_LO_Logistic", new[] { "Cat_CargoShip_DId_FK" });
            AlterColumn("dbo.Tb_LO_Logistic", "Cat_CargoShip_CId_FK", c => c.Int());
            AlterColumn("dbo.Tb_LO_Logistic", "ETD", c => c.DateTime());
            AlterColumn("dbo.Tb_LO_Logistic", "Cat_CargoShip_DId_FK", c => c.Int());
            AlterColumn("dbo.Tb_LO_Logistic", "ETA", c => c.DateTime());
            AlterColumn("dbo.Tb_LO_Logistic", "Container", c => c.String(maxLength: 50));
            AlterColumn("dbo.Tb_LO_Logistic", "Comments", c => c.String());
            CreateIndex("dbo.Tb_LO_Logistic", "Cat_CargoShip_CId_FK");
            CreateIndex("dbo.Tb_LO_Logistic", "Cat_CargoShip_DId_FK");
        }
        
        public override void Down()
        {
            DropIndex("dbo.Tb_LO_Logistic", new[] { "Cat_CargoShip_DId_FK" });
            DropIndex("dbo.Tb_LO_Logistic", new[] { "Cat_CargoShip_CId_FK" });
            AlterColumn("dbo.Tb_LO_Logistic", "Comments", c => c.String(nullable: false));
            AlterColumn("dbo.Tb_LO_Logistic", "Container", c => c.String(nullable: false, maxLength: 50));
            AlterColumn("dbo.Tb_LO_Logistic", "ETA", c => c.DateTime(nullable: false));
            AlterColumn("dbo.Tb_LO_Logistic", "Cat_CargoShip_DId_FK", c => c.Int(nullable: false));
            AlterColumn("dbo.Tb_LO_Logistic", "ETD", c => c.DateTime(nullable: false));
            AlterColumn("dbo.Tb_LO_Logistic", "Cat_CargoShip_CId_FK", c => c.Int(nullable: false));
            CreateIndex("dbo.Tb_LO_Logistic", "Cat_CargoShip_DId_FK");
            CreateIndex("dbo.Tb_LO_Logistic", "Cat_CargoShip_CId_FK");
        }
    }
}
