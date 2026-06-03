namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class RelationPolAccount : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Tb_Pol_SyncPOLDetail", "IdCuentaContable", c => c.Int());
            CreateIndex("dbo.Tb_Pol_SyncPOLDetail", "IdCuentaContable");
            AddForeignKey("dbo.Tb_Pol_SyncPOLDetail", "IdCuentaContable", "dbo.Tb_Cat_Account", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Pol_SyncPOLDetail", "IdCuentaContable", "dbo.Tb_Cat_Account");
            DropIndex("dbo.Tb_Pol_SyncPOLDetail", new[] { "IdCuentaContable" });
            AlterColumn("dbo.Tb_Pol_SyncPOLDetail", "IdCuentaContable", c => c.Int(nullable: false));
        }
    }
}
