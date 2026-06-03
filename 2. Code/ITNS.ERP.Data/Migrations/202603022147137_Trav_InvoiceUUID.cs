namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Trav_InvoiceUUID : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Trav_Invoice", "UUID", c => c.String());
            AlterColumn("dbo.Tb_Trav_Invoice", "ProviderRFC", c => c.String());
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Tb_Trav_Invoice", "ProviderRFC", c => c.String(nullable: false));
            DropColumn("dbo.Tb_Trav_Invoice", "UUID");
        }
    }
}
