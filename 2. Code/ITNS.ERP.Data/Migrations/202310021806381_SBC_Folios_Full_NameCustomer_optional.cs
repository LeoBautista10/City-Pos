namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_Folios_Full_NameCustomer_optional : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Tb_Sv_Folios", "Full_NameCustomer", c => c.String(maxLength: 300));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Tb_Sv_Folios", "Full_NameCustomer", c => c.String(nullable: false, maxLength: 300));
        }
    }
}
