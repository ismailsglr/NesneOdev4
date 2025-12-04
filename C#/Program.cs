using System;
using System.Collections.Generic;

namespace KuantumKaos
{
    abstract class KuantumNesnesi
    {
        private double stabilite;

        protected KuantumNesnesi(string id, double baslangicStabilitesi, int tehlikeSeviyesi)
        {
            ID = id;
            TehlikeSeviyesi = tehlikeSeviyesi;
            Stabilite = baslangicStabilitesi;
        }

        public string ID { get; }
        public int TehlikeSeviyesi { get; }

        public double Stabilite
        {
            get => stabilite;
            protected set => stabilite = Math.Max(0, Math.Min(100, value));
        }

        protected void AzaltStabilite(double miktar)
        {
            Stabilite -= miktar;
            if (Stabilite <= 0)
            {
                throw new KuantumCokusuException($"Patlayan nesne: {ID}");
            }
        }

        protected void ArttirStabilite(double miktar)
        {
            Stabilite += miktar;
        }

        public string DurumBilgisi()
        {
            return $"{GetType().Name} - {ID} | Stabilite: {Stabilite:0.0}";
        }

        public abstract void AnalizEt();
    }

    interface IKritik
    {
        void AcilDurumSogutmasi();
    }

    class VeriPaketi : KuantumNesnesi
    {
        public VeriPaketi(string id, double stabilite) : base(id, stabilite, 2)
        {
        }

        public override void AnalizEt()
        {
            Console.WriteLine("Veri içeriği okundu.");
            AzaltStabilite(5);
        }
    }

    class KaranlikMadde : KuantumNesnesi, IKritik
    {
        public KaranlikMadde(string id, double stabilite) : base(id, stabilite, 7)
        {
        }

        public override void AnalizEt()
        {
            Console.WriteLine("Karanlık madde dalgalanıyor...");
            AzaltStabilite(15);
        }

        public void AcilDurumSogutmasi()
        {
            ArttirStabilite(50);
            Console.WriteLine("Karanlık madde soğutuldu.");
        }
    }

    class AntiMadde : KuantumNesnesi, IKritik
    {
        public AntiMadde(string id, double stabilite) : base(id, stabilite, 10)
        {
        }

        public override void AnalizEt()
        {
            Console.WriteLine("Evrenin dokusu titriyor...");
            AzaltStabilite(25);
        }

        public void AcilDurumSogutmasi()
        {
            ArttirStabilite(50);
            Console.WriteLine("Anti madde güçlükle soğutuldu.");
        }
    }

    class KuantumCokusuException : Exception
    {
        public KuantumCokusuException(string mesaj) : base(mesaj)
        {
        }
    }

    class Program
    {
        private static readonly Random Rng = new();

        static void Main()
        {
            var envanter = new List<KuantumNesnesi>();
            try
            {
                while (true)
                {
                    MenuYaz();
                    var secim = Console.ReadLine();
                    switch (secim)
                    {
                        case "1":
                            var yeni = RastgeleNesne();
                            envanter.Add(yeni);
                            Console.WriteLine($"{yeni.ID} envantere eklendi.");
                            break;
                        case "2":
                            if (envanter.Count == 0)
                            {
                                Console.WriteLine("Depo bomboş.");
                            }
                            else
                            {
                                foreach (var nesne in envanter)
                                {
                                    Console.WriteLine(nesne.DurumBilgisi());
                                }
                            }
                            break;
                        case "3":
                            Console.Write("Analiz edilecek ID: ");
                            var hedefId = Console.ReadLine();
                            var hedef = NesneBul(envanter, hedefId);
                            if (hedef == null)
                            {
                                Console.WriteLine("Böyle bir nesne yok.");
                            }
                            else
                            {
                                hedef.AnalizEt();
                                Console.WriteLine("Yeni durum: " + hedef.DurumBilgisi());
                            }
                            break;
                        case "4":
                            Console.Write("Soğutulacak ID: ");
                            var sogutId = Console.ReadLine();
                            var sogutulacak = NesneBul(envanter, sogutId);
                            if (sogutulacak == null)
                            {
                                Console.WriteLine("ID bulunamadı.");
                            }
                            else if (sogutulacak is IKritik kritik)
                            {
                                kritik.AcilDurumSogutmasi();
                                Console.WriteLine("Yeni durum: " + sogutulacak.DurumBilgisi());
                            }
                            else
                            {
                                Console.WriteLine("Bu nesne soğutulamaz!");
                            }
                            break;
                        case "5":
                            Console.WriteLine("Vardiya bitti, çıkılıyor...");
                            return;
                        default:
                            Console.WriteLine("Geçersiz seçim.");
                            break;
                    }
                }
            }
            catch (KuantumCokusuException ex)
            {
                Console.WriteLine("SİSTEM ÇÖKTÜ! TAHLİYE BAŞLATILIYOR...");
                Console.WriteLine(ex.Message);
            }
        }

        static void MenuYaz()
        {
            Console.WriteLine("\nKUANTUM AMBARI KONTROL PANELİ");
            Console.WriteLine("1. Yeni Nesne Ekle");
            Console.WriteLine("2. Tüm Envanteri Listele");
            Console.WriteLine("3. Nesneyi Analiz Et");
            Console.WriteLine("4. Acil Durum Soğutması Yap");
            Console.WriteLine("5. Çıkış");
            Console.Write("Seçiminiz: ");
        }

        static KuantumNesnesi? NesneBul(List<KuantumNesnesi> envanter, string? id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return null;
            }

            foreach (var nesne in envanter)
            {
                if (nesne.ID.Equals(id, StringComparison.OrdinalIgnoreCase))
                {
                    return nesne;
                }
            }
            return null;
        }

        static KuantumNesnesi RastgeleNesne()
        {
            var id = Guid.NewGuid().ToString("N")[..6];
            var baslangic = Rng.Next(60, 101);
            return Rng.Next(0, 3) switch
            {
                0 => new VeriPaketi(id, baslangic),
                1 => new KaranlikMadde(id, baslangic),
                _ => new AntiMadde(id, baslangic)
            };
        }
    }
}

