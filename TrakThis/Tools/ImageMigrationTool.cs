using System.Diagnostics;
using Microsoft.EntityFrameworkCore;

public class ImageMigrationTool
{
    public async Task MigrateImagePaths(AppDbContext context, IWebHostEnvironment env)
    {
        var items = await context.ListItems.Include(i => i.OwningList)
            .ThenInclude(l => l.Owner)
            .ToListAsync();

        foreach (var item in items)
        {
            try
            {

                if (string.IsNullOrEmpty(item.ImageFilePath)) continue;

                string oldPath = Path.Combine(env.WebRootPath, item.ImageFilePath.TrimStart('/'));

                if (!System.IO.File.Exists(oldPath)) continue;

                string fileName = Path.GetFileName(oldPath);
                string username = item.OwningList!.Owner!.username;
                string newRelativePath = $"/img/List/{username}/{item.OwningList.Name}/{fileName}";
                string newPath = Path.Combine(env.WebRootPath, newRelativePath.TrimStart('/'));

                Directory.CreateDirectory(Path.GetDirectoryName(newPath)!);

                System.IO.File.Move(oldPath, newPath);
                item.ImageFilePath = newRelativePath;
                context.ListItems.Update(item);
                Console.WriteLine($"SUCESSO: {username} em {item.OwningList.Name}");
            }
            catch (Exception e)
            {
                Console.WriteLine($"ERRO: {e.ToString()}");
            }
        }

        var lists = await context.Lists.Include(l => l.Owner).ToListAsync();

        foreach (var list in lists)
        {
            try
            {

                if (string.IsNullOrEmpty(list.ImageFilePath)) continue;

                string oldPath = Path.Combine(env.WebRootPath, list.ImageFilePath.TrimStart('/'));

                if (!System.IO.File.Exists(oldPath)) continue;

                string fileName = Path.GetFileName(oldPath);
                string username = list.Owner!.username;
                string newRelativePath = $"/img/List/{username}/{list.Name}/{fileName}";
                string newPath = Path.Combine(env.WebRootPath, newRelativePath.TrimStart('/'));

                Directory.CreateDirectory(Path.GetDirectoryName(newPath)!);

                System.IO.File.Move(oldPath, newPath);
                list.ImageFilePath = newRelativePath;
                context.Lists.Update(list);
                Console.WriteLine($"SUCESSO: {username} em {list.Name}");
            }
            catch (Exception e)
            {
                Console.WriteLine($"ERRO: {e.ToString()}");
            }
        }

        await context.SaveChangesAsync();
    }
}