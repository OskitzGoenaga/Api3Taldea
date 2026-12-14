using Api3Taldea.Modeloak;
using NHibernate.Linq;

namespace Api3Taldea.Repositorioak
{
    public class LangileaRepository
    {
        public List<Langilea> GuztiakLortu()
        {
            using (var session = NHibernateHelper.OpenSession())
            {
                return session.Query<Langilea>()
                    .Where(l => l.Aktibo)
                    .OrderBy(l => l.Izena)
                    .Fetch(l => l.Rola)
                    .ToList();
            }
        }

        public Langilea? IzenezLortu(string izena)
        {
            using (var session = NHibernateHelper.OpenSession())
            {
                return session.Query<Langilea>()
                    .Where(l => l.Izena == izena && l.Aktibo)
                    .Fetch(l => l.Rola)
                    .ToList()
                    .FirstOrDefault();
            }
        }
    }
}
