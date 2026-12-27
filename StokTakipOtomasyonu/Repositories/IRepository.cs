namespace StokTakipOtomasyonu.Repositories
{
    public interface IRepository<T>
    {
        List<T> TumunuGetir();
        T? IdIleGetir(int id);
        int Ekle(T entity);
        bool Guncelle(T entity);
        bool Sil(int id);
    }
}
