using System;
using System.Threading.Tasks;
using Infrastructure.Data;
using Infrastructure.Repositories;
using Domain;

namespace Infrastructure
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;
      

        public UnitOfWork(ApplicationDbContext context
                          )
        {
            _context = context;
           
        }

        public async Task<int> SaveChangesAsync()
            => await _context.SaveChangesAsync();

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}

