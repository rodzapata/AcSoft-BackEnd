using AcSoft.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace AcSoft.Infrastructure.Persistence.Configurations;

public sealed class WorkSessionConfiguration
    : IEntityTypeConfiguration<WorkSession>
{
    public void Configure(EntityTypeBuilder<WorkSession> builder)
    {
        builder.ToTable("work_sessions");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.TechnicianId)
            .IsRequired();

        builder.Property(x => x.WorkOrderId)
            .IsRequired();

        builder.Property(x => x.Type)
            .IsRequired();

        builder.Property(x => x.WaitingReason);

        builder.Property(x => x.StartedAt)
            .IsRequired();

        builder.Property(x => x.EndedAt);

        builder.Ignore(x => x.IsActive);

        builder.Ignore(x => x.Duration);

        builder.HasIndex(x => x.TechnicianId)
            .HasFilter("\"ended_at\" IS NULL")
            .IsUnique();
    }
}
