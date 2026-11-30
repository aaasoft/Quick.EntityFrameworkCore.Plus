using Microsoft.EntityFrameworkCore;

namespace Quick.EntityFrameworkCore.Plus
{
    /// <summary>
    /// 配置数据库上下文
    /// </summary>
    public partial class ConfigDbContext : DbContext
    {
        public static DbCacheContext<ConfigDbContext> CacheContext { get; } = new DbCacheContext<ConfigDbContext>();
        /// <summary>
        /// 配置处理器
        /// </summary>
        public static IDbContextConfigHandler ConfigHandler { get; set; }
        /// <summary>
        /// 模型构建处理器
        /// </summary>
        public static Action<ModelBuilder> ModelBuilderHandler { get; set; }
        /// <summary>
        /// 选项构建处理器
        /// </summary>
        public static Action<DbContextOptionsBuilder> OptionsBuilderHandler { get; set; }

        private IDbContextConfigHandler instanceConfigHandler = null;

        public ConfigDbContext() { }

        public ConfigDbContext(IDbContextConfigHandler instanceConfigHandler)
        {
            this.instanceConfigHandler = instanceConfigHandler;
        }

        private IDbContextConfigHandler GetCurrentConfigHandler()
        {
            //先取实例的变量
            var currentConfigHandler = instanceConfigHandler;
            //如果没有，再取静态变量
            if (currentConfigHandler == null)
                currentConfigHandler = ConfigHandler;
            if (currentConfigHandler == null)
                throw new ArgumentNullException(nameof(currentConfigHandler));
            return currentConfigHandler;
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            var currentConfigHandler = GetCurrentConfigHandler();
            currentConfigHandler.OnConfiguring(optionsBuilder);
            currentConfigHandler.AfterConfiguring(this);
            OptionsBuilderHandler?.Invoke(optionsBuilder);

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            ModelBuilderHandler?.Invoke(modelBuilder);
        }
    }
}
