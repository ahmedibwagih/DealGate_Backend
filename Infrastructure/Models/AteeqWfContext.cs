using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Models;

public partial class AteeqWfContext : DbContext
{
    public AteeqWfContext()
    {
    }

    public AteeqWfContext(DbContextOptions<AteeqWfContext> options)
        : base(options)
    {
    }

    public virtual DbSet<WfConfigrationprocessstep> WfConfigrationprocesssteps { get; set; }

    public virtual DbSet<WfGroup> WfGroups { get; set; }

    public virtual DbSet<WfIntegrationstatus> WfIntegrationstatuses { get; set; }

    public virtual DbSet<WfIntegrationsystem> WfIntegrationsystems { get; set; }

    public virtual DbSet<WfProcess> WfProcesses { get; set; }

    public virtual DbSet<WfProcessinstance> WfProcessinstances { get; set; }

    public virtual DbSet<WfProcessinstancestep> WfProcessinstancesteps { get; set; }

    public virtual DbSet<WfProcesstype> WfProcesstypes { get; set; }

    public virtual DbSet<WfSteppropertiesvalue> WfSteppropertiesvalues { get; set; }

    public virtual DbSet<WfSteptype> WfSteptypes { get; set; }

    public virtual DbSet<WfSteptypeproperty> WfSteptypeproperties { get; set; }

    public virtual DbSet<WfUser> WfUsers { get; set; }

