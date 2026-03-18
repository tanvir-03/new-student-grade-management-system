using System;

namespace Application.Core.Repositories
{
    public interface IUnitOfWork : IDisposable
    {
        IStudentRepository StudentRepository { get; }
        bool Commit();
        void Rollback();
        void BeginTransaction();
        bool IsTransactionActive { get; }
    }
}
