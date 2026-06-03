namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Add_TB_KPIS_Areas : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_KPIS_Areas",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false, maxLength: 25),
                        Description = c.String(maxLength: 500),
                        Active = c.Boolean(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id);
            
            AddColumn("dbo.Tb_KPIS_Parameters", "KPIS_AreasId_FK", c => c.Int(nullable: false));
            CreateIndex("dbo.Tb_KPIS_Parameters", "KPIS_AreasId_FK");
            AddForeignKey("dbo.Tb_KPIS_Parameters", "KPIS_AreasId_FK", "dbo.Tb_KPIS_Areas", "Id");
            DropColumn("dbo.Tb_Cat_Indicators", "RedValue");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Tb_Cat_Indicators", "RedValue", c => c.Decimal(nullable: false, precision: 18, scale: 2));
            DropForeignKey("dbo.Tb_KPIS_Parameters", "KPIS_AreasId_FK", "dbo.Tb_KPIS_Areas");
            DropIndex("dbo.Tb_KPIS_Parameters", new[] { "KPIS_AreasId_FK" });
            DropColumn("dbo.Tb_KPIS_Parameters", "KPIS_AreasId_FK");
            DropTable("dbo.Tb_KPIS_Areas");
        }
    }
}
