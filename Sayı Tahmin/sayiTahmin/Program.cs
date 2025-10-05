// Author: Engin ARSLAN (arslanengin.com.tr) - Datetime: 05.10.2025 05:44

Console.WriteLine("Sayı Tahmin Uygulamasına Hoşgeldiniz");
Console.WriteLine("Doğru sayıyı 5 denemede bulmaya çalışın!\n");

Random random = new Random();
int rastgeleSayi = random.Next(1, 51); // 1 ile 50 arasında rastgele sayı üretir
int tahmin = 0;
int tahminSayisi = 0;
const int maxTahminSayisi = 5;
bool oyunBitti = false;
int soruMetni = 1; // Soru metni için sayaç

List<int> tahminler = new List<int>(); // Tahminleri saklamak için tam sayı listesi

Console.WriteLine($"!TEST AMAÇLI Rastegele Tutulan Sayı: {rastgeleSayi}");
while (!oyunBitti) // Oyun bitene kadar döngü
{
    if (soruMetni == 1)
    {
        Console.Write("1 ile 100 arasında bir sayı tuttum. Bakalım kaç denemede bileceksin? ");
        soruMetni++;
    }
    else
    {
        Console.Write("Tahmininiz: ");
    }

    string? input = Console.ReadLine();
    if (int.TryParse(input, out tahmin)) // Kullanıcı girdisini tam sayıya dönüştürmeye çalış (hata kontrolü) sadece tam sayılar kabul edilecek
    {
        tahminSayisi++;

        // Kullanıcı tahmin girdikten sonra tahminleri listeye ekle
        tahminler.Add(tahmin);

        if (tahmin < rastgeleSayi)
        {
            Console.Clear();
            Console.WriteLine($"Kalan tahmin: {maxTahminSayisi - tahminSayisi} - Son deneme sayısı: {tahmin}\n");
            Console.WriteLine("DAHA YÜKSEK");
        }
        else if (tahmin > rastgeleSayi)
        {
            Console.Clear();
            Console.WriteLine($"Kalan tahmin: {maxTahminSayisi - tahminSayisi} - Son deneme sayısı: {tahmin}\n");
            Console.WriteLine("DAHA DÜŞÜK");
        }
        else
        {
            Console.Clear();

            if (tahminSayisi == 1)
            {
                Console.WriteLine($"MÜKEMMEL! Doğru sayıyı ({rastgeleSayi}) İlk denemede bildiniz!\n");
            }
            else
            {
                Console.WriteLine($"Tebrikler! {tahminSayisi}. denemede doğru tahminde bulundunuz.\n");
                Console.WriteLine("Tutulan sayı: " + rastgeleSayi);

                Console.WriteLine("Tahminleriniz: ");
                for (int i = 0; i < tahminler.Count; i++)
                {
                    Console.WriteLine($"Deneme {i + 1}: {tahminler[i]}");
                }
                Console.WriteLine("\n");
            }

            oyunBitti = true;

            Console.Write("Tekrar oynamak için herhangi bir tuş ardından Enter'a basın... ");
            string? tekrarOyna = Console.ReadLine();
            if (!string.IsNullOrEmpty(tekrarOyna))
            {
                // Oyunu sıfırla
                rastgeleSayi = random.Next(1, 51); // 1 ile 50 arasında yeni rastgele sayı üretir
                tahminSayisi = 0;
                tahminler.Clear();
                oyunBitti = false;
                Console.Clear();
                soruMetni = 1; // Soru metnini tekrar başlat

                Console.WriteLine("Sayı Tahmin Uygulamasına Hoşgeldiniz");
                Console.WriteLine("Doğru sayıyı 5 denemede bulmaya çalışın!\n");
            }
            else
            {
                Console.Clear();
                Console.WriteLine("Oyunu kapatmak için herhangi bir tuşa basın...");
                Console.ReadKey(); // exe penceresinin hemen kapanmaması için
                break;
            }

        }
        if (tahminSayisi >= maxTahminSayisi && !oyunBitti)
        {
            Console.Clear();
            Console.WriteLine($"Üzgünüm, hakkınız bitti. Doğru sayı {rastgeleSayi} idi.\n");
            oyunBitti = true;

            Console.Write("Tekrar oynamak için herhangi bir tuş ardından Enter'a basın... ");
            string? tekrarOyna = Console.ReadLine();
            if (!string.IsNullOrEmpty(tekrarOyna))
            {
                // Oyunu sıfırla
                rastgeleSayi = random.Next(1, 101);
                tahminSayisi = 0;
                tahminler.Clear();
                oyunBitti = false;
                Console.Clear();
                soruMetni = 1; // Soru metnini tekrar başlat
                Console.WriteLine("Sayı Tahmin Uygulamasına Hoşgeldiniz");
                Console.WriteLine("Doğru sayıyı 5 denemede bulmaya çalışın!\n");
            }
            else
            {
                Console.Clear();
                Console.WriteLine("Oyunu kapatmak için herhangi bir tuşa basın...");
                Console.ReadKey(); // exe penceresinin hemen kapanmaması için
                break;
            }
        }
    }
    else
    {
        Console.Clear();
        Console.WriteLine("Lütfen geçerli bir sayı girin.");
    }
}

Console.ReadKey(); // exe penceresinin hemen kapanmaması için