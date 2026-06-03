namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CAG_Cre_OrdenesPago_OxxoPayCustomerId : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cre_OrdenDePago", "OxxoPayCustomerId", c => c.String(maxLength: 100));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cre_OrdenDePago", "OxxoPayCustomerId");
        }
    }
}
