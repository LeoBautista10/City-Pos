namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CAG_TbCre_DeleteCalifCirculo : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.Tb_Cre_Credito", "CirculoCredito_FK", "dbo.Tb_Cre_CirculoCredito");
            DropIndex("dbo.Tb_Cre_Credito", new[] { "CirculoCredito_FK" });
            DropColumn("dbo.Tb_Cre_Credito", "CirculoCredito_FK");
            DropColumn("dbo.Tb_Cre_Credito", "CalifCirculoCredito");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Tb_Cre_Credito", "CalifCirculoCredito", c => c.Decimal(precision: 18, scale: 2));
            AddColumn("dbo.Tb_Cre_Credito", "CirculoCredito_FK", c => c.Int());
            CreateIndex("dbo.Tb_Cre_Credito", "CirculoCredito_FK");
            AddForeignKey("dbo.Tb_Cre_Credito", "CirculoCredito_FK", "dbo.Tb_Cre_CirculoCredito", "Id", cascadeDelete: true);
        }
    }
}
