namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_Tb_Cat_Article_NameUs_300_length : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Tb_Cat_Article", "NameUS", c => c.String(maxLength: 300));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Tb_Cat_Article", "NameUS", c => c.String(maxLength: 120));
        }
    }
}
