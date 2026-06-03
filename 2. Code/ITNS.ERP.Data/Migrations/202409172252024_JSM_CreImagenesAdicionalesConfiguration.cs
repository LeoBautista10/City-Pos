namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_CreImagenesAdicionalesConfiguration : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cre_ImagenesAdicionales",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Referencia = c.String(maxLength: 100),
                        ReferenciaUsada = c.Boolean(nullable: false,defaultValue:false),
                        ImagenTag = c.String(maxLength: 100),
                        ImagenReferencia = c.String(maxLength: 200),
                        HoraLimite = c.DateTime(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Admin_User", t => t.Created_User)
                .Index(t => t.Created_User);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cre_ImagenesAdicionales", "Created_User", "dbo.Tb_Admin_User");
            DropIndex("dbo.Tb_Cre_ImagenesAdicionales", new[] { "Created_User" });
            DropTable("dbo.Tb_Cre_ImagenesAdicionales");
        }
    }
}
