using Application.Core.Repositories;
using MySql.Data.MySqlClient;
using System;

namespace Infrastructure.Data.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly IDatabaseConfiguration _configuration;
        private MySqlConnection _connection;
        private MySqlTransaction _transaction;
        private IStudentRepository _studentRepository;

        public UnitOfWork(IDatabaseConfiguration configuration)
        {
            _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
        }

        public IStudentRepository StudentRepository
        {
            get
            {
                if (_studentRepository == null)
                {
                    _studentRepository = new StudentRepository(_configuration);
                }
                return _studentRepository;
            }
        }

        public bool IsTransactionActive => _transaction != null;

        public void BeginTransaction()
        {
            if (_connection == null)
            {
                _connection = new MySqlConnection(_configuration.GetConnectionString());
                _connection.Open();
            }

            if (_transaction == null)
            {
                _transaction = _connection.BeginTransaction();
            }
        }

        public bool Commit()
        {
            try
            {
                if (_transaction != null)
                {
                    _transaction.Commit();
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                Rollback();
                throw new InvalidOperationException("Transaction commit failed.", ex);
            }
            finally
            {
                _transaction?.Dispose();
                _transaction = null;
            }
        }

        public void Rollback()
        {
            try
            {
                _transaction?.Rollback();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Transaction rollback failed.", ex);
            }
            finally
            {
                _transaction?.Dispose();
                _transaction = null;
            }
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                try
                {
                    _transaction?.Rollback();
                    _transaction?.Dispose();
                }
                catch { }

                try
                {
                    _connection?.Close();
                    _connection?.Dispose();
                }
                catch { }
            }

            _transaction = null;
            _connection = null;
        }
    }
}
