namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Add_tbs_taxes : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cat_TaxClass",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Code = c.String(nullable: false, maxLength: 20),
                        Name = c.String(nullable: false, maxLength: 120),
                        Description = c.String(maxLength: 300),
                        Active = c.Boolean(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .Index(t => t.Code, unique: true);
            
            CreateTable(
                "dbo.Tb_Cat_ValueTaxes",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Code = c.String(nullable: false, maxLength: 20),
                        Name = c.String(nullable: false, maxLength: 120),
                        Description = c.String(maxLength: 300),
                        Active = c.Boolean(nullable: false),
                        TaxesId_FK = c.Int(nullable: false),
                        TaxClassId_FK = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_TaxClass", t => t.TaxClassId_FK)
                .ForeignKey("dbo.Tb_Cat_Taxes", t => t.TaxesId_FK)
                .Index(t => t.Code, unique: true)
                .Index(t => t.TaxesId_FK)
                .Index(t => t.TaxClassId_FK);
            
            CreateTable(
                "dbo.Tb_Cat_Taxes",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Code = c.String(nullable: false, maxLength: 20),
                        Name = c.String(nullable: false, maxLength: 120),
                        Description = c.String(maxLength: 300),
                        Active = c.Boolean(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .Index(t => t.Code, unique: true);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cat_ValueTaxes", "TaxesId_FK", "dbo.Tb_Cat_Taxes");
            DropForeignKey("dbo.Tb_Cat_ValueTaxes", "TaxClassId_FK", "dbo.Tb_Cat_TaxClass");
            DropIndex("dbo.Tb_Cat_Taxes", new[] { "Code" });
            DropIndex("dbo.Tb_Cat_ValueTaxes", new[] { "TaxClassId_FK" });
            DropIndex("dbo.Tb_Cat_ValueTaxes", new[] { "TaxesId_FK" });
            DropIndex("dbo.Tb_Cat_ValueTaxes", new[] { "Code" });
            DropIndex("dbo.Tb_Cat_TaxClass", new[] { "Code" });
            DropTable("dbo.Tb_Cat_Taxes");
            DropTable("dbo.Tb_Cat_ValueTaxes");
            DropTable("dbo.Tb_Cat_TaxClass");
        }
    }
}
