using System;
using System.Collections.Generic;
using System.Text;
namespace SOAL_F_SISTEM_SEKOLAH
{
    public class Orang
    {
        public string _nama;
        public int _umur;

        public string Nama
        {
            get { return _nama; }
            set
            {
                if (value == "")
                {
                    Console.WriteLine("Nama harus diisi!");
                }
                else
                {
                    _nama = value;
                }
            }
        }
        public int Umur
        {
            get { return _umur; }
            set
            {
                if (value <= 0)
                {
                    Console.WriteLine("Umur harus lebih dari 0 tahun!");
                }
                else 
                {
                    _umur = value;
                }
            }
        }

        public Orang(string nama, int umur)
        {
           this.Nama = nama;
           this.Umur = umur;
        }
        public virtual void Aktivitas()
        {
            Console.WriteLine($"{Nama} sedang bernafas.");
        }
        public virtual void InfoOrang()
        {
            Console.WriteLine($"Nama: {Nama}");
            Console.WriteLine($"Umur: {Umur} tahun");
        }
    }
}


