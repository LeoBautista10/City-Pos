namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ERGCompania_Prefijo_Transferencia_Masiva : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_CompanyStartFolio", "MassTransfer", c => c.Int(nullable: false));
            AddColumn("dbo.Tb_Cat_CompanyStartFolio", "PrefixMassTransfer", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cat_CompanyStartFolio", "PrefixMassTransfer");
            DropColumn("dbo.Tb_Cat_CompanyStartFolio", "MassTransfer");
        }
    }
}
