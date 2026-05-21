using SOAL_F_SISTEM_SEKOLAH;
using System;
using System.Collections.Generic;
class Program
{

    static void Main(string[] args)
    {

        Sekolah SMAN1Jember = new Sekolah();


        SiswaSMA siswaRajin = new SiswaSMA("Rafif", 19, "Mipa 1");
        SiswaSMA siswaPintar = new SiswaSMA("Rayhan", 18, "Mipa 2");
        GuruMatematika guruMTK = new GuruMatematika("Bu Putri", 40);
        GuruBahasa guruBahasa = new GuruBahasa("Pak Eko", 59);


        siswaRajin.Aktivitas();
        guruBahasa.Aktivitas();

        Console.WriteLine();
        guruMTK.MengajarHitung();

        Console.WriteLine();
        guruMTK.InfoOrang();

        Console.WriteLine();
        Orang siswaKecil = new SiswaSD("Divo", 10, "4 SD");
        siswaKecil.Aktivitas();
        Console.WriteLine();

        SMAN1Jember.TambahOrang(siswaRajin);
        SMAN1Jember.TambahOrang(siswaPintar);
        SMAN1Jember.TambahOrang(guruMTK);
        SMAN1Jember.TambahOrang(guruBahasa);
        Console.WriteLine();

        SMAN1Jember.DaftarOrang();
    }
}


