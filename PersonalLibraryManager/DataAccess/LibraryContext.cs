using Microsoft.EntityFrameworkCore;
using PersonalLibraryManager.Models;

namespace PersonalLibraryManager.DataAccess;

public class LibraryContext : DbContext
{
    public DbSet<Book> Books { get; set; } = null!;
    public DbSet<Category> Categories { get; set; } = null!;
    public DbSet<Publisher> Publishers { get; set; } = null!;

    public LibraryContext(DbContextOptions<LibraryContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Category 설정
        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(c => c.Id);
            entity.Property(c => c.Name).IsRequired().HasMaxLength(100);
            entity.Property(c => c.Description).HasMaxLength(500);
        });

        // Publisher 설정
        modelBuilder.Entity<Publisher>(entity =>
        {
            entity.HasKey(p => p.Id);
            entity.Property(p => p.Name).IsRequired().HasMaxLength(200);
            entity.Property(p => p.Website).HasMaxLength(500);
            entity.Property(p => p.Description).HasMaxLength(1000);
        });

        // Book 설정
        modelBuilder.Entity<Book>(entity =>
        {
            entity.HasKey(b => b.Id);
            entity.Property(b => b.Title).IsRequired().HasMaxLength(500);
            entity.Property(b => b.Author).HasMaxLength(200);
            entity.Property(b => b.ISBN).HasMaxLength(20);
            entity.Property(b => b.Memo).HasMaxLength(2000);
            entity.Property(b => b.CoverImagePath).HasMaxLength(500);

            entity.HasOne(b => b.Category)
                  .WithMany(c => c.Books)
                  .HasForeignKey(b => b.CategoryId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(b => b.Publisher)
                  .WithMany(p => p.Books)
                  .HasForeignKey(b => b.PublisherId)
                  .OnDelete(DeleteBehavior.SetNull);
        });

        // 시드 데이터: 기본 카테고리
        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "소설", Description = "국내외 소설 작품" },
            new Category { Id = 2, Name = "기술/IT", Description = "프로그래밍, 컴퓨터 관련 서적" },
            new Category { Id = 3, Name = "자기계발", Description = "자기계발 및 동기부여 서적" },
            new Category { Id = 4, Name = "경제/경영", Description = "경제, 경영, 투자 관련 서적" },
            new Category { Id = 5, Name = "인문", Description = "철학, 역사, 사회 관련 서적" },
            new Category { Id = 6, Name = "과학", Description = "자연과학, 수학 관련 서적" },
            new Category { Id = 7, Name = "에세이", Description = "에세이 및 산문집" },
            new Category { Id = 8, Name = "만화", Description = "만화, 그래픽 노블" },
            new Category { Id = 9, Name = "기타", Description = "기타 분류" }
        );

        // 시드 데이터: 샘플 출판사
        modelBuilder.Entity<Publisher>().HasData(
            new Publisher { Id = 1, Name = "민음사", Website = "https://www.minumsa.com", Description = "국내 대표 문학 출판사" },
            new Publisher { Id = 2, Name = "문학동네", Website = "https://www.munhak.com", Description = "문학 전문 출판사" },
            new Publisher { Id = 3, Name = "한빛미디어", Website = "https://www.hanbit.co.kr", Description = "IT/컴퓨터 전문 출판사" },
            new Publisher { Id = 4, Name = "위키북스", Website = "https://wikibook.co.kr", Description = "IT/프로그래밍 전문 출판사" },
            new Publisher { Id = 5, Name = "길벗", Website = "https://www.gilbut.co.kr", Description = "IT 및 실용서 출판사" }
        );
    }
}
