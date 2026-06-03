namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class RegionIV : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cat_Region",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Cat_CompanyId_FK = c.Int(nullable: false),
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
                .ForeignKey("dbo.Tb_Cat_Company", t => t.Cat_CompanyId_FK)
                .Index(t => new { t.Cat_CompanyId_FK, t.Code }, unique: true);
            
            AddColumn("dbo.Tb_Cat_IdentificacionVehicular", "Code", c => c.String(maxLength: 50));
            AddColumn("dbo.Tb_Cat_IdentificacionVehicular", "Name", c => c.String(maxLength: 300));
            AddColumn("dbo.Tb_Cat_IdentificacionVehicular", "Cat_RegionId_FK", c => c.Int());
            CreateIndex("dbo.Tb_Cat_IdentificacionVehicular", "Cat_RegionId_FK");
            AddForeignKey("dbo.Tb_Cat_IdentificacionVehicular", "Cat_RegionId_FK", "dbo.Tb_Cat_Region", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cat_IdentificacionVehicular", "Cat_RegionId_FK", "dbo.Tb_Cat_Region");
            DropForeignKey("dbo.Tb_Cat_Region", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropIndex("dbo.Tb_Cat_Region", new[] { "Cat_CompanyId_FK", "Code" });
            DropIndex("dbo.Tb_Cat_IdentificacionVehicular", new[] { "Cat_RegionId_FK" });
            DropColumn("dbo.Tb_Cat_IdentificacionVehicular", "Cat_RegionId_FK");
            DropColumn("dbo.Tb_Cat_IdentificacionVehicular", "Name");
            DropColumn("dbo.Tb_Cat_IdentificacionVehicular", "Code");
            DropTable("dbo.Tb_Cat_Region");
        }
    }
}
