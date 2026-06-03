namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_CHANGE_ISOPTINAL_CAMPOS_Tb_PerDiemFormat : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Tb_PerDiemFormat", "AccommodaAtionmount", c => c.Decimal(precision: 18, scale: 2));
            AlterColumn("dbo.Tb_PerDiemFormat", "TransportAmount", c => c.Decimal(precision: 18, scale: 2));
            AlterColumn("dbo.Tb_PerDiemFormat", "FoodAmount", c => c.Decimal(precision: 18, scale: 2));
            AlterColumn("dbo.Tb_PerDiemFormat", "TaxisAmount", c => c.Decimal(precision: 18, scale: 2));
            AlterColumn("dbo.Tb_PerDiemFormat", "TollboothAmount", c => c.Decimal(precision: 18, scale: 2));
            AlterColumn("dbo.Tb_PerDiemFormat", "CashAmount", c => c.Decimal(precision: 18, scale: 2));
            AlterColumn("dbo.Tb_PerDiemFormat", "TotalDepositAmount", c => c.Decimal(precision: 18, scale: 2));
            AlterColumn("dbo.Tb_PerDiemFormat", "ExtraAmount", c => c.Decimal(precision: 18, scale: 2));
            AlterColumn("dbo.Tb_PerDiemFormat", "TotalExpenditureProject", c => c.Decimal(precision: 18, scale: 2));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Tb_PerDiemFormat", "TotalExpenditureProject", c => c.Decimal(nullable: false, precision: 18, scale: 2));
            AlterColumn("dbo.Tb_PerDiemFormat", "ExtraAmount", c => c.Decimal(nullable: false, precision: 18, scale: 2));
            AlterColumn("dbo.Tb_PerDiemFormat", "TotalDepositAmount", c => c.Decimal(nullable: false, precision: 18, scale: 2));
            AlterColumn("dbo.Tb_PerDiemFormat", "CashAmount", c => c.Decimal(nullable: false, precision: 18, scale: 2));
            AlterColumn("dbo.Tb_PerDiemFormat", "TollboothAmount", c => c.Decimal(nullable: false, precision: 18, scale: 2));
            AlterColumn("dbo.Tb_PerDiemFormat", "TaxisAmount", c => c.Decimal(nullable: false, precision: 18, scale: 2));
            AlterColumn("dbo.Tb_PerDiemFormat", "FoodAmount", c => c.Decimal(nullable: false, precision: 18, scale: 2));
            AlterColumn("dbo.Tb_PerDiemFormat", "TransportAmount", c => c.Decimal(nullable: false, precision: 18, scale: 2));
            AlterColumn("dbo.Tb_PerDiemFormat", "AccommodaAtionmount", c => c.Decimal(nullable: false, precision: 18, scale: 2));
        }
    }
}
