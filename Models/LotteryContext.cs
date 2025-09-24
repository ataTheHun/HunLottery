using Microsoft.EntityFrameworkCore;

namespace HunLottery.Models;

public class LotteryContext : DbContext
{
    public LotteryContext(DbContextOptions<LotteryContext> options) : base(options)
    {
    }

    public DbSet<Lotto649> Lotto649 { get; set; }
    public DbSet<WinningNumber> WinningNumbers { get; set; }
    public DbSet<CoveringNumber> CoveringNumbers { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Lotto649>(entity =>
        {
            entity.ToTable("lotto_649");
            entity.HasKey(e => e.SequenceNumber);
            entity.Property(e => e.SequenceNumber).HasColumnName("draw_number");
            entity.Property(e => e.DrawDate).HasColumnName("draw_date");
            entity.Property(e => e.Number1).HasColumnName("number_drawn_1");
            entity.Property(e => e.Number2).HasColumnName("number_drawn_2");
            entity.Property(e => e.Number3).HasColumnName("number_drawn_3");
            entity.Property(e => e.Number4).HasColumnName("number_drawn_4");
            entity.Property(e => e.Number5).HasColumnName("number_drawn_5");
            entity.Property(e => e.Number6).HasColumnName("number_drawn_6");
        });

        modelBuilder.Entity<WinningNumber>(entity =>
        {
            entity.ToTable("winning_numbers");
            entity.HasKey(e => new { e.SequenceNumber, e.DrawDate, e.WinningNumbers });
            entity.Property(e => e.SequenceNumber).HasColumnName("sequence_number");
            entity.Property(e => e.DrawDate).HasColumnName("draw_date");
            entity.Property(e => e.WinningNumbers).HasColumnName("winning_number");
            entity.Property(e => e.MatchingNumber).HasColumnName("matching_numbers");
            entity.Property(e => e.MatchCount).HasColumnName("numbers_matched");
        });

        modelBuilder.Entity<CoveringNumber>(entity =>
        {
            entity.ToTable("covering_numbers");
            entity.HasKey(e => new { e.SequenceNumber, e.CoveringCombo });
            entity.Property(e => e.SequenceNumber).HasColumnName("sequence_number");
            entity.Property(e => e.CoveringCombo).HasColumnName("covering_combo");
        });
    }
}
