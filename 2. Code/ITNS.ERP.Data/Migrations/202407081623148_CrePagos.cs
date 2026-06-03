namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CrePagos : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cre_Pagos",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        FechaPago = c.DateTime(nullable: false),
                        MontoPago = c.Decimal(nullable: false, precision: 18, scale: 6),
                        CanalPago = c.Int(nullable: false),
                        CreditoId_FK = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cre_Credito", t => t.CreditoId_FK)
                .Index(t => t.CreditoId_FK);
            
            AddColumn("dbo.Tb_Cre_Amortizacion", "SaldoPendienteCapital", c => c.Decimal(precision: 18, scale: 6));
            AddColumn("dbo.Tb_Cre_Amortizacion", "SaldoPendienteIntereses", c => c.Decimal(precision: 18, scale: 6));
            AddColumn("dbo.Tb_Cre_PagoAmortizacion", "PagoCobertura", c => c.Int(nullable: false));
            AddColumn("dbo.Tb_Cre_PagoAmortizacion", "PagoId_FK", c => c.Int(nullable: false));
            CreateIndex("dbo.Tb_Cre_PagoAmortizacion", "PagoId_FK");
            AddForeignKey("dbo.Tb_Cre_PagoAmortizacion", "PagoId_FK", "dbo.Tb_Cre_Pagos", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cre_PagoAmortizacion", "PagoId_FK", "dbo.Tb_Cre_Pagos");
            DropForeignKey("dbo.Tb_Cre_Pagos", "CreditoId_FK", "dbo.Tb_Cre_Credito");
            DropIndex("dbo.Tb_Cre_Pagos", new[] { "CreditoId_FK" });
            DropIndex("dbo.Tb_Cre_PagoAmortizacion", new[] { "PagoId_FK" });
            DropColumn("dbo.Tb_Cre_PagoAmortizacion", "PagoId_FK");
            DropColumn("dbo.Tb_Cre_PagoAmortizacion", "PagoCobertura");
            DropColumn("dbo.Tb_Cre_Amortizacion", "SaldoPendienteIntereses");
            DropColumn("dbo.Tb_Cre_Amortizacion", "SaldoPendienteCapital");
            DropTable("dbo.Tb_Cre_Pagos");
        }
    }
}
