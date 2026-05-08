using Gelişmiş_Randevu_Sistemi;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Gelişmiş_Randevu_Sistemi.Randevu;

namespace GelişmişRandevuSistemi
{
    internal class Program
    {


        static void Main(string[] args)
        {
            int secim;
            string arananTc;

            List<Hasta> hastalar = new List<Hasta>();
            Hasta hasta1 = new Hasta("ALi" , "Arslan" , "11111111110" , "05004003020");
            Hasta hasta2 = new Hasta("Ahmet" , "Kaya" , "11111111111" , "05004003021");
            Hasta hasta3 = new Hasta("Ayşe" , "Yılmaz" , "11111111112" , "05004003022");
            Hasta hasta4 = new Hasta("Efe" , "Demir" , "11111111113" , "05004003023");
            Hasta hasta5 = new Hasta("Mehmet" , "Su" , "11111111114" , "05004003024");

            hastalar.Add(hasta1);
            hastalar.Add(hasta2);
            hastalar.Add(hasta3);
            hastalar.Add(hasta4);
            hastalar.Add(hasta5);


            do
            {

                

                Console.WriteLine("1-Kayıtlı Hastaları Listele");
                Console.WriteLine("2-TC ile Hasta Bul ve İşlem Yap");
                Console.WriteLine("0-Çıkış Yap");
                Console.Write("Yapmak İstediğiniz İşlemi Seçin: ");
                secim = int.Parse(Console.ReadLine());

                if (secim == 1)
                {
                    Console.Clear();
                    foreach (var hasta in hastalar)
                    {
                        Console.WriteLine("Hasta Adı: " + hasta.HastaAdi + " " + hasta.HastaSoyadi);
                        Console.WriteLine("Hasta Kimlik: " + hasta.HastaKimlik);
                        Console.WriteLine("Hasta Telefon: " + hasta.HastaTelefon);
                        Console.WriteLine("---------------------------------------");
                    }
                }
                else if (secim==2)
                {
                    Console.Clear();
                    Console.Write("Aranan hastanın TC sini yazınız: ");
                    arananTc = Console.ReadLine().Trim();
                    Hasta bulunanHasta = hastalar.Find(h => h.HastaKimlik.Trim() == arananTc);
                    if (bulunanHasta == null)
                    {
                        Console.WriteLine("Hasta Bulunamadı");
                    }
                    else
                    {
                        int islemSecim;
                        Console.WriteLine("Bulunan Hasta: " + bulunanHasta);
                        Console.WriteLine("1-Randevu Al\n2-Randevu İptali\n3-Randevu Değiştirme");
                        Console.Write("Yapmak İstediğiniz İşlemi Yazınız: ");
                        islemSecim = int.Parse(Console.ReadLine());
                        if (islemSecim == 1)
                        {
                            Console.Clear();
                            Console.WriteLine("1- Diş");
                            Console.WriteLine("2- Göz");
                            Console.WriteLine("3- Dahiliye");
                            Console.WriteLine("4- KBB");
                            Console.Write("Hangi Polikinliğe Randevu Almak istersiniz: ");
                            int polSecimSayı = int.Parse(Console.ReadLine());
                            RandevuTipi secilenPolikinlik = (RandevuTipi)polSecimSayı;

                            DateTime randevuTime;
                            Console.Write("\nHangi Saate Randevu Almak İstersiniz (gün.ay.yıl saat:dakika): ");
                            string giris = Console.ReadLine();

                            if (DateTime.TryParse(giris, out randevuTime))
                            {
                                Console.WriteLine("Tarih başarıyla kaydedildi: " + randevuTime);
                            }
                            else
                            {
                                Console.WriteLine("Hatalı tarih formatı! Lütfen tekrar deneyin.");
                            }

                            Randevu yeniRandevu = new Randevu(secilenPolikinlik, randevuTime, bulunanHasta);
                            bulunanHasta.RandevuEkle(yeniRandevu);

                            Console.WriteLine($"\nBaşarılı: {bulunanHasta.HastaAdi} için {secilenPolikinlik} randevusu {randevuTime} tarihine oluşturuldu.");

                        }

                        else if (islemSecim == 2)
                        {
                            Console.Clear();
                            if (bulunanHasta.Randevular.Count == 0)
                            {
                                Console.WriteLine("\n[!] Bu hastaya ait kayıtlı randevu bulunamadı.");
                            }
                            else
                            {
                                Console.WriteLine($"\n--- {bulunanHasta.HastaAdi} İsimli Hastanın Randevuları ---");
                                for (int i = 0; i < bulunanHasta.Randevular.Count; i++)
                                {
                                    var r = bulunanHasta.Randevular[i];
                                    Console.WriteLine($"{i + 1}. Bölüm: {r.RandevuTuru} | Tarih: {r.Randevuaslangic}");
                                }

                                Console.Write("\nİptal etmek istediğiniz randevunun numarasını girin: ");
                                int silinecekNo = int.Parse(Console.ReadLine());

                                if (silinecekNo > 0 && silinecekNo <= bulunanHasta.Randevular.Count)
                                {
                                    bulunanHasta.Randevular.RemoveAt(silinecekNo - 1);
                                    Console.WriteLine("Randevu başarıyla iptal edildi.");
                                }
                                else
                                {
                                    Console.WriteLine("Geçersiz numara seçtiniz!");
                                }
                            }
                        }

                        else if (islemSecim == 3)
                        {
                            Console.Clear();
                            if (bulunanHasta.Randevular.Count == 0)
                            {
                                Console.WriteLine("\n[!] Değiştirilecek randevu bulunamadı.");
                            }
                            else
                            {
                                for (int i = 0; i < bulunanHasta.Randevular.Count; i++)
                                {
                                    var r = bulunanHasta.Randevular[i];
                                    Console.WriteLine($"{i + 1}. {r.RandevuTuru} - {r.Randevuaslangic}");
                                }

                                Console.Write("Değiştirmek istediğiniz randevu no: ");
                                int degisimNo = int.Parse(Console.ReadLine());

                                if (degisimNo > 0 && degisimNo <= bulunanHasta.Randevular.Count)
                                {
                                    var secilenRandevu = bulunanHasta.Randevular[degisimNo - 1];

                                    Console.Write("Yeni Tarihi Giriniz (gün.ay.yıl saat:dakika): ");
                                    DateTime yeniTarih = DateTime.Parse(Console.ReadLine());

                                    secilenRandevu.Randevuaslangic = yeniTarih;
                                    secilenRandevu.RandevuBitis = yeniTarih.AddMinutes(30);

                                    Console.WriteLine("Randevu tarihi başarıyla güncellendi.");
                                }
                            }
                        }

                        else
                        {
                            Console.Clear();
                            Console.WriteLine("Hatalı tuşlama yaptınız!");
                        }
                    }
                }
                else
                {
                    Console.WriteLine("Hatalı tuşlama yaptınız!");
                }
            } while (secim != 0);

            
        }
    }
}

//Randevu r = new Randevu(Randevu.RandevuTipi.Dis, DateTime.Now, DateTime.Now.AddHours(1), bulunanHasta);