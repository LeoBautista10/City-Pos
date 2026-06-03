namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_TB_Company_add_changePassword : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_CompanySystemAlteration", "ChangePasswordsFromTimeToTime", c => c.Boolean(nullable: false));
            AddColumn("dbo.Tb_Cat_CompanySystemAlteration", "NumberOfDaysToChangePassword", c => c.Int());
            AddColumn("dbo.Tb_Cat_CompanySystemAlteration", "LastPasswordUpdateDate", c => c.DateTime());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cat_CompanySystemAlteration", "LastPasswordUpdateDate");
            DropColumn("dbo.Tb_Cat_CompanySystemAlteration", "NumberOfDaysToChangePassword");
            DropColumn("dbo.Tb_Cat_CompanySystemAlteration", "ChangePasswordsFromTimeToTime");
        }
    }
}
