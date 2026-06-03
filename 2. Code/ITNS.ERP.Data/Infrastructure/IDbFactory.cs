using System;

namespace ITNS.ERP.Data.Infrastructure
{
    public interface IDbFactory : IDisposable
    {
        ERPContext Init();
    }
}
