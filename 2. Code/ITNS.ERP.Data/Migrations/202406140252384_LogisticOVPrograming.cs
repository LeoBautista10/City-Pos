namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class LogisticOVPrograming : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_SA_LogisticOVProgram",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        SA_SaleId_FK = c.Int(nullable: false),
                        ProgramLoadDate = c.DateTime(nullable: false),
                        Carrier = c.String(),
                        Driver = c.String(),
                        Comment = c.String(),
                        Status = c.Int(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Tb_SA_Sale", t => t.SA_SaleId_FK)
                .ForeignKey("dbo.Tb_Admin_User", t => t.Created_User)
                .Index(t => t.SA_SaleId_FK)
                .Index(t => t.Created_User);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Tb_SA_LogisticOVProgram", "Created_User", "dbo.Tb_Admin_User");
            DropForeignKey("dbo.Tb_SA_LogisticOVProgram", "SA_SaleId_FK", "dbo.Tb_SA_Sale");
            DropIndex("dbo.Tb_SA_LogisticOVProgram", new[] { "Created_User" });
            DropIndex("dbo.Tb_SA_LogisticOVProgram", new[] { "SA_SaleId_FK" });
            DropTable("dbo.Tb_SA_LogisticOVProgram");
        }
    }
}
