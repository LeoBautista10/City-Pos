namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CAG_Add_CatalogoRazonesCirculoCredito : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cre_Cat_CirculoCreditoRazones",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Razon = c.String(nullable: false, maxLength: 50),
                        Descripcion = c.String(nullable: false, maxLength: 200),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id);
            
            AddColumn("dbo.Tb_Cre_CirculoCreditoScoreRazones", "Cre_Cat_CC_Razones_FK", c => c.Int());
            CreateIndex("dbo.Tb_Cre_CirculoCreditoScoreRazones", "Cre_Cat_CC_Razones_FK");
            AddForeignKey("dbo.Tb_Cre_CirculoCreditoScoreRazones", "Cre_Cat_CC_Razones_FK", "dbo.Tb_Cre_Cat_CirculoCreditoRazones", "Id", cascadeDelete: true);
            DropColumn("dbo.Tb_Cre_CirculoCreditoScoreRazones", "Razon");
            DropColumn("dbo.Tb_Cre_CirculoCreditoScoreRazones", "Descripcion");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Tb_Cre_CirculoCreditoScoreRazones", "Descripcion", c => c.String());
            AddColumn("dbo.Tb_Cre_CirculoCreditoScoreRazones", "Razon", c => c.String());
            DropForeignKey("dbo.Tb_Cre_CirculoCreditoScoreRazones", "Cre_Cat_CC_Razones_FK", "dbo.Tb_Cre_Cat_CirculoCreditoRazones");
            DropIndex("dbo.Tb_Cre_CirculoCreditoScoreRazones", new[] { "Cre_Cat_CC_Razones_FK" });
            DropColumn("dbo.Tb_Cre_CirculoCreditoScoreRazones", "Cre_Cat_CC_Razones_FK");
            DropTable("dbo.Tb_Cre_Cat_CirculoCreditoRazones");
        }
    }
}
