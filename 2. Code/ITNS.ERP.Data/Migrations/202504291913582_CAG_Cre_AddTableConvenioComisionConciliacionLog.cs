namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CAG_Cre_AddTableConvenioComisionConciliacionLog : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cre_ConvenioComisionConciliacionLog",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Info = c.String(nullable: false),
                        Fecha = c.DateTime(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id);
            
            AddColumn("dbo.Tb_Cre_Socio", "Email", c => c.String(maxLength: 100));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cre_Socio", "Email");
            DropTable("dbo.Tb_Cre_ConvenioComisionConciliacionLog");
        }
    }
}
