const readline = require("readline");

class KuantumCokusuException extends Error {
  constructor(message) {
    super(message);
    this.name = "KuantumCokusuException";
  }
}

class KuantumNesnesi {
  constructor(id, stabilite, tehlikeSeviyesi) {
    if (new.target === KuantumNesnesi) {
      throw new Error("KuantumNesnesi soyut bir sınıftır.");
    }
    this.id = id;
    this.tehlikeSeviyesi = tehlikeSeviyesi;
    this._stabilite = 0;
    this.stabilite = stabilite;
  }

  get stabilite() {
    return this._stabilite;
  }

  set stabilite(value) {
    if (value < 0) {
      this._stabilite = 0;
    } else if (value > 100) {
      this._stabilite = 100;
    } else {
      this._stabilite = value;
    }
  }

  durumBilgisi() {
    return `${this.constructor.name} - ${this.id} | Stabilite: ${this.stabilite.toFixed(
      1
    )}`;
  }

  azaltStabilite(miktar) {
    this.stabilite = this.stabilite - miktar;
    if (this.stabilite <= 0) {
      throw new KuantumCokusuException(`Patlayan nesne: ${this.id}`);
    }
  }

  arttirStabilite(miktar) {
    this.stabilite = this.stabilite + miktar;
  }

  analizEt() {
    throw new Error("AnalizEt metodu uygulanmalı.");
  }
}

class KritikNesne extends KuantumNesnesi {
  acilDurumSogutmasi() {
    throw new Error("AcilDurumSogutmasi metodu uygulanmalı.");
  }
}

class VeriPaketi extends KuantumNesnesi {
  constructor(id, stabilite) {
    super(id, stabilite, 2);
  }

  analizEt() {
    console.log("Veri içeriği okundu.");
    this.azaltStabilite(5);
  }
}

class KaranlikMadde extends KritikNesne {
  constructor(id, stabilite) {
    super(id, stabilite, 7);
  }

  analizEt() {
    console.log("Karanlık madde dalgalanıyor...");
    this.azaltStabilite(15);
  }

  acilDurumSogutmasi() {
    this.arttirStabilite(50);
    console.log("Karanlık madde soğutuldu.");
  }
}

class AntiMadde extends KritikNesne {
  constructor(id, stabilite) {
    super(id, stabilite, 10);
  }

  analizEt() {
    console.log("Evrenin dokusu titriyor...");
    this.azaltStabilite(25);
  }

  acilDurumSogutmasi() {
    this.arttirStabilite(50);
    console.log("Anti madde güçlükle soğutuldu.");
  }
}

function menuYaz() {
  console.log("\nKUANTUM AMBARI KONTROL PANELİ");
  console.log("1. Yeni Nesne Ekle");
  console.log("2. Tüm Envanteri Listele");
  console.log("3. Nesneyi Analiz Et");
  console.log("4. Acil Durum Soğutması Yap");
  console.log("5. Çıkış");
}

function soruSor(rl, mesaj) {
  return new Promise((resolve) => rl.question(mesaj, resolve));
}

function rastgeleNesne() {
  const id = Math.random().toString(16).slice(2, 8);
  const baslangic = 60 + Math.floor(Math.random() * 41);
  const tur = Math.floor(Math.random() * 3);
  if (tur === 0) {
    return new VeriPaketi(id, baslangic);
  }
  if (tur === 1) {
    return new KaranlikMadde(id, baslangic);
  }
  return new AntiMadde(id, baslangic);
}

function nesneBul(envanter, arananId) {
  if (!arananId) {
    return null;
  }
  return (
    envanter.find(
      (nesne) => nesne.id.toLowerCase() === arananId.toLowerCase()
    ) || null
  );
}

async function main() {
  const rl = readline.createInterface({
    input: process.stdin,
    output: process.stdout,
  });
  const envanter = [];
  try {
    while (true) {
      menuYaz();
      const secim = (await soruSor(rl, "Seçiminiz: ")).trim();
      if (secim === "1") {
        const yeni = rastgeleNesne();
        envanter.push(yeni);
        console.log(`${yeni.id} envantere eklendi.`);
      } else if (secim === "2") {
        if (envanter.length === 0) {
          console.log("Depo bomboş.");
        } else {
          envanter.forEach((nesne) => console.log(nesne.durumBilgisi()));
        }
      } else if (secim === "3") {
        const hedefId = (await soruSor(rl, "Analiz edilecek ID: ")).trim();
        const hedef = nesneBul(envanter, hedefId);
        if (!hedef) {
          console.log("ID bulunamadı.");
        } else {
          hedef.analizEt();
          console.log("Yeni durum: " + hedef.durumBilgisi());
        }
      } else if (secim === "4") {
        const sogutId = (await soruSor(rl, "Soğutulacak ID: ")).trim();
        const sogutulacak = nesneBul(envanter, sogutId);
        if (!sogutulacak) {
          console.log("ID bulunamadı.");
        } else if (sogutulacak instanceof KritikNesne) {
          sogutulacak.acilDurumSogutmasi();
          console.log("Yeni durum: " + sogutulacak.durumBilgisi());
        } else {
          console.log("Bu nesne soğutulamaz!");
        }
      } else if (secim === "5") {
        console.log("Vardiya tamamlandı, çıkılıyor...");
        break;
      } else {
        console.log("Geçersiz seçim.");
      }
    }
  } catch (err) {
    if (err instanceof KuantumCokusuException) {
      console.log("SİSTEM ÇÖKTÜ! TAHLİYE BAŞLATILIYOR...");
      console.log(err.message);
    } else {
      throw err;
    }
  } finally {
    rl.close();
  }
}

main().catch((err) => {
  console.error("Beklenmeyen hata:", err);
});

