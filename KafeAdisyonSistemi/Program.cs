using System;
using System.Collections.Generic;
using System.Linq;
using System.Security;
using System.Text;
using System.Threading.Tasks;

namespace KafeAdisyonSistemi {
    internal class Program {
        static void Main(string[] args) {
            Console.Write("Adınız: ");
            string ad = Console.ReadLine();

            int kisiSayisi;
            bool basarili;

            // do while açtım ki yanlış birşey girilirse falan tekrar döndürülsün
            do { 
                Console.Write($"Merhaba {ad} Kaç kişi geleceksiniz (1-6)");
                basarili = int.TryParse(Console.ReadLine(), out kisiSayisi);

                //doğru girilip girilmediği kontrol edildi.
                if (!basarili || kisiSayisi < 1 || kisiSayisi > 6) { 
                    Console.WriteLine("Geçersiz giriş, tekrar deneyiniz!");
                    basarili = false;
                }
            } while (!basarili);

            string[] urunler = { "Çay", "Latte", "Americano", "Caramel Latte", "Türk Kahve", "Limonata", "Su", "Tatlılar" };
            decimal[] fiyatlar = { 30, 140, 110, 150, 90, 110, 20, 180 };

            for(int i = 0; i < urunler.Length; i++) {
                Console.WriteLine($"{urunler[i],-12}{fiyatlar[i],5} TL ");
            }
            List<int> siparisler = new List<int>();
            List<int> sahipler = new List<int>();
            int secim;
            for(int i = 1;i <= kisiSayisi; i++) {
                do {
                    Console.WriteLine("Siparişiniz nedir (1 le 8 aras sipariş numaramızdır.) ? ");
                    basarili = int.TryParse(Console.ReadLine(), out secim);
                    if(!basarili || 1 > secim || urunler.Length < secim ) {
                        Console.WriteLine("Fazla sipariş tekrar deneyiniz!");
                        basarili = false;
                    }
                }while (!basarili);
                siparisler.Add( secim - 1);
                sahipler.Add(i);
            }
            decimal toplam = 0;
                foreach(int indeks in siparisler) {
                    Console.WriteLine($"{urunler[indeks]} , {fiyatlar[indeks]}");
                    toplam = toplam + fiyatlar[indeks];
                    
                }
            Console.WriteLine(($"{toplam} TL hesabınız"));

            int islem;
            int kisi;

            do {
                Console.WriteLine("1- Sipariş ekle , 2 - Sipariş Sil , 3 - Adisyon Göster , 4 - Hesabı Öde , 0 - Çıkış");
                basarili = int.TryParse(Console.ReadLine(), out islem);
                if (!basarili) {
                    islem = -1;
                }
                switch (islem) {
                    case 1:
                        do {
                            Console.WriteLine("Kaçıncı kişi eklemek istiyor ? ");
                            basarili = int.TryParse((Console.ReadLine()), out kisi);
                            if (1 > kisi || kisi > kisiSayisi) {
                                Console.WriteLine("Olmayan kişiye yazdırdınız tekrar deneyiniz!");
                                basarili = false;
                            }
                        } while (!basarili);

                        
                        
                        Console.WriteLine("Eklemek istediğiniz siparişiniz nedir");
                        for (int i = 0; i < urunler.Length; i++) {
                            Console.WriteLine($"{i+ 1} - {urunler[i],-15}{fiyatlar[i],5} TL ");
                        }
                        do {
                            Console.WriteLine("Siparişiniz nedir (1 le 8 aras sipariş numaramızdır.) ? ");
                            basarili = int.TryParse(Console.ReadLine(), out secim);
                            if (!basarili || 1 > secim || urunler.Length < secim) {
                                Console.WriteLine("Fazla sipariş tekrar deneyiniz!");
                                basarili = false;
                            }
                        } while (!basarili);
                        siparisler.Add(secim - 1);
                        sahipler.Add(kisi);
                        break;
                    case 2:
                        Console.WriteLine("Silmek isteediğiniz siparişiniz nedir");
                        if ( siparisler.Count == 0) {
                            Console.WriteLine("Silinecek sipariş yok");
                        } else {
                                for(int i = 0; i < siparisler.Count; i++) {
                                Console.WriteLine($"{i + 1} - {urunler[siparisler[i]]}");
                            }
                            do {
                                Console.WriteLine($"Kaç numaralı sipariş silinsin ( 1- {siparisler.Count}?) ");
                                basarili = int.TryParse(Console.ReadLine(), out secim);
                                if (!basarili || secim < 1 || secim > siparisler.Count) {
                                    Console.WriteLine("Böyle bir siparişiniz yok !! tekrar deneyiniz");
                                    basarili = false;
                                }
                            } while (!basarili);
                            siparisler.RemoveAt(secim - 1);
                            sahipler.RemoveAt(secim - 1);
                            Console.WriteLine("Siparişiniz silindi");
                        }
                        break;
                    case 3:
                        Console.WriteLine("Adisyonunuz");
                        toplam = 0;
                        foreach (int indeks in siparisler) {
                            Console.WriteLine($"{urunler[indeks]} , {fiyatlar[indeks]}");
                            toplam = toplam + fiyatlar[indeks];

                        }
                        Console.WriteLine(($"{toplam} TL hesabınız"));

                        break;
                    case 4:
                        
                        do {
                            Console.WriteLine($"Kaçıncı kişi ödemek istiyor (1 - {kisiSayisi}) ? ");
                            basarili = int.TryParse((Console.ReadLine()), out kisi);
                            if (kisi < 1 || kisi > kisiSayisi) {
                                Console.WriteLine("Olmayan kişi , tekrar deneyiniz!");
                                basarili = false;
                            }
                        } while (!basarili);
                        toplam = 0;
                        for (int i = 0; i<siparisler.Count; i++) {
                            if (sahipler[i] == kisi) {
                                int indeks = siparisler[i];
                                Console.WriteLine($"{urunler[indeks]} , {fiyatlar[indeks]} TL");
                                toplam += fiyatlar[indeks];
                            }

                        }
                        if (toplam == 0) {
                            Console.WriteLine("Bu kişinin hesabı yok");
                        } else {
                            Console.WriteLine($"Hesabınız {toplam} TL");
                        }
                        int tur;
                        do {
                            Console.WriteLine("1- Nakit , 2 - Kart");
                        }
                        break;
                    case 0:
                        Console.WriteLine("Çıkış");
                        break;
                    default: Console.WriteLine("Lütfen geçerli bir değer giriniz!!!");
                        break;
                }
                    
                
                    
            } while (islem != 0);

        }
    }
}
