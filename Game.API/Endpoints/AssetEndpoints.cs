using Game.Core.Interfaces;
using Microsoft.AspNetCore.StaticFiles;

namespace Game.API.Endpoints;

//TODO: v build scripte prekopirovat assety cp -r Frontend/public/assets Game.Core/assets/

public static class AssetEndpoints
{
    public static void MapAssetEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/assets", (IWebHostEnvironment env) =>
        {
            var assetsPath = Path.Combine(env.ContentRootPath, "..", "Game.Core", "Assets");

            if (!Directory.Exists(assetsPath)) return Results.NotFound($"Assets directory not found - {env.ContentRootPath}");

            var assetCategories = new Dictionary<string, List<string>>();
            var contentTypeProvider = new FileExtensionContentTypeProvider();

            foreach (var dir in Directory.GetDirectories(assetsPath))
            {
                var folderName = Path.GetFileName(dir);
                var files = Directory.GetFiles(dir)
                    .Where(file =>
                    {
                        var ext = Path.GetExtension(file);
                        return new[] { ".png", ".jpg", ".jpeg", ".gif", ".webp", ".obj", ".json" }
                            .Contains(ext.ToLower());
                    })
                    .Select(file => $"/assets/{folderName}/{Path.GetFileName(file)}")
                    .ToList();
                assetCategories[folderName] = files;
            }

            return Results.Ok(assetCategories);
        });
    }
}