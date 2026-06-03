namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_Tb_IdentificacionVechicular_add_FK_Seguros : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_IdentificacionVehicular", "Cat_SegurosId_FK", c => c.Int(nullable: false));
            CreateIndex("dbo.Tb_Cat_IdentificacionVehicular", "Cat_SegurosId_FK");
            AddForeignKey("dbo.Tb_Cat_IdentificacionVehicular", "Cat_SegurosId_FK", "dbo.Tb_Cat_Seguros", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cat_IdentificacionVehicular", "Cat_SegurosId_FK", "dbo.Tb_Cat_Seguros");
            DropIndex("dbo.Tb_Cat_IdentificacionVehicular", new[] { "Cat_SegurosId_FK" });
            DropColumn("dbo.Tb_Cat_IdentificacionVehicular", "Cat_SegurosId_FK");
        }
    }
}
