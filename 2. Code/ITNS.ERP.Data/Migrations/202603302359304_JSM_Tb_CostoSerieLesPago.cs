namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_Tb_CostoSerieLesPago : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_CostoSerieLesPago",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Serie = c.String(maxLength: 300),
                        Costo = c.Decimal(nullable: false, precision: 18, scale: 6),
                    })
                .PrimaryKey(t => t.Id);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.Tb_CostoSerieLesPago");
        }
    }
}
