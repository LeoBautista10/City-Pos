namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class RE_BMH_Tb_Prd_ProductionData_Images : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Prd_ProductionData_Images",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        ProductionDataId_FK = c.Int(nullable: false),
                        NameFile = c.String(nullable: false, maxLength: 250),
                        Active = c.Boolean(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Prd_ProductionData", t => t.ProductionDataId_FK)
                .Index(t => t.ProductionDataId_FK);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Prd_ProductionData_Images", "ProductionDataId_FK", "dbo.Tb_Prd_ProductionData");
            DropIndex("dbo.Tb_Prd_ProductionData_Images", new[] { "ProductionDataId_FK" });
            DropTable("dbo.Tb_Prd_ProductionData_Images");
        }
    }
}
