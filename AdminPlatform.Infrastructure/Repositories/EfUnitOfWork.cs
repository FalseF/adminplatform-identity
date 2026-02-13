using AdminPlatform.Identity.Application.Interfaces.IServices;
using AdminPlatform.Identity.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdminPlatform.Identity.Infrastructure.Repositories;

public class EfUnitOfWork : IUnitOfWork
{
    private readonly AdminPlatformDbContext _context;

    public EfUnitOfWork(AdminPlatformDbContext context)
    {
        _context = context;
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}

