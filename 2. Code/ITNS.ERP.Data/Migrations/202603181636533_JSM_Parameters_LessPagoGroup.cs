namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_Parameters_LessPagoGroup : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cat_Parameters_LessPagoGroup",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Parameters_LessPagoId_Fk = c.Int(nullable: false),
                        Cat_BrandId_Fk = c.Int(),
                        PadlockValue = c.Decimal(nullable: false, precision: 18, scale: 6),
                        IsDefault = c.Boolean(nullable: false,defaultValue:false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_Brand", t => t.Cat_BrandId_Fk)
                .ForeignKey("dbo.Tb_Cat_Parameters_LessPago", t => t.Parameters_LessPagoId_Fk)
                .Index(t => new { t.Parameters_LessPagoId_Fk, t.Cat_BrandId_Fk }, unique: true);
            
            AddColumn("dbo.Tb_Cat_Parameters_LessPago", "NumberOfPadlock", c => c.Int(nullable: false));
            DropColumn("dbo.Tb_Cat_Parameters_LessPago", "PadlockValue");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Tb_Cat_Parameters_LessPago", "PadlockValue", c => c.Decimal(nullable: false, precision: 18, scale: 6));
            DropForeignKey("dbo.Tb_Cat_Parameters_LessPagoGroup", "Parameters_LessPagoId_Fk", "dbo.Tb_Cat_Parameters_LessPago");
            DropForeignKey("dbo.Tb_Cat_Parameters_LessPagoGroup", "Cat_BrandId_Fk", "dbo.Tb_Cat_Brand");
            DropIndex("dbo.Tb_Cat_Parameters_LessPagoGroup", new[] { "Parameters_LessPagoId_Fk", "Cat_BrandId_Fk" });
            DropColumn("dbo.Tb_Cat_Parameters_LessPago", "NumberOfPadlock");
            DropTable("dbo.Tb_Cat_Parameters_LessPagoGroup");
        }
    }
}
