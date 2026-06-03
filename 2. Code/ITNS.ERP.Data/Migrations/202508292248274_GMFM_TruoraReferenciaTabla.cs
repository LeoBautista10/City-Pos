namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class GMFM_TruoraReferenciaTabla : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cre_TruoraReferencia",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        ProcessId = c.String(nullable: false, maxLength: 150),
                        ProcessStatus = c.String(maxLength: 150),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.Tb_Cre_TruoraReferencia");
        }
    }
}
