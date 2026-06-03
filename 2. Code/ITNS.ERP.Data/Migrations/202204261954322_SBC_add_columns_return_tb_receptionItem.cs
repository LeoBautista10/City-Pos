namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_add_columns_return_tb_receptionItem : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_RE_ReceptionItem", "Return", c => c.Decimal(precision: 18, scale: 6));
            AddColumn("dbo.Tb_RE_ReceptionItem", "DateReturn", c => c.DateTime());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_RE_ReceptionItem", "DateReturn");
            DropColumn("dbo.Tb_RE_ReceptionItem", "Return");
        }
    }
}
