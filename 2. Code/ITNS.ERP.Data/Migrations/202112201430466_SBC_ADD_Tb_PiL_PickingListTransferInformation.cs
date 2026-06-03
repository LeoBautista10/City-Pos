namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_ADD_Tb_PiL_PickingListTransferInformation : DbMigration
    {
        public override void Up()
        {

            CreateTable(
                "dbo.Tb_Cat_AutoTransporte",
                c => new
                {
                    Id = c.Int(nullable: false, identity: true),
                    Cat_CompanyId_FK = c.Int(nullable: false),
                    Sys_SAT_CPorte_TipoPermisoId_FK = c.Int(nullable: false),
                    NumPermiso = c.String(nullable: false, maxLength: 250),
                    Description = c.String(maxLength: 300),
                    Active = c.Boolean(nullable: false),
                    Created_User = c.Int(nullable: false),
                    Created_Date = c.DateTime(nullable: false),
                    Modified_User = c.Int(),
                    Modified_Date = c.DateTime(),
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cat_Company", t => t.Cat_CompanyId_FK)
                .ForeignKey("dbo.Tb_Sys_SAT_CPorte_TipoPermiso", t => t.Sys_SAT_CPorte_TipoPermisoId_FK)
                .Index(t => t.Cat_CompanyId_FK)
                .Index(t => t.Sys_SAT_CPorte_TipoPermisoId_FK);

            CreateTable(
                "dbo.Tb_PiL_PickingListTransferInformation",
                c => new
                    {
                        PickingListId_FK = c.Int(nullable: false),
                        AutoTransporteId_FK = c.Int(nullable: false),
                        IdentificacionVehicularId_FK = c.Int(nullable: false),
                        SeguroId_FK = c.Int(nullable: false),
                        RemolqueId_Fk = c.Int(nullable: false),
                        TiposFiguraTransporteId_FK = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.PickingListId_FK)
                .ForeignKey("dbo.Tb_Cat_AutoTransporte", t => t.AutoTransporteId_FK)
                .ForeignKey("dbo.Tb_Cat_IdentificacionVehicular", t => t.IdentificacionVehicularId_FK)
                .ForeignKey("dbo.Tb_Cat_Remolques", t => t.RemolqueId_Fk)
                .ForeignKey("dbo.Tb_Cat_Seguros", t => t.SeguroId_FK)
                .ForeignKey("dbo.Tb_Cat_TiposFigura", t => t.TiposFiguraTransporteId_FK)
                .ForeignKey("dbo.Tb_PiL_PickingList", t => t.PickingListId_FK)
                .Index(t => t.PickingListId_FK)
                .Index(t => t.AutoTransporteId_FK)
                .Index(t => t.IdentificacionVehicularId_FK)
                .Index(t => t.SeguroId_FK)
                .Index(t => t.RemolqueId_Fk)
                .Index(t => t.TiposFiguraTransporteId_FK);
        
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_PiL_PickingListTransferInformation", "PickingListId_FK", "dbo.Tb_PiL_PickingList");
            DropForeignKey("dbo.Tb_PiL_PickingListTransferInformation", "TiposFiguraTransporteId_FK", "dbo.Tb_Cat_TiposFigura");
            DropForeignKey("dbo.Tb_PiL_PickingListTransferInformation", "SeguroId_FK", "dbo.Tb_Cat_Seguros");
            DropForeignKey("dbo.Tb_PiL_PickingListTransferInformation", "RemolqueId_Fk", "dbo.Tb_Cat_Remolques");
            DropForeignKey("dbo.Tb_PiL_PickingListTransferInformation", "IdentificacionVehicularId_FK", "dbo.Tb_Cat_IdentificacionVehicular");
            DropForeignKey("dbo.Tb_PiL_PickingListTransferInformation", "AutoTransporteId_FK", "dbo.Tb_Cat_AutoTransporte");
            DropForeignKey("dbo.Tb_Cat_AutoTransporte", "Sys_SAT_CPorte_TipoPermisoId_FK", "dbo.Tb_Sys_SAT_CPorte_TipoPermiso");
            DropForeignKey("dbo.Tb_Cat_AutoTransporte", "Cat_CompanyId_FK", "dbo.Tb_Cat_Company");
            DropIndex("dbo.Tb_Cat_AutoTransporte", new[] { "Sys_SAT_CPorte_TipoPermisoId_FK" });
            DropIndex("dbo.Tb_Cat_AutoTransporte", new[] { "Cat_CompanyId_FK" });
            DropIndex("dbo.Tb_PiL_PickingListTransferInformation", new[] { "TiposFiguraTransporteId_FK" });
            DropIndex("dbo.Tb_PiL_PickingListTransferInformation", new[] { "RemolqueId_Fk" });
            DropIndex("dbo.Tb_PiL_PickingListTransferInformation", new[] { "SeguroId_FK" });
            DropIndex("dbo.Tb_PiL_PickingListTransferInformation", new[] { "IdentificacionVehicularId_FK" });
            DropIndex("dbo.Tb_PiL_PickingListTransferInformation", new[] { "AutoTransporteId_FK" });
            DropIndex("dbo.Tb_PiL_PickingListTransferInformation", new[] { "PickingListId_FK" });
            DropTable("dbo.Tb_Cat_AutoTransporte");
            DropTable("dbo.Tb_PiL_PickingListTransferInformation");
        }
    }
}
