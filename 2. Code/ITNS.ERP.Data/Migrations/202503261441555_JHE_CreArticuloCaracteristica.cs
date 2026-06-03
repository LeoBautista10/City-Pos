namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JHE_CreArticuloCaracteristica : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cre_ArticuloCaracteristica",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        ArticuloId_FK = c.Int(nullable: false),
                        TipoProductoCaracteristicaId_FK = c.Int(nullable: false),
                        Valor = c.String(nullable: false, maxLength: 50),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.Tb_Cre_ArticuloCaracteristica");
        }
    }
}
