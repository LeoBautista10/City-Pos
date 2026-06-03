namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_PerDiemFormat_Users : DbMigration
    {
        public override void Up()
        {
            DropIndex("dbo.Tb_PerDiemFormatTicket", new[] { "User_Id" });
            DropColumn("dbo.Tb_PerDiemFormatTicket", "Created_User");
            RenameColumn(table: "dbo.Tb_PerDiemFormatTicket", name: "User_Id", newName: "Created_User");
            AlterColumn("dbo.Tb_PerDiemFormatTicket", "Created_User", c => c.Int(nullable: false));
            CreateIndex("dbo.Tb_PerDiemFormatTicket", "Created_User");
        }
        
        public override void Down()
        {
            DropIndex("dbo.Tb_PerDiemFormatTicket", new[] { "Created_User" });
            AlterColumn("dbo.Tb_PerDiemFormatTicket", "Created_User", c => c.Int());
            RenameColumn(table: "dbo.Tb_PerDiemFormatTicket", name: "Created_User", newName: "User_Id");
            AddColumn("dbo.Tb_PerDiemFormatTicket", "Created_User", c => c.Int(nullable: false));
            CreateIndex("dbo.Tb_PerDiemFormatTicket", "User_Id");
        }
    }
}
