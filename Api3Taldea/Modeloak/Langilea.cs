namespace Api3Taldea.Modeloak
{
    public class Langilea
    {
        public virtual int Id { get; set; }
        public virtual Rola Rola { get; set; } = null!;
        public virtual string Izena { get; set; } = string.Empty;
        public virtual string Abizenak { get; set; } = string.Empty;
        public virtual string Erabiltzailea { get; set; } = string.Empty;
        public virtual string PasswordHash { get; set; } = string.Empty;
        public virtual bool Blokeatuta { get; set; }
        public virtual bool Aktibo { get; set; }
    }
}
