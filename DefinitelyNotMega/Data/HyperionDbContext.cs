using Microsoft.EntityFrameworkCore;

namespace DefinitelyNotMega.Data;

public class HyperionDbContext(DbContextOptions options) : DbContext(options)
{
    public DbSet<FileEntity> FilesEntity  { get; set; }
    public DbSet<DirectoryEntity> DirectoryEntity  { get; set; }
}