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

        public Langilea? Lortu(int id)
        {
            using (var session = NHibernateHelper.OpenSession())
            {
                return session.Query<Langilea>()
                    .Where(l => l.Id == id && l.Aktibo)
                    .Fetch(l => l.Rola)
                    .ToList()
                    .FirstOrDefault();
            }
        }

        public Langilea? ErabiltzaileazLortu(string erabiltzailea)
        {
            using (var session = NHibernateHelper.OpenSession())
            {
                return session.Query<Langilea>()
                    .Where(l => l.Erabiltzailea == erabiltzailea && l.Aktibo)
                    .Fetch(l => l.Rola)
                    .ToList()
                    .FirstOrDefault();
            }
        }
    }
}
