namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Trav_InvoiceFolio : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Trav_Invoice", "Folio", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Trav_Invoice", "Folio");
        }
    }
}
