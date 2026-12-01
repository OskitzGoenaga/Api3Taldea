using Api3Taldea.Mapeoak;
using FluentNHibernate.Cfg;
using FluentNHibernate.Cfg.Db;
using NHibernate;
using NHibernate.Tool.hbm2ddl;

namespace Api3Taldea
{
    public static class NHibernateHelper
    {
        private static ISessionFactory? _sessionFactory;

        public static string KonexioKatea { get; set; } = string.Empty;

        public static ISessionFactory SessionFactory
        {
            get
            {
                if (_sessionFactory == null)
                    _sessionFactory = SessionFactorySortu();
                return _sessionFactory;
            }
        }

        private static ISessionFactory SessionFactorySortu()
        {
            return Fluently.Configure()
                .Database(MySQLConfiguration.Standard
                    .ConnectionString(KonexioKatea)
                    .ShowSql())
                .Mappings(m => m.FluentMappings.AddFromAssemblyOf<LangileaMap>())
                // SchemaUpdate: falta diren taulak eta zutabeak sortzen ditu (ez du ezer ezabatzen)
                .ExposeConfiguration(cfg => new SchemaUpdate(cfg).Execute(false, true))
                .BuildSessionFactory();
        }

        public static NHibernate.ISession OpenSession() => SessionFactory.OpenSession();
    }
}
