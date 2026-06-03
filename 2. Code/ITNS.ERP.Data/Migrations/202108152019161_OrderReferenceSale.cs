namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class OrderReferenceSale : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_SA_Sale", "OrderReference", c => c.Boolean(nullable: false));
            AddColumn("dbo.Tb_SA_Sale", "PursherOrderId_FK", c => c.Int());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_SA_Sale", "PursherOrderId_FK");
            DropColumn("dbo.Tb_SA_Sale", "OrderReference");
        }
    }
}
