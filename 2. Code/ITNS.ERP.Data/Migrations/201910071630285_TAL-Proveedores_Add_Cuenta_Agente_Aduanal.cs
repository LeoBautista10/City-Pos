namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class TALProveedores_Add_Cuenta_Agente_Aduanal : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_Provider", "Cat_Account_AA_Id_FK", c => c.Int());
            CreateIndex("dbo.Tb_Cat_Provider", "Cat_Account_AA_Id_FK");
            AddForeignKey("dbo.Tb_Cat_Provider", "Cat_Account_AA_Id_FK", "dbo.Tb_Cat_Account", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cat_Provider", "Cat_Account_AA_Id_FK", "dbo.Tb_Cat_Account");
            DropIndex("dbo.Tb_Cat_Provider", new[] { "Cat_Account_AA_Id_FK" });
            DropColumn("dbo.Tb_Cat_Provider", "Cat_Account_AA_Id_FK");
        }
    }
}
