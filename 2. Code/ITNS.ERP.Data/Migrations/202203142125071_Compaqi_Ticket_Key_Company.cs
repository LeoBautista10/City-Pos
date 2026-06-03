namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Compaqi_Ticket_Key_Company : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_Company", "Compaqi_Key", c => c.String(maxLength: 50));
            AddColumn("dbo.Tb_Cat_Company", "Ticket_Key", c => c.String(maxLength: 50));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cat_Company", "Ticket_Key");
            DropColumn("dbo.Tb_Cat_Company", "Compaqi_Key");
        }
    }
}
