using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TeamShiftScheduler.Models;

namespace TeamShiftScheduler.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Employee> Employees { get; set; }
        public DbSet<ShiftType> ShiftTypes { get; set; }
        public DbSet<WorkSchedule> WorkSchedules { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Use sua string de conexão aqui
            optionsBuilder.UseSqlServer(@"Server=localhost\SQLEXPRESS;Database=TeamShiftDB;Trusted_Connection=True;TrustServerCertificate=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Employee -> ShiftType: mantém Cascade (pode ser opcional)
            modelBuilder.Entity<Employee>()
                .HasOne(e => e.ShiftType)
                .WithMany()
                .HasForeignKey(e => e.ShiftTypeId)
                .OnDelete(DeleteBehavior.Cascade);

            // WorkSchedule -> Employee: mantém Cascade
            modelBuilder.Entity<WorkSchedule>()
                .HasOne(ws => ws.Employee)
                .WithMany()
                .HasForeignKey(ws => ws.EmployeeId)
                .OnDelete(DeleteBehavior.Cascade);

            // WorkSchedule -> ShiftType: muda para Restrict (ou NoAction)
            modelBuilder.Entity<WorkSchedule>()
                .HasOne(ws => ws.ShiftType)
                .WithMany(st => st.WorkSchedules)
                .HasForeignKey(ws => ws.ShiftTypeId)
                .OnDelete(DeleteBehavior.Restrict);  // OU DeleteBehavior.NoAction
        }

    }
}
