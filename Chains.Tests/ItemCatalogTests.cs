using Chains.Data;
using Chains.Game;
using Chains.Game.Rules;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Chains.Tests;

public class ItemCatalogTests
{
    [Fact]
    public async Task Catalog_IsSeededIntoTheDatabase()
    {
        using var factory = new ChainsFactory();
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var names = await db.Items.OrderBy(i => i.Id).Select(i => i.Name).ToListAsync();

        Assert.Equal(ItemCatalog.All.OrderBy(i => i.Id).Select(i => i.Name), names);
    }

    [Fact]
    public void Ids_AreUniqueAndConsecutive()
    {
        var ids = ItemCatalog.All.Select(i => i.Id).Order().ToList();

        Assert.Equal(Enumerable.Range(1, ids.Count), ids);
    }

    [Fact]
    public void EveryItem_HasAPictureInTheClient()
    {
        var folder = Path.Combine(TestPaths.RepositoryRoot(), "Client", "src", "assets", "items");

        var missing = ItemCatalog.All
            .Where(i => !File.Exists(Path.Combine(folder, i.ImageKey + ".webp")))
            .Select(i => i.Name);

        Assert.Empty(missing);
    }

    [Fact]
    public void ImageKey_DefaultsToTheNameInKebabCase()
    {
        Assert.Equal("plate-sabatons", ItemFactory.ImageKeyFor("Plate Sabatons"));
        Assert.Equal("king-s-blade", ItemFactory.ImageKeyFor("  King's Blade "));
        Assert.Equal("shared", ItemFactory.Loot("Odd Rock", 1m, 1, imageKey: " shared ").ImageKey);
    }
}
