using ProjectEye.Core.Models.Statistic;
using System;
using System.Data.Entity;
using System.Data.SQLite;
using System.IO;

namespace ProjectEye.Database
{
    public class StatisticContext : DbContext
    {
        /// <summary>
        /// 统计数据
        /// </summary>
        public DbSet<StatisticModel> Statistics { get; set; }
        /// <summary>
        /// 番茄数据
        /// </summary>
        public DbSet<Core.Models.Statistic.TomatoModel> Tomatos { get; set; }
        // public StatisticContext(string n)
        //: base("StatisticContext")
        // {
        //     DbConfiguration.SetConfiguration(new SQLiteConfiguration());
        // }
        public StatisticContext()
       : base(new SQLiteConnection()
       {
           ConnectionString = "Data Source=" + GetDataBasePath()
       }, true)
        {
            DbConfiguration.SetConfiguration(new SQLiteConfiguration());
        }

        /// <summary>
        /// 获取统计数据库完整路径，固定为程序目录下的 Data\data.db，避免受启动时工作目录影响
        /// </summary>
        private static string GetDataBasePath()
        {
            string dir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
            if (!Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }
            return Path.Combine(dir, "data.db");
        }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            var model = modelBuilder.Build(Database.Connection);
            new SQLiteBuilder(model).Handle();
        }
    }
}