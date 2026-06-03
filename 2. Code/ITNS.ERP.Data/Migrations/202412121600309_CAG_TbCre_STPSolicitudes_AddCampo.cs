namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CAG_TbCre_STPSolicitudes_AddCampo : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cre_STPSolicitudes", "IdSTP", c => c.Single());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cre_STPSolicitudes", "IdSTP");
        }
    }
}
