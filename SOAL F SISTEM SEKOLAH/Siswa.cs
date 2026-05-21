using System;
using System.Collections.Generic;
using System.Text;
namespace SOAL_F_SISTEM_SEKOLAH
{
    public class Siswa : Orang
    {
        private string _kelas;
        public string Kelas
        {
            get { return _kelas; }
            set
            {
                if (value == "")
                {
                    Console.WriteLine("Kelas harus diisi!");
                }
                else
                {
                    _kelas = value;
                }
            }
        }
        public Siswa(string nama, int umur, string kelas) : base(nama, umur)
        {
            this.Kelas = kelas;
        }

        public override void Aktivitas()
        {
            Console.WriteLine($"{Nama} beraktivitas sebagai siswa fokus UTBK.");
        }

        public override void InfoOrang()
        {
            base.InfoOrang();
            Console.WriteLine($"Kelas: {Kelas}");
        }

        public void Belajar()
        {
            Console.WriteLine($"{Nama} sedang belajar di kelas.");
        }
    }
        public class SiswaSD : Siswa
        {
            public SiswaSD(string nama, int umur, string kelas) : base(nama, umur, kelas) { }

            public override void Aktivitas()
            {
                Console.WriteLine($"{Nama} Sedang menjadi siswa SD.");
            }


            public void Main()
            {
                Console.WriteLine($"{Nama} sedang ke kantin.");
            }
        }


        public class SiswaSMA : Siswa
        {
            public SiswaSMA(string nama, int umur, string kelas) : base(nama, umur, kelas) { }

            public override void Aktivitas()
            {
                Console.WriteLine($"{Nama} sedang dalam mode fokus ujian.");
            }

            public void UjianNasional()
            {
                Console.WriteLine($"{Nama} sedang praktikum.");
            }
        }
    
}

