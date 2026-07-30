namespace DefinitelyNotMega.Data;

public class FileEntity
{
    public int Id { get; set; }
    public string FileName { get; set; } = string.Empty;
    public long FileLengthLong { get; set; } 
    public string FilePath { get; set; } = string.Empty;
    public FileTypeEnum FileTypeEnum { get; set; }
    
    public int DirectoryEntityId { get; set; }
    public required DirectoryEntity DirectoryEntity { get; set; }
}