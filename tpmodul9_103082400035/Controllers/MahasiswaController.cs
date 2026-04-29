using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace tpmodul9_103082400035.Controllers
{
    using Microsoft.AspNetCore.Mvc;

    [ApiController]
    [Route("api/[controller]")]
    public class MahasiswaController : ControllerBase
    {
        public static List<Mahasiswa> daftarMahasiswa = new List<Mahasiswa>
    {
        new Mahasiswa { Nama = "Alif", Nim = "103082400035" },
        new Mahasiswa { Nama = "Aqsa", Nim = "103082400004" },
        new Mahasiswa { Nama = "Renjiro", Nim = "103082400013" },
        new Mahasiswa { Nama = "Dipras", Nim = "103082400021" }
    };

        [HttpGet]
        public List<Mahasiswa> GetAll()
        {
            return daftarMahasiswa;
        }

        [HttpGet("{index}")]
        public Mahasiswa GetByIndex(int index)
        {
            return daftarMahasiswa[index];
        }

        [HttpPost]
        public void Add(Mahasiswa mhs)
        {
            daftarMahasiswa.Add(mhs);
        }

        [HttpDelete("{index}")]
        public void Delete(int index)
        {
            daftarMahasiswa.RemoveAt(index);
        }
    }
}
