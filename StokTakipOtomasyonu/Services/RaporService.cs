using StokTakipOtomasyonu.Models;
using StokTakipOtomasyonu.Repositories;

namespace StokTakipOtomasyonu.Services
{
    public class RaporService
    {
        private readonly RaporRepository _raporRepository;
        private readonly UrunRepository _urunRepository;

        public RaporService() : this(new RaporRepository(), new UrunRepository()) { }

        public RaporService(RaporRepository raporRepository, UrunRepository urunRepository)
        {
            _raporRepository = raporRepository;
            _urunRepository = urunRepository;
        }

        public RaporOzeti OzetGetir() => _raporRepository.OzetGetir();
        public List<KategoriStokRaporu> KategoriBazliStokGetir() => _raporRepository.KategoriBazliStokGetir();
        public List<CokSatanUrunRaporu> EnCokSatanlariGetir(int limit = 10) => _raporRepository.EnCokSatanlariGetir(limit);
        public List<Urun> KritikStokUrunleriniGetir() => _urunRepository.Filtrele(string.Empty, null, sadeceKritikStok: true);
    }
}
