using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SchoolManagementLMS.Models;

namespace SchoolManagementLMS.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<AcademicStage> AcademicStages => Set<AcademicStage>();
    public DbSet<Classroom> Classrooms => Set<Classroom>();
    public DbSet<Section> Sections => Set<Section>();
    public DbSet<Teacher> Teachers => Set<Teacher>();
    public DbSet<ParentGuardian> Parents => Set<ParentGuardian>();
    public DbSet<Student> Students => Set<Student>();
    public DbSet<Subject> Subjects => Set<Subject>();
    public DbSet<Course> Courses => Set<Course>();
    public DbSet<Enrollment> Enrollments => Set<Enrollment>();
    public DbSet<Grade> Grades => Set<Grade>();
    public DbSet<AttendanceRecord> AttendanceRecords => Set<AttendanceRecord>();
    public DbSet<FeeInvoice> Fees => Set<FeeInvoice>();
    public DbSet<BookItem> Library => Set<BookItem>();
    public DbSet<Quiz> Quizzes => Set<Quiz>();
    public DbSet<Question> Questions => Set<Question>();
    public DbSet<OnlineClass> OnlineClasses => Set<OnlineClass>();
    public DbSet<Announcement> Announcements => Set<Announcement>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        foreach (var relationship in builder.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys()))
            relationship.DeleteBehavior = DeleteBehavior.Restrict;

        builder.Entity<Student>().HasIndex(x => x.StudentNumber).IsUnique();
        builder.Entity<Course>().HasIndex(x => x.Code).IsUnique();
        builder.Entity<Subject>().HasIndex(x => x.Code).IsUnique();
        builder.Entity<Enrollment>().HasIndex(x => new { x.StudentId, x.CourseId, x.Semester }).IsUnique();
        builder.Entity<Grade>().HasIndex(x => new { x.StudentId, x.CourseId, x.Semester }).IsUnique();

        builder.Entity<AcademicStage>().HasData(
            new AcademicStage { Id = 1, Name = "المرحلة الابتدائية", Description = "مرحلة تأسيسية", Order = 1 },
            new AcademicStage { Id = 2, Name = "المرحلة الإعدادية", Description = "مرحلة تنمية المهارات", Order = 2 },
            new AcademicStage { Id = 3, Name = "المرحلة الثانوية", Description = "مرحلة التحضير الجامعي", Order = 3 }
        );

        builder.Entity<Classroom>().HasData(
            new Classroom { Id = 1, Name = "الصف السابع", AcademicStageId = 2, Capacity = 35, Description = "صف مرتبط بالمرحلة الإعدادية" },
            new Classroom { Id = 2, Name = "الصف الثامن", AcademicStageId = 2, Capacity = 32, Description = "صف مرتبط بالمرحلة الإعدادية" },
            new Classroom { Id = 3, Name = "الأول الثانوي", AcademicStageId = 3, Capacity = 30, Description = "صف مرتبط بالمرحلة الثانوية" }
        );

        builder.Entity<Teacher>().HasData(
            new Teacher { Id = 1, FullName = "أحمد الخالد", Email = "teacher1@school.test", Phone = "0999111222", Specialization = "رياضيات", HireDate = new DateTime(2025, 9, 1) },
            new Teacher { Id = 2, FullName = "محمود الحسن", Email = "teacher@school.test", Phone = "0999333444", Specialization = "معلوماتية", HireDate = new DateTime(2025, 9, 1) }
        );

        builder.Entity<Section>().HasData(
            new Section { Id = 1, Name = "A", ClassroomId = 1, SupervisorTeacherId = 1, RoomNumber = "101" },
            new Section { Id = 2, Name = "B", ClassroomId = 2, SupervisorTeacherId = 2, RoomNumber = "102" }
        );

        builder.Entity<ParentGuardian>().HasData(
            new ParentGuardian { Id = 1, FullName = "محمد ناعس", Email = "parent@school.test", Phone = "0999555666", Address = "إدلب", Relation = "أب" },
            new ParentGuardian { Id = 2, FullName = "عبدالله شعبان", Email = "parent2@school.test", Phone = "0999444333", Address = "سرمدا", Relation = "أب" }
        );

        builder.Entity<Student>().HasData(
            new Student { Id = 1, FullName = "عبدالله ناعس", StudentNumber = "ST-1001", Email = "student@school.test", Phone = "0999000001", Semester = "2026-Spring", EnrollmentDate = new DateTime(2026, 2, 1), ParentGuardianId = 1, SectionId = 1 },
            new Student { Id = 2, FullName = "محمد ناعس", StudentNumber = "ST-1002", Email = "mohammad@student.test", Phone = "0999000002", Semester = "2026-Spring", EnrollmentDate = new DateTime(2026, 2, 1), ParentGuardianId = 1, SectionId = 1 },
            new Student { Id = 3, FullName = "أحمد خالد", StudentNumber = "ST-1003", Email = "ahmad@student.test", Phone = "0999000003", Semester = "2026-Spring", EnrollmentDate = new DateTime(2026, 2, 1), ParentGuardianId = 2, SectionId = 2 },
            new Student { Id = 4, FullName = "وليد حيدر", StudentNumber = "ST-1004", Email = "waleed@student.test", Phone = "0999000004", Semester = "2026-Spring", EnrollmentDate = new DateTime(2026, 2, 1), ParentGuardianId = 2, SectionId = 2 }
        );

        builder.Entity<Subject>().HasData(
            new Subject { Id = 1, Name = "الرياضيات", Code = "MATH-7", TeacherId = 1, ClassroomId = 1, WeeklyHours = 5 },
            new Subject { Id = 2, Name = "المعلوماتية", Code = "ICT-7", TeacherId = 2, ClassroomId = 1, WeeklyHours = 3 },
            new Subject { Id = 3, Name = "اللغة العربية", Code = "ARB-8", TeacherId = 1, ClassroomId = 2, WeeklyHours = 4 }
        );

        builder.Entity<Course>().HasData(
            new Course { Id = 1, Title = "تصميم مترجمات", Code = "CS401", Credits = 3, Semester = "2026-Spring", Description = "مقرر يشرح مراحل بناء المترجمات.", SubjectId = 2, TeacherId = 2, SectionId = 1 },
            new Course { Id = 2, Title = "برمجة تفرعية", Code = "CS402", Credits = 3, Semester = "2026-Spring", Description = "مقرر يشرح الخوارزميات التفرعية.", SubjectId = 2, TeacherId = 2, SectionId = 1 },
            new Course { Id = 3, Title = "نظم تشغيل 2", Code = "CS403", Credits = 4, Semester = "2026-Spring", Description = "مقرر متقدم في نظم التشغيل.", SubjectId = 2, TeacherId = 2, SectionId = 2 }
        );

        builder.Entity<Enrollment>().HasData(
            new Enrollment { Id = 1, StudentId = 1, CourseId = 1, Semester = "2026-Spring", EnrolledAt = new DateTime(2026, 2, 10), Status = "Active" },
            new Enrollment { Id = 2, StudentId = 1, CourseId = 2, Semester = "2026-Spring", EnrolledAt = new DateTime(2026, 2, 10), Status = "Active" },
            new Enrollment { Id = 3, StudentId = 2, CourseId = 1, Semester = "2026-Spring", EnrolledAt = new DateTime(2026, 2, 10), Status = "Active" },
            new Enrollment { Id = 4, StudentId = 3, CourseId = 3, Semester = "2026-Spring", EnrolledAt = new DateTime(2026, 2, 10), Status = "Active" }
        );

        builder.Entity<Grade>().HasData(
            new Grade { Id = 1, EnrollmentId = 1, StudentId = 1, CourseId = 1, Semester = "2026-Spring", Score = 88, CreatedAt = new DateTime(2026, 3, 1) },
            new Grade { Id = 2, EnrollmentId = 2, StudentId = 1, CourseId = 2, Semester = "2026-Spring", Score = 92, CreatedAt = new DateTime(2026, 3, 1) },
            new Grade { Id = 3, EnrollmentId = 3, StudentId = 2, CourseId = 1, Semester = "2026-Spring", Score = 76, CreatedAt = new DateTime(2026, 3, 1) },
            new Grade { Id = 4, EnrollmentId = 4, StudentId = 3, CourseId = 3, Semester = "2026-Spring", Score = 81, CreatedAt = new DateTime(2026, 3, 1) }
        );

        builder.Entity<AttendanceRecord>().HasData(
            new AttendanceRecord { Id = 1, StudentId = 1, SubjectId = 2, AttendanceDate = new DateTime(2026, 3, 5), Status = "حاضر", Notes = "" },
            new AttendanceRecord { Id = 2, StudentId = 2, SubjectId = 1, AttendanceDate = new DateTime(2026, 3, 5), Status = "غائب", Notes = "مراجعة ولي الأمر" }
        );

        builder.Entity<FeeInvoice>().HasData(
            new FeeInvoice { Id = 1, StudentId = 1, Title = "قسط الفصل الأول", Amount = 150m, PaidAmount = 100m, DueDate = new DateTime(2026, 4, 1), Status = "جزئي" },
            new FeeInvoice { Id = 2, StudentId = 2, Title = "رسوم كتب", Amount = 40m, PaidAmount = 40m, DueDate = new DateTime(2026, 4, 5), Status = "مدفوع" }
        );

        builder.Entity<BookItem>().HasData(
            new BookItem { Id = 1, Title = "مبادئ البرمجة", Author = "قسم المعلوماتية", Category = "معلوماتية", Copies = 6, ShelfCode = "ICT-01" }
        );

        builder.Entity<Quiz>().HasData(
            new Quiz { Id = 1, Title = "اختبار معلوماتية أول", SubjectId = 2, TeacherId = 2, QuizDate = new DateTime(2026, 3, 20), MaxScore = 100m }
        );

        builder.Entity<Question>().HasData(
            new Question { Id = 1, QuizId = 1, Text = "ما معنى MVC؟", OptionA = "نمط تصميم", OptionB = "قاعدة بيانات", CorrectAnswer = "نمط تصميم", Points = 10m }
        );

        builder.Entity<OnlineClass>().HasData(
            new OnlineClass { Id = 1, Title = "حصة مراجعة معلوماتية", TeacherId = 2, SubjectId = 2, SectionId = 1, MeetingUrl = "https://meet.example/school", StartsAt = new DateTime(2026, 3, 15, 10, 0, 0) }
        );

        builder.Entity<Announcement>().HasData(
            new Announcement { Id = 1, Title = "بدء التسجيل", Body = "يرجى تثبيت بيانات الطلاب قبل نهاية الأسبوع.", Audience = "الجميع", PublishDate = new DateTime(2026, 3, 1), AcademicStageId = 2, ClassroomId = 1, SectionId = 1 }
        );
    }
}
