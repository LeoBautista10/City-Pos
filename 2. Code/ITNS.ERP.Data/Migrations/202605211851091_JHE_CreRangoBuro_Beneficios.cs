namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JHE_CreRangoBuro_Beneficios : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cre_ProdRangoBuro", "Profit", c => c.Decimal(nullable: false, precision: 18, scale: 6));
            AddColumn("dbo.Tb_Cre_ProdRangoBuro", "Interest", c => c.Decimal(nullable: false, precision: 18, scale: 6));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cre_ProdRangoBuro", "Interest");
            DropColumn("dbo.Tb_Cre_ProdRangoBuro", "Profit");
        }
    }
}
