namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class TAL_Bit_Email_tb_cfd_manual : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_CFDI_Manual", "Email", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_CFDI_Manual", "Email");
        }
    }
}
