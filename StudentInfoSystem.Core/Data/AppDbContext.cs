using Microsoft.EntityFrameworkCore;
using StudentInfoSystem.Core.Models;

namespace StudentInfoSystem.Core.Data.DbContexts
{
    public class AppDbContext : DbContext
    {
        private readonly string _connectionString;

        // 添加支持连接字符串的构造函数
        public AppDbContext(string connectionString)
        {
            _connectionString = connectionString;
        }




        // 数据库表映射
        public DbSet<Student> Students { get; set; }

        // 配置数据库连接
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // 只有在没有提供连接字符串时才使用默认配置
            if (string.IsNullOrEmpty(_connectionString))
            {
                // 首次运行时不应创建数据库文件
                // 使用内存数据库作为临时解决方案
                optionsBuilder.UseSqlite("Data Source=:memory:");
            }
            else
            {
                // 使用传入的连接字符串
                optionsBuilder.UseSqlite($"Data Source={_connectionString}");
            }

            // 添加并发冲突处理
            optionsBuilder.EnableThreadSafetyChecks(false);

            // 启用详细日志记录（开发环境）
#if DEBUG
            optionsBuilder.EnableSensitiveDataLogging();
            optionsBuilder.LogTo(Console.WriteLine);
#endif
        }

        // 配置数据模型
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // 学生实体配置
            modelBuilder.Entity<Student>(entity =>
            {
                // 主键设置
                entity.HasKey(s => s.Id);

                // 字段约束
                entity.Property(s => s.Id)
                    .HasMaxLength(8)
                    .IsRequired();

                entity.Property(s => s.Name)
                    .HasMaxLength(50)
                    .IsRequired();

                entity.Property(s => s.College)
                    .HasMaxLength(100);

                entity.Property(s => s.Department)
                    .HasMaxLength(100);

                entity.Property(s => s.Class)
                    .HasMaxLength(50);

                entity.Property(s => s.Dormitory)
                    .HasMaxLength(50);

                entity.Property(s => s.Hometown)
                    .HasMaxLength(100);

                entity.Property(s => s.Phone)
                    .HasMaxLength(20);

                // 添加索引
                entity.HasIndex(s => s.Id).IsUnique();
                entity.HasIndex(s => s.Name);
                entity.HasIndex(s => s.College);
            });
        }

        // 重写保存方法，添加自定义逻辑
        public override int SaveChanges()
        {
            AddTimestamps();
            return base.SaveChanges();
        }

        private void AddTimestamps()
        {
            var entities = ChangeTracker.Entries()
                .Where(x => x.Entity is BaseEntity &&
                           (x.State == EntityState.Added || x.State == EntityState.Modified));

            foreach (var entity in entities)
            {
                var now = DateTime.UtcNow;

                if (entity.State == EntityState.Added)
                {
                    ((BaseEntity)entity.Entity).CreatedAt = now;
                }

                ((BaseEntity)entity.Entity).UpdatedAt = now;
            }
        }
    }

    // 基础实体类（可选）
    public abstract class BaseEntity
    {
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}