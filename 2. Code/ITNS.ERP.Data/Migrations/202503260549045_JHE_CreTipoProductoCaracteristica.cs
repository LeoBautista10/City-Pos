namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JHE_CreTipoProductoCaracteristica : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cre_TipoProductoCaracteristica",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Nombre = c.String(nullable: false, maxLength: 25),
                        Descripcion = c.String(nullable: false, maxLength: 50),
                        TipoProductoId_FK = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.Tb_Cre_TipoProductoCaracteristica");
        }
    }
}
