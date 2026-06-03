namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_Bank_add_Code : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Bk_Bank", "Code", c => c.String(nullable: false, maxLength: 12));
            AddColumn("dbo.Tb_Cat_CompanySystemAlteration", "AutogenerateFolio_Banks", c => c.Boolean(nullable: false));
            AddColumn("dbo.Tb_Cat_CompanySystemAlteration", "FolioBank", c => c.Int());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cat_CompanySystemAlteration", "FolioBank");
            DropColumn("dbo.Tb_Cat_CompanySystemAlteration", "AutogenerateFolio_Banks");
            DropColumn("dbo.Tb_Bk_Bank", "Code");
        }
    }
}
