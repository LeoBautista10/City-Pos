namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_ReceptionCases : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_RE_ReceptionItem", "QtyCases", c => c.Int());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_RE_ReceptionItem", "QtyCases");
        }
    }
}
