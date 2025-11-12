using GameZone.Core.Domain.Entities;

namespace GameZone.Infrastructure.Data
{
    public static class SeedData
    {
        public static List<Category> LoadCategories() => new()
{
    new Category { Id = Guid.Parse("11111111-1111-1111-1111-111111111111"), Name = "Sports" },
    new Category { Id = Guid.Parse("22222222-2222-2222-2222-222222222222"), Name = "Action" },
    new Category { Id = Guid.Parse("33333333-3333-3333-3333-333333333333"), Name = "Adventure" },
    new Category { Id = Guid.Parse("44444444-4444-4444-4444-444444444444"), Name = "Racing" },
    new Category { Id = Guid.Parse("55555555-5555-5555-5555-555555555555"), Name = "Fighting" },
    new Category { Id = Guid.Parse("66666666-6666-6666-6666-666666666666"), Name = "Film" },
};


        // Method to load data for devices
        public static List<Device> LoadDevices() => new()
{
    new Device { Id = Guid.Parse("aaaaaaa1-0000-0000-0000-000000000001"), Name = "Playstation", Icon = "bi bi-playstation" },
    new Device { Id = Guid.Parse("aaaaaaa2-0000-0000-0000-000000000002"), Name = "xbox", Icon = "bi bi-xbox" },
    new Device { Id = Guid.Parse("aaaaaaa3-0000-0000-0000-000000000003"), Name = "Nintendo Switch", Icon = "bi  bi-nintendo-switch" },
    new Device { Id = Guid.Parse("aaaaaaa4-0000-0000-0000-000000000004"), Name = "pc", Icon = "bi bi-pc-display" },
};

    }
}
