using System.IO;
using Serilog;

namespace DevPulseBuddy.Core.Infrastructure;

public class BackupService
{
    private readonly string _dbPath;
    private readonly string _backupDir;

    public BackupService(string dbPath)
    {
        _dbPath = dbPath;
        _backupDir = Path.Combine(Path.GetDirectoryName(dbPath)!, "backups");
        Directory.CreateDirectory(_backupDir);
    }

    public string CreateBackup()
    {
        var name = $"devpulse-backup-{DateTime.Now:yyyyMMdd-HHmmss}.db";
        var dest = Path.Combine(_backupDir, name);
        File.Copy(_dbPath, dest, overwrite: false);
        Log.Information("Database backup created: {Path}", dest);
        return dest;
    }

    public void RestoreFromBackup(string backupPath)
    {
        if (!File.Exists(backupPath))
            throw new FileNotFoundException("Backup file not found.", backupPath);

        var temp = _dbPath + ".restore-tmp";
        File.Copy(_dbPath, temp, overwrite: true);
        try
        {
            File.Copy(backupPath, _dbPath, overwrite: true);
            File.Delete(temp);
            Log.Information("Database restored from: {Path}", backupPath);
        }
        catch
        {
            File.Copy(temp, _dbPath, overwrite: true);
            File.Delete(temp);
            throw;
        }
    }

    public IEnumerable<string> ListBackups()
    {
        return Directory.EnumerateFiles(_backupDir, "*.db")
            .OrderByDescending(File.GetCreationTime);
    }
}