    public virtual DbSet<WfUsergroup> WfUsergroups { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=TEAM-LEAD3\\SQLEXPRESS;Database=AteeqWF;Trusted_Connection=True;TrustServerCertificate=True;", x => x.UseNetTopologySuite());

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<WfConfigrationprocessstep>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_TBL_CONFIGRATIONPROCESSSTEPS");

            entity.ToTable("WF_CONFIGRATIONPROCESSSTEPS");

            entity.Property(e => e.Action1)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Action#1");
            entity.Property(e => e.Action2)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Action#2");
            entity.Property(e => e.Action3)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Action#3");
            entity.Property(e => e.Action4)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Action#4");
            entity.Property(e => e.Action5)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Action#5");
            entity.Property(e => e.Action6)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Action#6");
            entity.Property(e => e.GroupId).HasColumnName("Group_Id");
            entity.Property(e => e.IntegrationPostUrl1)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("IntegrationPostUrl#1");
            entity.Property(e => e.IntegrationPostUrl2)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("IntegrationPostUrl#2");
            entity.Property(e => e.IntegrationPostUrl3)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("IntegrationPostUrl#3");
            entity.Property(e => e.IntegrationPostUrl4)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("IntegrationPostUrl#4");
            entity.Property(e => e.IntegrationPostUrl5)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("IntegrationPostUrl#5");
            entity.Property(e => e.IntegrationPostUrl6)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("IntegrationPostUrl#6");
            entity.Property(e => e.IntegrationStatusId).HasColumnName("IntegrationStatus_Id");
            entity.Property(e => e.IntegrationUrl)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.NextStep1)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("NextStep#1");
            entity.Property(e => e.NextStep2)
                .HasMaxLength(10)
                .IsFixedLength()
                .HasColumnName("NextStep#2");
            entity.Property(e => e.NextStep3)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("NextStep#3");
            entity.Property(e => e.NextStep4)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("NextStep#4");
            entity.Property(e => e.NextStep5)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("NextStep#5");
            entity.Property(e => e.NextStep6)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("NextStep#6");
            entity.Property(e => e.ProcessId).HasColumnName("Process_Id");
            entity.Property(e => e.StepTypeId).HasColumnName("StepType_Id");
        });

        modelBuilder.Entity<WfGroup>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_TBL_GROUPS");

            entity.ToTable("WF_GROUPS");

            entity.Property(e => e.GroupName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.SysId).HasColumnName("Sys_Id");
        });

        modelBuilder.Entity<WfIntegrationstatus>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_TBL_INTEGRATION_STATUS");

            entity.ToTable("WF_INTEGRATIONSTATUS");

            entity.Property(e => e.StatusName)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<WfIntegrationsystem>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_TBL_INTEGRATIONSYSTEMS");

            entity.ToTable("WF_INTEGRATIONSYSTEMS");

            entity.Property(e => e.Description)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.IntegrationSystemName)
                .HasMaxLength(200)
                .IsUnicode(false);
        });

        modelBuilder.Entity<WfProcess>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_TBL_PROCESSES");

            entity.ToTable("WF_PROCESSES");

            entity.Property(e => e.Description)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.DesignJson)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Design_Json");
            entity.Property(e => e.ProcessDate).HasColumnType("datetime");
            entity.Property(e => e.ProcessName)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.ProcessTypeId).HasColumnName("ProcessType_Id");
            entity.Property(e => e.SysId).HasColumnName("Sys_Id");
        });

        modelBuilder.Entity<WfProcessinstance>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_TBL_PROCESSINSTANCE");

            entity.ToTable("WF_PROCESSINSTANCE");

            entity.Property(e => e.EndDate).HasColumnType("datetime");
            entity.Property(e => e.KeyValues)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.ProcessId).HasColumnName("Process_Id");
            entity.Property(e => e.StartDate).HasColumnType("datetime");
            entity.Property(e => e.UserId).HasColumnName("User_Id");
        });

        modelBuilder.Entity<WfProcessinstancestep>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_TBL_PROCESSINSTANCESTEPS");

            entity.ToTable("WF_PROCESSINSTANCESTEPS");

            entity.Property(e => e.Action)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ConfigProcStepId).HasColumnName("ConfigProcStep_Id");
            entity.Property(e => e.DesignLocation)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.EndDate).HasColumnType("datetime");
            entity.Property(e => e.ProcessInstanceId).HasColumnName("ProcessInstance_Id");
            entity.Property(e => e.RequiredKeyValues)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.StartDate).HasColumnType("datetime");
            entity.Property(e => e.UserId).HasColumnName("User_Id");
        });

        modelBuilder.Entity<WfProcesstype>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_TBL_PROCESSTYPES");

            entity.ToTable("WF_PROCESSTYPES");

            entity.Property(e => e.ProcessTypeName)
                .HasMaxLength(150)
                .IsUnicode(false);
        });

        modelBuilder.Entity<WfSteppropertiesvalue>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_TBL_STEPPROPERTIESVALUES");

            entity.ToTable("WF_STEPPROPERTIESVALUES");

            entity.Property(e => e.ProcInstanceStepId).HasColumnName("ProcInstanceStep_Id");
            entity.Property(e => e.StepTypePropId).HasColumnName("StepTypeProp_Id");
            entity.Property(e => e.Value)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<WfSteptype>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_TBL_STEPTYPES");

            entity.ToTable("WF_STEPTYPES");

            entity.Property(e => e.StepName)
                .HasMaxLength(150)
                .IsUnicode(false);
        });

        modelBuilder.Entity<WfSteptypeproperty>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_TBL_STEPTYPEPROPERTIES");

            entity.ToTable("WF_STEPTYPEPROPERTIES");

            entity.Property(e => e.IntegrationUrl)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.StepTypeId).HasColumnName("StepType_Id");
            entity.Property(e => e.StepTypePropName)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.StepTypePropType)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<WfUser>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK_WF_USERSS");

            entity.ToTable("WF_USERS");
        });

        modelBuilder.Entity<WfUsergroup>(entity =>
        {
            entity.HasKey(e => new { e.UserId, e.GroupId }).HasName("PK_TBL_USERGROUPS");

            entity.ToTable("WF_USERGROUPS");

            entity.Property(e => e.UserId).HasColumnName("User_Id");
            entity.Property(e => e.GroupId).HasColumnName("Group_Id");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
