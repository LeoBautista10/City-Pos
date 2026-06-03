namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class GMFM_MetaMapIdReferenciaOptionalMaxLenght : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Tb_Cre_MetaMapLog", "VerificationId", c => c.String(maxLength: 40));
            AlterColumn("dbo.Tb_Cre_MetaMapLog", "WorkFlowId", c => c.String(maxLength: 40));
            AlterColumn("dbo.Tb_Cre_MetaMapLog", "IdentityId", c => c.String(maxLength: 40));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Tb_Cre_MetaMapLog", "IdentityId", c => c.String(maxLength: 30));
            AlterColumn("dbo.Tb_Cre_MetaMapLog", "WorkFlowId", c => c.String(maxLength: 30));
            AlterColumn("dbo.Tb_Cre_MetaMapLog", "VerificationId", c => c.String(maxLength: 30));
        }
    }
}
