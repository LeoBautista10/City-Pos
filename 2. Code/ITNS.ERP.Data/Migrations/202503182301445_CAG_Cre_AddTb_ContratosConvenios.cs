namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CAG_Cre_AddTb_ContratosConvenios : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cre_ContratosConvenios",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        NombreConvenio = c.String(nullable: false, maxLength: 100),
                        Cre_ConvenioId_FK = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cre_Convenio", t => t.Cre_ConvenioId_FK)
                .Index(t => t.Cre_ConvenioId_FK);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cre_ContratosConvenios", "Cre_ConvenioId_FK", "dbo.Tb_Cre_Convenio");
            DropIndex("dbo.Tb_Cre_ContratosConvenios", new[] { "Cre_ConvenioId_FK" });
            DropTable("dbo.Tb_Cre_ContratosConvenios");
        }
    }
}
