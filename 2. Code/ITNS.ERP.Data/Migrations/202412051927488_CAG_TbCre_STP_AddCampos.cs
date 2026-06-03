namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CAG_TbCre_STP_AddCampos : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cre_STPSolicitudes", "Monto", c => c.Decimal(precision: 18, scale: 2));
            AddColumn("dbo.Tb_Cre_STPSolicitudes", "ClabeSTP", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cre_STPSolicitudes", "ClabeSTP");
            DropColumn("dbo.Tb_Cre_STPSolicitudes", "Monto");
        }
    }
}
