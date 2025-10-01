using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutoDealer.Domain.Contracts
{
    public interface IUnitOfWork
    {
        Task<int> CommitAsync();
    }
}
