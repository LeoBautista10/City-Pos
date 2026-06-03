namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CAG_HeyDATRConfig_AddCampoEncrypt : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_HeyBank_DATR_Config", "Encrypt", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_HeyBank_DATR_Config", "Encrypt");
        }
    }
}
