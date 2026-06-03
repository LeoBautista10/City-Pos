namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_Paymenth_Add_Return_SA_POSId_FK : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_SA_POSPaymentsMethod", "Return_SA_POSId_FK", c => c.Int());
            CreateIndex("dbo.Tb_SA_POSPaymentsMethod", "Return_SA_POSId_FK");
            AddForeignKey("dbo.Tb_SA_POSPaymentsMethod", "Return_SA_POSId_FK", "dbo.Tb_SA_POS", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_SA_POSPaymentsMethod", "Return_SA_POSId_FK", "dbo.Tb_SA_POS");
            DropIndex("dbo.Tb_SA_POSPaymentsMethod", new[] { "Return_SA_POSId_FK" });
            DropColumn("dbo.Tb_SA_POSPaymentsMethod", "Return_SA_POSId_FK");
        }
    }
}
