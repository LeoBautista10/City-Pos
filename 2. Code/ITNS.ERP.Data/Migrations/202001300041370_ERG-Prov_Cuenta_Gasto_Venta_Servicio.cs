namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ERGProv_Cuenta_Gasto_Venta_Servicio : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_Provider", "Cat_Account_Expense_Id_FK", c => c.Int());
            AddColumn("dbo.Tb_SA_Sale", "Service", c => c.Boolean());
            CreateIndex("dbo.Tb_Cat_Provider", "Cat_Account_Expense_Id_FK");
            AddForeignKey("dbo.Tb_Cat_Provider", "Cat_Account_Expense_Id_FK", "dbo.Tb_Cat_Account", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cat_Provider", "Cat_Account_Expense_Id_FK", "dbo.Tb_Cat_Account");
            DropIndex("dbo.Tb_Cat_Provider", new[] { "Cat_Account_Expense_Id_FK" });
            DropColumn("dbo.Tb_SA_Sale", "Service");
            DropColumn("dbo.Tb_Cat_Provider", "Cat_Account_Expense_Id_FK");
        }
    }
}
