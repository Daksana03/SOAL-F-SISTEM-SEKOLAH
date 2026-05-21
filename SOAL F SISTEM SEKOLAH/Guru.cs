using System;
using System.Collections.Generic;
using System.Text;

namespace SOAL_F_SISTEM_SEKOLAH
{
    public class Guru : Orang
    {
        private string _mataPelajaran;

        public string MataPelajaran
        {
            get { return _mataPelajaran; }
            set
            {
                if (value == "")
                {
                    Console.WriteLine("Mata pelajaran harus diisi");
                }
                else
                {
                    _mataPelajaran = value;
                }
            }
        }

        public Guru(string nama, int umur, string mataPelajaran) : base(nama, umur)
        {
            this.MataPelajaran = mataPelajaran;
        }

        // 4. Override Aktivitas
        public override void Aktivitas()
        {
            Console.WriteLine($"{Nama} beraktivitas sebagai guru, yaitu mendidik siswa.");
        }

        public override void InfoOrang()
        {
            base.InfoOrang();
            Console.WriteLine($"Mata Pelajaran: {MataPelajaran}");
        }

        public void Mengajar()
        {
            Console.WriteLine($"{Nama} sedang mengajar mata pelajaran {MataPelajaran}.");
        }
    }

    public class GuruMatematika : Guru
    {
        public GuruMatematika(string nama, int umur) : base(nama, umur, "Matematika") { }

        public override void Aktivitas()
        {
            Console.WriteLine($"{Nama} beraktivitas membuat soal ujian dan mengajar Matematika Diskrit.");
        }

        public void MengajarHitung()
        {
            Console.WriteLine($"{Nama} sedang mengajarkan matematika diskrit.");
        }
    }


    public class GuruBahasa : Guru
    {
        public GuruBahasa(string nama, int umur) : base(nama, umur, "Bahasa") { }

        public override void Aktivitas()
        {
            Console.WriteLine($"{Nama} beraktivitas mengajar pelafalan bahasa Indonesia.");
        }

        public void MengajarBahasa()
        {
            Console.WriteLine($"{Nama} sedang mengajarkan bahasa Indonesia.");
        }
    }

}
    
