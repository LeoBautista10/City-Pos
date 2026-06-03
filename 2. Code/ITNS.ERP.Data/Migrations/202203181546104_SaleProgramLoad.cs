namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SaleProgramLoad : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_WHS_Warehouse", "Cat_RegionId_FK", c => c.Int());
            AddColumn("dbo.Tb_SA_Sale", "ProgramLoadDate", c => c.DateTime());
            AddColumn("dbo.Tb_SA_Sale", "Cat_IdentificacionVehicularId_FK", c => c.Int());
            AddColumn("dbo.Tb_SA_Sale", "PLUser", c => c.Int());
            AddColumn("dbo.Tb_SA_Sale", "PLDate", c => c.DateTime());
            AddColumn("dbo.Tb_Cat_IdentificacionVehicular", "Max_Load", c => c.Decimal(precision: 18, scale: 6));
            CreateIndex("dbo.Tb_WHS_Warehouse", "Cat_RegionId_FK");
            CreateIndex("dbo.Tb_SA_Sale", "Cat_IdentificacionVehicularId_FK");
            CreateIndex("dbo.Tb_SA_Sale", "PLUser");
            AddForeignKey("dbo.Tb_SA_Sale", "Cat_IdentificacionVehicularId_FK", "dbo.Tb_Cat_IdentificacionVehicular", "Id");
            AddForeignKey("dbo.Tb_SA_Sale", "PLUser", "dbo.Tb_Admin_User", "Id");
            AddForeignKey("dbo.Tb_WHS_Warehouse", "Cat_RegionId_FK", "dbo.Tb_Cat_Region", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_WHS_Warehouse", "Cat_RegionId_FK", "dbo.Tb_Cat_Region");
            DropForeignKey("dbo.Tb_SA_Sale", "PLUser", "dbo.Tb_Admin_User");
            DropForeignKey("dbo.Tb_SA_Sale", "Cat_IdentificacionVehicularId_FK", "dbo.Tb_Cat_IdentificacionVehicular");
            DropIndex("dbo.Tb_SA_Sale", new[] { "PLUser" });
            DropIndex("dbo.Tb_SA_Sale", new[] { "Cat_IdentificacionVehicularId_FK" });
            DropIndex("dbo.Tb_WHS_Warehouse", new[] { "Cat_RegionId_FK" });
            DropColumn("dbo.Tb_Cat_IdentificacionVehicular", "Max_Load");
            DropColumn("dbo.Tb_SA_Sale", "PLDate");
            DropColumn("dbo.Tb_SA_Sale", "PLUser");
            DropColumn("dbo.Tb_SA_Sale", "Cat_IdentificacionVehicularId_FK");
            DropColumn("dbo.Tb_SA_Sale", "ProgramLoadDate");
            DropColumn("dbo.Tb_WHS_Warehouse", "Cat_RegionId_FK");
        }
    }
}
