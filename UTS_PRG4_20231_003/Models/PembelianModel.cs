using System.ComponentModel.DataAnnotations;

namespace UTS_PRG4_20231_003.Models
{
    public class PembelianModel
    {
        public int id { get; set; }

        [Required(ErrorMessage = "Mobil harus terisi")]
        public int id_mobil { get; set; } 

        [Required(ErrorMessage = "jumlah Wajib diisi.")]
        [Range(0, int.MaxValue, ErrorMessage = "jumlah tidak boleh kurang dari 0.")]
        public int jumlah { get; set; }
    }
}
