namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Add_columnFOlioImmex_Tb_Company : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_CompanyStartFolio", "FolioImmex", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cat_CompanyStartFolio", "FolioImmex");
        }
    }
}
