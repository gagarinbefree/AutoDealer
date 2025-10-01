using Microsoft.EntityFrameworkCore;
using AutoDealer.Domain.Repositories;

namespace AutoDealer.Data
{
    public class Repository<TEntity> : IRepository<TEntity> where TEntity : class
    {
        protected readonly DbContext _context;

        public Repository(DbContext context)
        {
            _context = context;
        }
    }
}