using AutoDealer.Domain.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutoDealer.Data
{
    public class UnitOfWork : IUnitOfWork, IDisposable
    {
        private readonly DealerDbContext _context;
        

        public UnitOfWork(DealerDbContext context)
        {
            _context = context;
        }
        
        public async Task<int> CommitAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
