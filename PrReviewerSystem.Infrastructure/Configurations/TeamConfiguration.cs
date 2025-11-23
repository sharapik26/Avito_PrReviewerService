using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PrReviewerSystem.Domain.Entities;

namespace PrReviewerSystem.Infrastructure.Configurations
{
    public class TeamConfiguration : IEntityTypeConfiguration<Team>
    {
        public void Configure(EntityTypeBuilder<Team> builder)
        {
            builder.ToTable("teams");

            builder.HasKey(t => t.Id);

            builder.Property(t => t.Id)
                   .HasColumnName("id")
                   .IsRequired();

            builder.Property(t => t.Name)
                   .HasColumnName("name")
                   .HasMaxLength(100)
                   .IsRequired();

            builder.HasMany(t => t.Members)
                   .WithMany()
                   .UsingEntity<Dictionary<string, object>>(
                        "team_members",
                        j => j
                            .HasOne<User>()
                            .WithMany()
                            .HasForeignKey("user_id")
                            .HasConstraintName("fk_team_members_user")
                            .OnDelete(DeleteBehavior.Cascade),
                        j => j
                            .HasOne<Team>()
                            .WithMany()
                            .HasForeignKey("team_id")
                            .HasConstraintName("fk_team_members_team")
                            .OnDelete(DeleteBehavior.Cascade),
                        j =>
                        {
                            j.HasKey("team_id", "user_id");
                            j.ToTable("team_members");
                        });
        }
    }
}
