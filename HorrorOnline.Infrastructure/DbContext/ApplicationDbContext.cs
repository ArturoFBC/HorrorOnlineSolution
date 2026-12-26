using HorrorOnline.Core.Domain.Entities;
using HorrorOnline.Core.Domain.Entities.IdentityEntities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Reflection;
using System.Text.Json;

namespace HorrorOnline.Infrastructure.DbContext
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, Guid>
    {
        public virtual DbSet<Story> Stories { get; set; }

        public virtual DbSet<Tag> Tags { get; set; }

        public virtual DbSet<Review> Reviews { get; set; }

        public virtual DbSet<BookMark> BookMarks { get; set; }

        public ApplicationDbContext(DbContextOptions options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Story>().ToTable(nameof(Stories));
            builder.Entity<Tag>().ToTable(nameof(Tags));
            builder.Entity<Review>() .ToTable(nameof(Reviews));
            builder.Entity<BookMark>().ToTable(nameof(BookMarks));

            SeedData(builder);

            //Table Relations
            builder.Entity<Story>(story =>
            {
                story.HasOne(story => story.Author)
                .WithMany(user => user.Stories)
                .HasForeignKey(story => story.AuthorId);

                story.HasMany(story => story.Tags)
                .WithMany(tag => tag.Stories)
                .UsingEntity<StoryTag>();

                story.HasMany(story => story.Reviews)
                .WithOne(review => review.Story).HasForeignKey(review => review.ReviewId);

                story.HasMany(story => story.BookMarks)
                .WithOne(bm => bm.Story).HasForeignKey(bm => bm.StoryId);
            });

            builder.Entity<Review>(review =>
            {
                review.HasOne(review => review.Author)
                .WithMany(user => user.Reviews).HasForeignKey(review => review.AuthorId);
            });

            builder.Entity<BookMark>(bm =>
            {
                bm.HasOne(bm => bm.Story)
                .WithMany(story => story.BookMarks)
                .HasForeignKey(bm => bm.StoryId);

                bm.HasOne(bm => bm.User)
                .WithMany(user => user.BookMarks)
                .HasForeignKey(bm => bm.UserId);
            });
        }

        private static void SeedData(ModelBuilder modelBuilder)
        {
            //Seed data comes from JSON files embedded in this assembly (SeedData/*.json),
            //so it does not depend on the process working directory.
            DeserializeFromEmbeddedJson<Tag>("tags.json", modelBuilder);

            List<Story> stories = DeserializeFromEmbeddedJson<Story>("stories.json");

            foreach (Story story in stories)
            {
                story.Text = story.Text?.Replace("\\n", "\n");
                modelBuilder.Entity<Story>().HasData(story);
            }

            DeserializeFromEmbeddedJson<StoryTag>("storyTag.json", modelBuilder);

            DeserializeFromEmbeddedJson<ApplicationUser>("users.json", modelBuilder);
        }

        private static void DeserializeFromEmbeddedJson<T>(string fileName, ModelBuilder modelBuilder) where T : class
        {
            foreach (T dataEntry in DeserializeFromEmbeddedJson<T>(fileName))
                modelBuilder.Entity<T>().HasData(dataEntry);
        }

        private static List<T> DeserializeFromEmbeddedJson<T>(string fileName)
        {
            string resourceName = $"HorrorOnline.Infrastructure.SeedData.{fileName}";

            using Stream? stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(resourceName)
                ?? throw new InvalidOperationException($"Embedded seed resource '{resourceName}' was not found.");

            return JsonSerializer.Deserialize<List<T>>(stream)
                ?? throw new InvalidOperationException($"Embedded seed resource '{resourceName}' did not contain a valid JSON list.");
        }
    }
}
