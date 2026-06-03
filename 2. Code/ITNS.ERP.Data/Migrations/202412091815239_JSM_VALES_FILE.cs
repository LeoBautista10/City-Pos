namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_VALES_FILE : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Val_ValesFile",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Tb_Val_ValesId_Fk = c.Int(nullable: false),
                        Name = c.String(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Val_Vales", t => t.Tb_Val_ValesId_Fk)
                .Index(t => t.Tb_Val_ValesId_Fk);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Val_ValesFile", "Tb_Val_ValesId_Fk", "dbo.Tb_Val_Vales");
            DropIndex("dbo.Tb_Val_ValesFile", new[] { "Tb_Val_ValesId_Fk" });
            DropTable("dbo.Tb_Val_ValesFile");
        }
    }
}
