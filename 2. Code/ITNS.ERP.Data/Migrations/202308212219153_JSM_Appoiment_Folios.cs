namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_Appoiment_Folios : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Sv_Appoiment_Folios",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        AppoimentId_Fk = c.Int(nullable: false),
                        FoliosId_Fk = c.Int(nullable: false),
                        Ubication = c.String(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Sv_Appoiment", t => t.AppoimentId_Fk)
                .ForeignKey("dbo.Tb_Sv_Folios", t => t.FoliosId_Fk)
                .Index(t => t.AppoimentId_Fk)
                .Index(t => t.FoliosId_Fk);
            
            CreateTable(
                "dbo.Tb_Sv_Appoiment",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        NameCustomer = c.String(nullable: false, maxLength: 300),
                        Phone = c.String(nullable: false),
                        Email = c.String(nullable: false),
                        Direction = c.String(nullable: false),
                        Date = c.DateTime(nullable: false),
                        CompanyId_Fk = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_Company", t => t.CompanyId_Fk)
                .Index(t => t.CompanyId_Fk);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Sv_Appoiment_Folios", "FoliosId_Fk", "dbo.Tb_Sv_Folios");
            DropForeignKey("dbo.Tb_Sv_Appoiment_Folios", "AppoimentId_Fk", "dbo.Tb_Sv_Appoiment");
            DropForeignKey("dbo.Tb_Sv_Appoiment", "CompanyId_Fk", "dbo.Tb_Cat_Company");
            DropIndex("dbo.Tb_Sv_Appoiment", new[] { "CompanyId_Fk" });
            DropIndex("dbo.Tb_Sv_Appoiment_Folios", new[] { "FoliosId_Fk" });
            DropIndex("dbo.Tb_Sv_Appoiment_Folios", new[] { "AppoimentId_Fk" });
            DropTable("dbo.Tb_Sv_Appoiment");
            DropTable("dbo.Tb_Sv_Appoiment_Folios");
        }
    }
}
