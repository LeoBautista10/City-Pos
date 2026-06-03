namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_ADD_FIELD_LogisticAcuse : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_SA_LogisticAcuse", "Box", c => c.Decimal(precision: 18, scale: 6));
            AddColumn("dbo.Tb_SA_LogisticAcuse", "Kg", c => c.Decimal(precision: 18, scale: 6));
            DropColumn("dbo.Tb_SA_LogisticAcuse", "Quantity");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Tb_SA_LogisticAcuse", "Quantity", c => c.Decimal(precision: 18, scale: 6));
            DropColumn("dbo.Tb_SA_LogisticAcuse", "Kg");
            DropColumn("dbo.Tb_SA_LogisticAcuse", "Box");
        }
    }
}
