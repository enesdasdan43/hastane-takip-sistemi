namespace hastane_takip_kayit
{
    /// <summary>
    /// Veritabani baglanti bilgisini merkezi olarak tutan yardimci sinif.
    /// Tum formlar bu sinif uzerinden connection string'e erisir.
    /// </summary>
    public static class BaglantiYardimcisi
    {
        public static string ConnectionString { get; } =
            @"Data Source=.\SQLEXPRESS;Initial Catalog=HastaneDB;Integrated Security=True;";
    }
}
