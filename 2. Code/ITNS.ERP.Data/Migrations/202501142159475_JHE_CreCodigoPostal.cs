namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JHE_CreCodigoPostal : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cre_CodigoPostal",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        CodigoPostal = c.Int(nullable: false),
                        ColoniaId = c.Int(nullable: false),
                        ColoniaNombre = c.String(nullable: false, maxLength: 500),
                        Cat_CityId_FK = c.Int(),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_City", t => t.Cat_CityId_FK)
                .Index(t => t.Cat_CityId_FK);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cre_CodigoPostal", "Cat_CityId_FK", "dbo.Tb_Cat_City");
            DropIndex("dbo.Tb_Cre_CodigoPostal", new[] { "Cat_CityId_FK" });
            DropTable("dbo.Tb_Cre_CodigoPostal");
        }
    }
}
