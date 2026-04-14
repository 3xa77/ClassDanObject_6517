using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassDanObject_6517
{
    internal class Program
    {
        static void Main(string[] args)
        {
             // membuat objek dari class Mahasiswa
             Mahasiswa saya = new Mahasiswa();  
            Mahasiswa kamu = new Mahasiswa();

            // mengeset nilai properties objek saya dan kamu
            saya.Nim = "12345";
            saya.Nama = " budi";
            saya.Ipk = 4.0f;

            kamu.Nim = "54321";
            kamu.Nama = "agus";
            kamu.Ipk = 3.5f;

            // mangil method registrasi dan isi krs
            saya.Registrasi();
            saya.IsiKrs();

            kamu.Registrasi();
            kamu.IsiKrs();

            Console.ReadKey();
        }
    }
}
