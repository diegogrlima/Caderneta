using Microsoft.EntityFrameworkCore;

namespace Caderneta.Infrastructure.Persistence;

public class CadernetaDbContext(DbContextOptions<CadernetaDbContext> options) : DbContext(options);