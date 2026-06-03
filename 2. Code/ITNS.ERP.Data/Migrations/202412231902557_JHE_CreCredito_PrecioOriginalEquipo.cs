namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JHE_CreCredito_PrecioOriginalEquipo : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cre_Credito", "PrecioOriginalEquipo", c => c.Decimal(precision: 18, scale: 2));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cre_Credito", "PrecioOriginalEquipo");
        }
    }
}
