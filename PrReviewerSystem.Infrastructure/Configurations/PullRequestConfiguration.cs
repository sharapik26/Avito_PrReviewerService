using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PrReviewerSystem.Domain.Entities;


namespace PrReviewerSystem.Infrastructure.Configurations
{
    public class PullRequestConfiguration : IEntityTypeConfiguration<PullRequest>
    {
        public void Configure(EntityTypeBuilder<PullRequest> builder)
        {
            builder.ToTable("pull_requests");

            builder.HasKey(pr => pr.Id);

            builder.Property(pr => pr.Id)
                   .HasColumnName("id")
                   .IsRequired();

            builder.Property(pr => pr.Title)
                   .HasColumnName("title")
                   .HasMaxLength(200)
                   .IsRequired();

            builder.Property(pr => pr.Status)
                   .HasColumnName("status")
                   .HasConversion<string>()
                   .IsRequired();

            builder.HasOne(pr => pr.Author)
                   .WithMany()
                   .HasForeignKey("author_id")
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(pr => pr.ReviewTeam)
                   .WithMany()
                   .HasForeignKey("review_team_id")
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(pr => pr.AssignedReviewers)
                   .WithMany()
                   .UsingEntity<Dictionary<string, object>>(
                        "pull_request_reviewers",
                        j => j
                            .HasOne<User>()
                            .WithMany()
                            .HasForeignKey("user_id")
                            .HasConstraintName("fk_pr_reviewers_user")
                            .OnDelete(DeleteBehavior.Cascade),
                        j => j
                            .HasOne<PullRequest>()
                            .WithMany()
                            .HasForeignKey("pull_request_id")
                            .HasConstraintName("fk_pr_reviewers_pr")
                            .OnDelete(DeleteBehavior.Cascade),
                        j =>
                        {
                            j.HasKey("pull_request_id", "user_id");
                            j.ToTable("pull_request_reviewers");
                        });
        }
    }
}
