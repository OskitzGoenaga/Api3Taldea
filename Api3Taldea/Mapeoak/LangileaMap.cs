using Api3Taldea.Modeloak;
using FluentNHibernate.Mapping;

namespace Api3Taldea.Mapeoak
{
    public class LangileaMap : ClassMap<Langilea>
    {
        public LangileaMap()
        {
            Table("langileak");
            Id(x => x.Id).Column("id").GeneratedBy.Identity();
            References(x => x.Rola).Column("rol_id").Not.Nullable();  
            Map(x => x.Izena).Column("izena").Not.Nullable();
            Map(x => x.Abizenak).Column("abizenak");
            Map(x => x.PasswordHash).Column("password_hash").Not.Nullable();
            Map(x => x.Blokeatuta).Column("blokeatuta");
            Map(x => x.Aktibo).Column("aktibo");
        }
    }
}
