namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class PesoEnPackingBox : DbMigration
    {
        public override void Up()
        {
            DropIndex("dbo.Tb_PB_PackingBox", new[] { "ProviderId_FK" });
            AddColumn("dbo.Tb_PB_PackingBox", "Weight", c => c.Decimal(precision: 18, scale: 6));
            AlterColumn("dbo.Tb_PB_PackingBox", "ProviderId_FK", c => c.Int());
            CreateIndex("dbo.Tb_PB_PackingBox", "ProviderId_FK");
        }
        
        public override void Down()
        {
            DropIndex("dbo.Tb_PB_PackingBox", new[] { "ProviderId_FK" });
            AlterColumn("dbo.Tb_PB_PackingBox", "ProviderId_FK", c => c.Int(nullable: false));
            DropColumn("dbo.Tb_PB_PackingBox", "Weight");
            CreateIndex("dbo.Tb_PB_PackingBox", "ProviderId_FK");
        }
    }
}
