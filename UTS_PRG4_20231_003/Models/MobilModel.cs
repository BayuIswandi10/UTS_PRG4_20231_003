using System.ComponentModel.DataAnnotations;

namespace UTS_PRG4_20231_003.Models
{
    public class MobilModel
    {
        public int Id { get; set; } // Id Mobil otomatis

        [Required(ErrorMessage = "Nama Mobil Wajib diisi.")]
        [MaxLength(100, ErrorMessage = "Nama Mobil maksimal 100 karakter.")]
        public string NamaMobil { get; set; }

        [Required(ErrorMessage = "Stok Wajib diisi.")]
        [Range(0, int.MaxValue, ErrorMessage = "Stok tidak boleh kurang dari 0.")]
        public int StokMobil { get; set; }
    }
}
