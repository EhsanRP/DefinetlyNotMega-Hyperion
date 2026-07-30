using DefinitelyNotMega.Data;
using Microsoft.EntityFrameworkCore;
using Directory = System.IO.Directory;

namespace DefinitelyNotMega.Startup;


/*
 * Scans the root directory specified in appsettings.json on application startup.
 *
 * The scanner performs two operations:
 * 1. Discovers and stores all directories.
 * 2. Discovers supported files within those directories.
 *
 * To avoid duplicate data, each operation runs only if the corresponding
 * database table is empty.
*/
public class OnStartupFileScanner(
    IConfiguration configuration,
    ILogger<OnStartupFileScanner> logger,
    IServiceScopeFactory scopeFactory) : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        logger.LogInformation("Starting file index service");

        var scope = scopeFactory.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<HyperionDbContext>();

        if (!await context.DirectoryEntity.AnyAsync())
        {
            logger.LogInformation("Found no directory entity. Loading...");
            await LoadDirectories(context);
            logger.LogInformation("Directory entities loaded");
        }

        if (!await context.FilesEntity.AnyAsync())
        {
            logger.LogInformation("Found no File entity. Loading...");
            await LoadFiles(context);
            logger.LogInformation("File entities loaded");
        }

        logger.LogInformation("Ended file index service");
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        logger.LogInformation("File Scanner Stopped");
        return Task.CompletedTask;
    }

    private async Task LoadDirectories(HyperionDbContext context)
    {
        
        logger.LogInformation("Starting file index service");
        var storageDirectory = configuration.GetValue<string>("FilesPath");
        var directories = Directory.GetDirectories(storageDirectory!, "*.*", SearchOption.AllDirectories);

        var directoryEntityList = new List<DirectoryEntity>();
        foreach (var directory in directories)
        {
            var directoryEntity = new DirectoryEntity() { Path = directory };
            directoryEntityList.Add(directoryEntity);
        }

        await context.AddRangeAsync(directoryEntityList);
        await context.SaveChangesAsync();
    }

    private async Task LoadFiles(HyperionDbContext context)
    {
        var directoryEntityList = context.DirectoryEntity.ToList();

        var fileEntityList = new List<FileEntity>();
        foreach (var directoryEntity in directoryEntityList)
        {
            var directoryInfo = new DirectoryInfo(directoryEntity.Path);
            var fileList = directoryInfo.GetFiles();
            foreach (var fileInfo in fileList)
            {
                var fileType = fileInfo.Extension.ToLowerInvariant() switch
                {
                    ".mkv" or ".avi" => FileTypeEnum.Movie,
                    ".srt" => FileTypeEnum.Subtitle,
                    _ => (FileTypeEnum?)null
                };

                if (fileType is null)
                    continue;

                fileEntityList.Add(new FileEntity
                {
                    FileName = fileInfo.Name,
                    FileLengthLong = fileInfo.Length,
                    FilePath = fileInfo.FullName,
                    DirectoryEntityId = directoryEntity.Id,
                    DirectoryEntity = directoryEntity,
                    FileTypeEnum = fileType.Value
                });
            }
        }

        await context.AddRangeAsync(fileEntityList);
        await context.SaveChangesAsync();
    }
}