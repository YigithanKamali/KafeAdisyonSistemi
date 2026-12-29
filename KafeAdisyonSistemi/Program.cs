using System;
using System.Collections.Generic;
using System.Linq;
using System.Security;
using System.Text;
using System.Threading.Tasks;

namespace KafeAdisyonSistemi {
    internal class Program {
        static void Main(string[] args) {
            // ismini sordum ki aşağıda ismiyle sesleneyim
            Console.Write("Adınız: ");
            string ad = Console.ReadLine();

            // kisiSayisi masadaki kişi sayısı, basarili de giriş doğru mu onu tutuyor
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

            // ürünleri ve fiyatları dizide tuttum, sıraları aynı yani 0. ürünün fiyatı 0. fiyat
            string[] urunler = { "Çay", "Latte", "Americano", "Caramel Latte", "Türk Kahve", "Limonata", "Su", "Tatlılar" };
            decimal[] fiyatlar = { 30, 140, 110, 150, 90, 110, 20, 180 };

            // for ile menüyü yazdırdım hizalı gözüksün diye de boşluk verdim
            for (int i = 0; i < urunler.Length; i++) {
                Console.WriteLine($"{urunler[i],-12}{fiyatlar[i],5} TL ");
            }
            // siparisler ne alındığını, sahipler de kimin aldığını tutuyor
            List<int> siparisler = new List<int>();
            List<int> sahipler = new List<int>();
            int secim;
            // kişi sayısı kadar döndürdüm ki herkes siparişini söylesin
            for (int i = 1; i <= kisiSayisi; i++) {
                do {
                    Console.WriteLine("Siparişiniz nedir (1 le 8 aras sipariş numaramızdır.) ? ");
                    basarili = int.TryParse(Console.ReadLine(), out secim);
                    if (!basarili || 1 > secim || urunler.Length < secim) {
                        Console.WriteLine("Fazla sipariş tekrar deneyiniz!");
                        basarili = false;
                    }
                } while (!basarili);
                // dizi 0dan başladığı için 1 çıkarıp ekledim, kimin aldığını da yanına yazdım
                siparisler.Add(secim - 1);
                sahipler.Add(i);
            }
            // toplamı 0dan başlattım sonra her siparişin fiyatını üstüne ekledim
            decimal toplam = 0;
            foreach (int indeks in siparisler) {
                Console.WriteLine($"{urunler[indeks]} , {fiyatlar[indeks]}");
                toplam = toplam + fiyatlar[indeks];

            }
            Console.WriteLine(($"{toplam} TL hesabınız"));

            // islem menüde ne seçildiği, kisi de hangi kişiden bahsettiğimiz
            int islem;
            int kisi;

            // 0 yazılana kadar menü tekrar tekrar gelsin diye do while açtım
            do {
                Console.WriteLine("1- Sipariş ekle , 2 - Sipariş Sil , 3 - Adisyon Göster , 4 - Hesabı Öde , 0 - Çıkış");
                basarili = int.TryParse(Console.ReadLine(), out islem);
                // harf girilirse islem 0 olup çıkıyordu o yüzden -1 yaptım
                if (!basarili) {
                    islem = -1;
                }
                // switch ile seçilen işleme gittim
                switch (islem) {
                    // sipariş ekleme
                    case 1:
                        // önce kimin ekleyeceğini sordum, olmayan kişi yazılırsa tekrar soruyor
                        do {
                            Console.WriteLine("Kaçıncı kişi eklemek istiyor ? ");
                            basarili = int.TryParse((Console.ReadLine()), out kisi);
                            if (1 > kisi || kisi > kisiSayisi) {
                                Console.WriteLine("Olmayan kişiye yazdırdınız tekrar deneyiniz!");
                                basarili = false;
                            }
                        } while (!basarili);



                        Console.WriteLine("Eklemek istediğiniz siparişiniz nedir");
                        // menüyü tekrar gösterdim numaralar 1den başlasın diye i + 1 yaptım
                        for (int i = 0; i < urunler.Length; i++) {
                            Console.WriteLine($"{i + 1} - {urunler[i],-15}{fiyatlar[i],5} TL ");
                        }
                        do {
                            Console.WriteLine("Siparişiniz nedir (1 le 8 aras sipariş numaramızdır.) ? ");
                            basarili = int.TryParse(Console.ReadLine(), out secim);
                            if (!basarili || 1 > secim || urunler.Length < secim) {
                                Console.WriteLine("Fazla sipariş tekrar deneyiniz!");
                                basarili = false;
                            }
                        } while (!basarili);
                        // iki listeye de ekledim ki karışmasın
                        siparisler.Add(secim - 1);
                        sahipler.Add(kisi);
                        break;
                    // sipariş silme
                    case 2:
                        Console.WriteLine("Silmek isteediğiniz siparişiniz nedir");
                        // hiç sipariş yoksa silinecek birşey de yok
                        if (siparisler.Count == 0) {
                            Console.WriteLine("Silinecek sipariş yok");
                        } else {
                            // siparişleri numaralı yazdırdım ki hangisini sileceğini seçsin
                            for (int i = 0; i < siparisler.Count; i++) {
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
                            // iki listeden de aynı sıradakini sildim
                            siparisler.RemoveAt(secim - 1);
                            sahipler.RemoveAt(secim - 1);
                            Console.WriteLine("Siparişiniz silindi");
                        }
                        break;
                    // adisyon gösterme
                    case 3:
                        Console.WriteLine("Adisyonunuz");
                        // toplamı sıfırladım yoksa her baktığımda üstüne ekliyordu
                        toplam = 0;
                        foreach (int indeks in siparisler) {
                            Console.WriteLine($"{urunler[indeks]} , {fiyatlar[indeks]}");
                            toplam = toplam + fiyatlar[indeks];

                        }
                        Console.WriteLine(($"{toplam} TL hesabınız"));

                        break;
                    // hesap ödeme, herkes kendi hesabını ödüyor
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
                        // sadece o kişinin siparişlerini bulup topladım
                        for (int i = 0; i < siparisler.Count; i++) {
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

                            // 1 nakit 2 kart, başka birşey yazılırsa tekrar soruyor
                            int tur;
                            do {
                                Console.WriteLine("1- Nakit , 2 - Kart");
                                basarili = int.TryParse(Console.ReadLine(), out tur);
                            } while (!basarili || (tur != 1 && tur != 2));

                            // nakitse verilen parayı aldım para yetene kadar soruyor
                            if (tur == 1) {
                                decimal para;
                                do {
                                    Console.WriteLine("Verilen Para: ");
                                    // nokta yazılınca 100.50 yi 10050 sanıyordu o yüzden noktayı virgüle çevirdim
                                    basarili = decimal.TryParse(Console.ReadLine().Replace(".", ","), out para);
                                    // para yetmezse uyarı versin
                                    if (!basarili || para < toplam) {
                                        Console.WriteLine($"Yetersiz veya hatalı tutar, en az {toplam} TL giriniz!");
                                    }
                                } while (!basarili || para < toplam);
                                Console.WriteLine($"Para üstü: {para - toplam} TL");
                            }

                            // ödenenleri sondan başa sildim çünkü baştan silince elemanlar kayıp atlanıyor
                            for (int i = siparisler.Count - 1; i >= 0; i--) {
                                if (sahipler[i] == kisi) {
                                    siparisler.RemoveAt(i);
                                    sahipler.RemoveAt(i);
                                }
                            }
                            Console.WriteLine("Ödeme alındı, teşekkürler");
                        }
                        break;
                    // çıkış
                    case 0:
                        Console.WriteLine("Çıkış");
                        break;
                    // menüde olmayan birşey yazılırsa burası çalışıyor
                    default:
                        Console.WriteLine("Lütfen geçerli bir değer giriniz!!!");
                        break;
                }



            } while (islem != 0);

        }
    }
}
