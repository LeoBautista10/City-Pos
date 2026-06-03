namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class nombreArticulo_600_folioInicial_cliente_proveedor : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_CompanyStartFolio", "AutogenerateFolio_Customer", c => c.Boolean(nullable: false));
            AddColumn("dbo.Tb_Cat_CompanyStartFolio", "FolioCustomer", c => c.Int());
            AddColumn("dbo.Tb_Cat_CompanyStartFolio", "AutogenerateFolio_Provider", c => c.Boolean(nullable: false));
            AddColumn("dbo.Tb_Cat_CompanyStartFolio", "FolioProvider", c => c.Int());
            AlterColumn("dbo.Tb_Cat_Article", "Name", c => c.String(nullable: false, maxLength: 600));
            AlterColumn("dbo.Tb_Cat_Article", "Description", c => c.String(maxLength: 300));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Tb_Cat_Article", "Description", c => c.String(nullable: false, maxLength: 300));
            AlterColumn("dbo.Tb_Cat_Article", "Name", c => c.String(nullable: false, maxLength: 120));
            DropColumn("dbo.Tb_Cat_CompanyStartFolio", "FolioProvider");
            DropColumn("dbo.Tb_Cat_CompanyStartFolio", "AutogenerateFolio_Provider");
            DropColumn("dbo.Tb_Cat_CompanyStartFolio", "FolioCustomer");
            DropColumn("dbo.Tb_Cat_CompanyStartFolio", "AutogenerateFolio_Customer");
        }
    }
}
