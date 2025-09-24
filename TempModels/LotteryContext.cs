using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace HunLottery.TempModels;

public partial class LotteryContext : DbContext
{
    public LotteryContext(DbContextOptions<LotteryContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
