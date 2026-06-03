namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_Re_ItemExpirationDate : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_RE_ReceptionItem", "ExpirationDate", c => c.DateTime());
            AddColumn("dbo.Tb_RE_ReceptionItem", "PackingDate", c => c.DateTime());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_RE_ReceptionItem", "PackingDate");
            DropColumn("dbo.Tb_RE_ReceptionItem", "ExpirationDate");
        }
    }
}
