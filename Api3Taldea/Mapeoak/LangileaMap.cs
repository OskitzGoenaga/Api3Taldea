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
            Map(x => x.Izena).Column("izena").Length(100).Not.Nullable();
            Map(x => x.Abizenak).Column("abizenak").Length(150).Not.Nullable();
            Map(x => x.Erabiltzailea).Column("erabiltzailea").Length(100).Not.Nullable().Unique();
            Map(x => x.PasswordHash).Column("password_hash").Length(255).Not.Nullable();
            Map(x => x.Blokeatuta).Column("blokeatuta").Not.Nullable();
            Map(x => x.Aktibo).Column("aktibo").Not.Nullable();
        }
    }
}