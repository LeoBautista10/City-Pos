namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_CreditoSocioCOnvenios : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cre_SocioConvenios",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Cat_Cre_ConvenioId_FK = c.Int(nullable: false),
                        Cat_Cre_SocioId_FK = c.Int(nullable: false),
                        Active = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_Cre_Convenio", t => t.Cat_Cre_ConvenioId_FK)
                .ForeignKey("dbo.Tb_Cre_Socio", t => t.Cat_Cre_SocioId_FK)
                .Index(t => new { t.Cat_Cre_SocioId_FK, t.Cat_Cre_ConvenioId_FK }, unique: true);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_Cre_SocioConvenios", "Cat_Cre_SocioId_FK", "dbo.Tb_Cre_Socio");
            DropForeignKey("dbo.Tb_Cre_SocioConvenios", "Cat_Cre_ConvenioId_FK", "dbo.Tb_Cre_Convenio");
            DropIndex("dbo.Tb_Cre_SocioConvenios", new[] { "Cat_Cre_SocioId_FK", "Cat_Cre_ConvenioId_FK" });
            DropTable("dbo.Tb_Cre_SocioConvenios");
        }
    }
}
