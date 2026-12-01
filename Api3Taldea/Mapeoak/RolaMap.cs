using Api3Taldea.Modeloak;
using FluentNHibernate.Mapping;

namespace Api3Taldea.Mapeoak
{
    public class RolaMap : ClassMap<Rola>
    {
        public RolaMap()
        {
            Table("rolak");
            Id(x => x.Id).Column("id").GeneratedBy.Identity();
            Map(x => x.Izena).Column("izena").Length(30).Not.Nullable().Unique();
        }
    }
}
