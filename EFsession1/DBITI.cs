using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
namespace EFsession1
{
    internal class DBITI_context: DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("server= (localdb)\\MSSQLLocalDB ; database=ITIdb; Trusted_Connection = true ;TrustServerCertificate=true ");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Student>(builder =>
            {
                builder.ToTable("Students").HasKey(s => s.Id);
                builder.Property(s => s.Id)
                .ValueGeneratedOnAdd()
                .UseIdentityColumn(1, 1);
              
                builder.Property(s => s.Fname)
                .IsRequired()
                .HasMaxLength(15)
                .HasColumnName("StudentFirstName")
                .HasDefaultValue("Unknown");

                builder.Property(s=>s.Lname)
                .IsRequired()
                .HasMaxLength(15)
                .HasColumnName("StudentLastName")
                .HasDefaultValue("Unknown");


                builder.HasOne(s => s.Stud_Department) //department relations
                .WithMany(s => s.dep_students)
                .HasForeignKey(s => s.Dep_id)
                .HasPrincipalKey(nameof(Department.Id));


            });

            modelBuilder.Entity<Course>(builder =>
            {
                builder.ToTable("Courses").HasKey(s => s.Id);
                builder.Property(s => s.Id) 
                .ValueGeneratedOnAdd()
                .UseIdentityColumn(1, 1);
                
                builder.Property(s=>s.name).IsRequired()
                .HasMaxLength(30)
                .HasDefaultValue("Unknown");
            });


            modelBuilder.Entity<stud_course>(builder =>
            {
                builder.ToTable("StudentCourses")
                .HasKey( nameof(stud_course.StudentId), nameof(stud_course.CourseId));

                builder.HasOne(s => s.student)
                .WithMany(s => s.stud_Courses)
                .HasForeignKey(nameof(stud_course.StudentId))
                .HasPrincipalKey(s => s.Id);

                builder.HasOne(s => s.course)
                .WithMany(s => s.stud_Courses)
                .HasForeignKey(nameof(stud_course.CourseId))
                .HasPrincipalKey(nameof(Course.Id));
            });

            modelBuilder.Entity<Topic>(builder => 
            {
                builder.ToTable("Topics")
                .HasKey(s => s.Id);
                builder.Property(s => s.Name).HasMaxLength(30).HasDefaultValue("Unknown");

            });

            modelBuilder.Entity<Department>(builder => 
            {
                builder.ToTable("Departments").HasKey(s => s.Id);

                builder.Property(s => s.name).HasMaxLength(30).HasDefaultValue("Unknown");

                builder.Property(s=>s.Hiringdate).HasDefaultValueSql("GETDATE()");

            });
            // one to on relation of instructor manages one department 
            modelBuilder.Entity<Department>()
            .HasOne(dep => dep.Manager_ins)
            .WithOne(ins => ins.Managed_department)
            .HasForeignKey<Department>(dep=>dep.Ins_id)
            .HasPrincipalKey<Instructor>(ins => ins.Id)
            .OnDelete(DeleteBehavior.Restrict); 

            modelBuilder.Entity<Instructor>(builder =>
            {
                builder.ToTable("Instructors").HasKey(s => s.Id);

                builder.Property(s => s.name).HasMaxLength(30).HasDefaultValue("Unknown");

                builder.Property(s => s.Adress).HasMaxLength(100).HasDefaultValue("Unknown");

            });
            modelBuilder.Entity<Instructor>()
                .HasOne(i => i.department)
                .WithMany(d => d.instructors)
                .HasForeignKey(i =>i.department_id)
                .HasPrincipalKey(d=>d.Id)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Course_inst>(builder => 
            {
                builder.ToTable("Courses_Instructors")
                .HasKey(nameof(Course_inst.CourseID), nameof(Course_inst.inst_Id));

                builder.HasOne(s => s.Instructor)
                .WithMany(s => s.inst_courses)
                .HasForeignKey(s => s.inst_Id)
                .HasPrincipalKey(s => s.Id);


                builder.HasOne(s => s.course)
                .WithMany(s => s.course_Instructors)
                .HasForeignKey(s => s.CourseID)
                .HasPrincipalKey(s => s.Id);
            });

            modelBuilder.Entity<Course>(builder =>
            {
                builder.HasOne(nameof(Course.course_topic))
                .WithMany(nameof(Topic.Courses))
                .HasForeignKey(nameof(Course.topic_id))
                .HasPrincipalKey(nameof(Topic.Id));
            }
            
            );



        }
    }
}
