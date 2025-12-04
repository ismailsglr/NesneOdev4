import java.util.ArrayList;
import java.util.List;
import java.util.Optional;
import java.util.Random;
import java.util.Scanner;
import java.util.UUID;

abstract class KuantumNesnesi {
    private final String id;
    private final int tehlikeSeviyesi;
    private double stabilite;

    protected KuantumNesnesi(String id, double stabilite, int tehlikeSeviyesi) {
        this.id = id;
        this.tehlikeSeviyesi = tehlikeSeviyesi;
        setStabilite(stabilite);
    }

    public String getId() {
        return id;
    }

    public double getStabilite() {
        return stabilite;
    }

    public String durumBilgisi() {
        return getClass().getSimpleName() + " - " + id + " | Stabilite: " + String.format("%.1f", stabilite);
    }

    protected void azaltStabilite(double miktar) {
        setStabilite(stabilite - miktar);
        if (stabilite <= 0) {
            throw new KuantumCokusuException("Patlayan nesne: " + id);
        }
    }

    protected void arttirStabilite(double miktar) {
        setStabilite(stabilite + miktar);
    }

    private void setStabilite(double deger) {
        if (deger < 0) {
            stabilite = 0;
        } else if (deger > 100) {
            stabilite = 100;
        } else {
            stabilite = deger;
        }
    }

    public abstract void analizEt();
}

interface IKritik {
    void acilDurumSogutmasi();
}

class VeriPaketi extends KuantumNesnesi {
    public VeriPaketi(String id, double stabilite) {
        super(id, stabilite, 2);
    }

    @Override
    public void analizEt() {
        System.out.println("Veri içeriği okundu.");
        azaltStabilite(5);
    }
}

class KaranlikMadde extends KuantumNesnesi implements IKritik {
    public KaranlikMadde(String id, double stabilite) {
        super(id, stabilite, 7);
    }

    @Override
    public void analizEt() {
        System.out.println("Karanlık madde dalgalanıyor...");
        azaltStabilite(15);
    }

    @Override
    public void acilDurumSogutmasi() {
        arttirStabilite(50);
        System.out.println("Karanlık madde soğutuldu.");
    }
}

class AntiMadde extends KuantumNesnesi implements IKritik {
    public AntiMadde(String id, double stabilite) {
        super(id, stabilite, 10);
    }

    @Override
    public void analizEt() {
        System.out.println("Evrenin dokusu titriyor...");
        azaltStabilite(25);
    }

    @Override
    public void acilDurumSogutmasi() {
        arttirStabilite(50);
        System.out.println("Anti madde güçlükle soğutuldu.");
    }
}

class KuantumCokusuException extends RuntimeException {
    public KuantumCokusuException(String mesaj) {
        super(mesaj);
    }
}

public class Main {
    private static final Random RNG = new Random();

    public static void main(String[] args) {
        Scanner scanner = new Scanner(System.in);
        List<KuantumNesnesi> envanter = new ArrayList<>();
        try {
            while (true) {
                menuYaz();
                String secim = scanner.nextLine().trim();
                switch (secim) {
                    case "1":
                        KuantumNesnesi yeni = rastgeleNesne();
                        envanter.add(yeni);
                        System.out.println(yeni.getId() + " envantere eklendi.");
                        break;
                    case "2":
                        if (envanter.isEmpty()) {
                            System.out.println("Depo şu an boş.");
                        } else {
                            for (KuantumNesnesi nesne : envanter) {
                                System.out.println(nesne.durumBilgisi());
                            }
                        }
                        break;
                    case "3":
                        System.out.print("Analiz edilecek ID: ");
                        String hedefId = scanner.nextLine().trim();
                        Optional<KuantumNesnesi> hedef = nesneBul(envanter, hedefId);
                        if (hedef.isPresent()) {
                            hedef.get().analizEt();
                            System.out.println("Yeni durum: " + hedef.get().durumBilgisi());
                        } else {
                            System.out.println("ID bulunamadı.");
                        }
                        break;
                    case "4":
                        System.out.print("Soğutulacak ID: ");
                        String sogutId = scanner.nextLine().trim();
                        Optional<KuantumNesnesi> sogut = nesneBul(envanter, sogutId);
                        if (sogut.isEmpty()) {
                            System.out.println("ID bulunamadı.");
                        } else if (sogut.get() instanceof IKritik kritik) {
                            kritik.acilDurumSogutmasi();
                            System.out.println("Yeni durum: " + sogut.get().durumBilgisi());
                        } else {
                            System.out.println("Bu nesne soğutulamaz!");
                        }
                        break;
                    case "5":
                        System.out.println("Vardiya tamamlandı, çıkılıyor...");
                        return;
                    default:
                        System.out.println("Geçersiz seçim.");
                        break;
                }
            }
        } catch (KuantumCokusuException ex) {
            System.out.println("SİSTEM ÇÖKTÜ! TAHLİYE BAŞLATILIYOR...");
            System.out.println(ex.getMessage());
        } finally {
            scanner.close();
        }
    }

    private static void menuYaz() {
        System.out.println("\nKUANTUM AMBARI KONTROL PANELİ");
        System.out.println("1. Yeni Nesne Ekle");
        System.out.println("2. Tüm Envanteri Listele");
        System.out.println("3. Nesneyi Analiz Et");
        System.out.println("4. Acil Durum Soğutması Yap");
        System.out.println("5. Çıkış");
        System.out.print("Seçiminiz: ");
    }

    private static Optional<KuantumNesnesi> nesneBul(List<KuantumNesnesi> envanter, String id) {
        return envanter.stream()
                .filter(n -> n.getId().equalsIgnoreCase(id))
                .findFirst();
    }

    private static KuantumNesnesi rastgeleNesne() {
        String id = UUID.randomUUID().toString().replace("-", "").substring(0, 6);
        double baslangic = 60 + RNG.nextInt(41);
        int tur = RNG.nextInt(3);
        if (tur == 0) {
            return new VeriPaketi(id, baslangic);
        } else if (tur == 1) {
            return new KaranlikMadde(id, baslangic);
        } else {
            return new AntiMadde(id, baslangic);
        }
    }
}

