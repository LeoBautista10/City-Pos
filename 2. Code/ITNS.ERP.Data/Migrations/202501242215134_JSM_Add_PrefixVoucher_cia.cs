namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_Add_PrefixVoucher_cia : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_CompanyStartFolio", "Voucher", c => c.Int());
            AddColumn("dbo.Tb_Cat_CompanyStartFolio", "PrefixVoucher", c => c.String(maxLength: 3));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cat_CompanyStartFolio", "PrefixVoucher");
            DropColumn("dbo.Tb_Cat_CompanyStartFolio", "Voucher");
        }
    }
}
