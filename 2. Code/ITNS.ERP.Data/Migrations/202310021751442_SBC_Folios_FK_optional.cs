namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_Folios_FK_optional : DbMigration
    {
        public override void Up()
        {
            DropIndex("dbo.Tb_Sv_Folios", new[] { "ChannelId_FK" });
            DropIndex("dbo.Tb_Sv_Folios", new[] { "Type_ServiceId_FK" });
            AlterColumn("dbo.Tb_Sv_Folios", "ChannelId_FK", c => c.Int());
            AlterColumn("dbo.Tb_Sv_Folios", "Type_ServiceId_FK", c => c.Int());
            CreateIndex("dbo.Tb_Sv_Folios", "ChannelId_FK");
            CreateIndex("dbo.Tb_Sv_Folios", "Type_ServiceId_FK");
        }
        
        public override void Down()
        {
            DropIndex("dbo.Tb_Sv_Folios", new[] { "Type_ServiceId_FK" });
            DropIndex("dbo.Tb_Sv_Folios", new[] { "ChannelId_FK" });
            AlterColumn("dbo.Tb_Sv_Folios", "Type_ServiceId_FK", c => c.Int(nullable: false));
            AlterColumn("dbo.Tb_Sv_Folios", "ChannelId_FK", c => c.Int(nullable: false));
            CreateIndex("dbo.Tb_Sv_Folios", "Type_ServiceId_FK");
            CreateIndex("dbo.Tb_Sv_Folios", "ChannelId_FK");
        }
    }
}
