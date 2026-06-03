namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CAG_Cre_TbCre_AddNumCambiosFechaPago : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cre_Credito", "NumCambiosFechaPago", c => c.Int());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cre_Credito", "NumCambiosFechaPago");
        }
    }
}
