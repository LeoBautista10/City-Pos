 
namespace ITNS.ERP.Data.Infrastructure
{
    public class DbFactory : Disposable, IDbFactory
    {
        ERPContext dbContext;

        public ERPContext Init()
        {
            return dbContext ?? (dbContext = new ERPContext());
        }

        protected override void DisposeCore()
        {
            if (dbContext != null)
                dbContext.Dispose();
        }
    }
}
