using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using Quick.Fields;

namespace Quick.EntityFrameworkCore.Plus
{
    public interface IDbContextConfigHandler
    {
        public Func<Type, JsonSerializerContext> GetModelsJsonSerializerContextFunc { get; set; }
        string Name { get; }
        void OnConfiguring(DbContextOptionsBuilder optionsBuilder);
        void AfterConfiguring(DbContext dbContext);
        /// <summary>
        /// QuickFields的请求
        /// </summary>
        /// <param name="container"></param>
        /// <returns></returns>
        List<FieldForGet> QuickFields_Request(FieldsForPostContainer container = null);
        /// <summary>
        /// 获取数据库结构信息
        /// </summary>
        /// <returns></returns>
        FieldForGet GetDbViewInfo();
        /// <summary>
        /// 验证参数
        /// </summary>
        void Validate();
        /// <summary>
        /// 测试
        /// </summary>
        void Test();
        /// <summary>
        /// 确保数据库删除
        /// </summary>
        /// <param name="getDbContextFunc">获取数据库上下文方法</param>
        void DatabaseEnsureDeleted(Func<DbContext> getDbContextFunc);
        /// <summary>
        /// 确保数据库
        /// </summary>
        /// <param name="getDbContextFunc"></param>
        /// <param name="logger"></param>
        void DatabaseEnsureCreatedAndUpdated(Func<DbContext> getDbContextFunc, Action<string> logger = null);
        /// <summary>
        /// 向数据库填充初始化数据
        /// </summary>
        /// <param name="getDbContextFunc"></param>
        /// <param name="logger"></param>
        void DatabaseFillInitData(Func<DbContext> getDbContextFunc, Action<string> logger = null);
        /// <summary>
        /// 创建
        /// </summary>
        /// <param name="dbContextType">数据库上下文类型</param>
        /// <returns></returns>
        DbContext CreateDbContextInstance([DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] Type dbContextType);
    }
}
