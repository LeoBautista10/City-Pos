namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ERGEspesores_Constantes : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_WHS_Warehouse_Thicknesses_ConstantsForChart",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Number = c.Int(nullable: false),
                        Constants = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .Index(t => t.Number, unique: true);
            
        }
        
        public override void Down()
        {
            DropIndex("dbo.Tb_WHS_Warehouse_Thicknesses_ConstantsForChart", new[] { "Number" });
            DropTable("dbo.Tb_WHS_Warehouse_Thicknesses_ConstantsForChart");
        }
    }
}
