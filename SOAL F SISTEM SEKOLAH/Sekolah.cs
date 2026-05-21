using System;
using System.Collections.Generic;
using System.Text;

namespace SOAL_F_SISTEM_SEKOLAH
{
    public class Sekolah 
    {
        // Koleksi Orang
        private List<Orang> _listOrang;

        public List<Orang> ListOrang
        {
            get { return _listOrang; }
            set
            {
                if (value == null)
                {
                    Console.WriteLine("Data orang harus diisi!");
                }
                else
                {
                    _listOrang = value;
                }
            }
        }

        public Sekolah()
        {
            _listOrang = new List<Orang>();
        }


        // 5a. TambahOrang
        public void TambahOrang(Orang orang)
        {
            ListOrang.Add(orang);
            Console.WriteLine($"{orang.Nama} telah didaftarkan ke SMAN 1 Jember.");
        }

        // 5b. DaftarOrang
        public void DaftarOrang()
        {
            if (ListOrang.Count == 0)
            {
                Console.WriteLine("Belum ada orang yang terdaftar di SMAN 1 Jember.");
                return;
            }

            foreach (var orang in ListOrang)
            {
                orang.InfoOrang();
                Console.WriteLine("");
            }
        }
    }
}
    

