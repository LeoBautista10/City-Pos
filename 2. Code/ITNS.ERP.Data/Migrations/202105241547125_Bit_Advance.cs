namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Bit_Advance : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_PP_Invoice", "Third_Parties", c => c.Boolean(nullable: false));
            AddColumn("dbo.Tb_PP_Invoice", "Advance", c => c.Boolean(nullable: false));
            AddColumn("dbo.Tb_PP_Invoice", "Warranty", c => c.Decimal(precision: 18, scale: 2));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_PP_Invoice", "Warranty");
            DropColumn("dbo.Tb_PP_Invoice", "Advance");
            DropColumn("dbo.Tb_PP_Invoice", "Third_Parties");
        }
    }
}
