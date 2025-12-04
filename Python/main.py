from __future__ import annotations

import random
import secrets
from abc import ABC, abstractmethod
from typing import List, Optional


class KuantumCokusuException(Exception):
    pass


class KuantumNesnesi(ABC):
    def __init__(self, nesne_id: str, stabilite: float, tehlike_seviyesi: int):
        self._id = nesne_id
        self._tehlike = tehlike_seviyesi
        self._stabilite = 0.0
        self.stabilite = stabilite

    @property
    def id(self) -> str:
        return self._id

    @property
    def stabilite(self) -> float:
        return self._stabilite

    @stabilite.setter
    def stabilite(self, deger: float) -> None:
        if deger < 0:
            self._stabilite = 0
        elif deger > 100:
            self._stabilite = 100
        else:
            self._stabilite = deger

    def durum_bilgisi(self) -> str:
        return f"{self.__class__.__name__} - {self.id} | Stabilite: {self.stabilite:.1f}"

    def _azalt_stabilite(self, miktar: float) -> None:
        self.stabilite -= miktar
        if self.stabilite <= 0:
            raise KuantumCokusuException(f"Patlayan nesne: {self.id}")

    def _arttir_stabilite(self, miktar: float) -> None:
        self.stabilite += miktar

    @abstractmethod
    def analiz_et(self) -> None:
        ...


class IKritik(ABC):
    @abstractmethod
    def acil_durum_sogutmasi(self) -> None:
        ...


class VeriPaketi(KuantumNesnesi):
    def __init__(self, nesne_id: str, stabilite: float):
        super().__init__(nesne_id, stabilite, 2)

    def analiz_et(self) -> None:
        print("Veri içeriği okundu.")
        self._azalt_stabilite(5)


class KaranlikMadde(KuantumNesnesi, IKritik):
    def __init__(self, nesne_id: str, stabilite: float):
        super().__init__(nesne_id, stabilite, 7)

    def analiz_et(self) -> None:
        print("Karanlık madde dalgalanıyor...")
        self._azalt_stabilite(15)

    def acil_durum_sogutmasi(self) -> None:
        self._arttir_stabilite(50)
        print("Karanlık madde soğutuldu.")


class AntiMadde(KuantumNesnesi, IKritik):
    def __init__(self, nesne_id: str, stabilite: float):
        super().__init__(nesne_id, stabilite, 10)

    def analiz_et(self) -> None:
        print("Evrenin dokusu titriyor...")
        self._azalt_stabilite(25)

    def acil_durum_sogutmasi(self) -> None:
        self._arttir_stabilite(50)
        print("Anti madde güçlükle soğutuldu.")


def menu_yaz() -> None:
    print("\nKUANTUM AMBARI KONTROL PANELİ")
    print("1. Yeni Nesne Ekle")
    print("2. Tüm Envanteri Listele")
    print("3. Nesneyi Analiz Et")
    print("4. Acil Durum Soğutması Yap")
    print("5. Çıkış")
    print("Seçiminiz: ", end="")


def nesne_bul(envanter: List[KuantumNesnesi], hedef_id: Optional[str]) -> Optional[KuantumNesnesi]:
    if not hedef_id:
        return None
    hedef_id = hedef_id.lower()
    for nesne in envanter:
        if nesne.id.lower() == hedef_id:
            return nesne
    return None


def rastgele_nesne() -> KuantumNesnesi:
    nesne_id = secrets.token_hex(3)
    baslangic = random.randint(60, 100)
    tur = random.randint(0, 2)
    if tur == 0:
        return VeriPaketi(nesne_id, baslangic)
    if tur == 1:
        return KaranlikMadde(nesne_id, baslangic)
    return AntiMadde(nesne_id, baslangic)


def main() -> None:
    envanter: List[KuantumNesnesi] = []
    try:
        while True:
            menu_yaz()
            secim = input().strip()
            if secim == "1":
                yeni = rastgele_nesne()
                envanter.append(yeni)
                print(f"{yeni.id} envantere eklendi.")
            elif secim == "2":
                if not envanter:
                    print("Depo bomboş.")
                else:
                    for nesne in envanter:
                        print(nesne.durum_bilgisi())
            elif secim == "3":
                hedef_id = input("Analiz edilecek ID: ").strip()
                hedef = nesne_bul(envanter, hedef_id)
                if hedef is None:
                    print("ID bulunamadı.")
                else:
                    hedef.analiz_et()
                    print("Yeni durum:", hedef.durum_bilgisi())
            elif secim == "4":
                sogut_id = input("Soğutulacak ID: ").strip()
                sogutulacak = nesne_bul(envanter, sogut_id)
                if sogutulacak is None:
                    print("ID bulunamadı.")
                elif isinstance(sogutulacak, IKritik):
                    sogutulacak.acil_durum_sogutmasi()  # type: ignore[attr-defined]
                    print("Yeni durum:", sogutulacak.durum_bilgisi())
                else:
                    print("Bu nesne soğutulamaz!")
            elif secim == "5":
                print("Vardiya tamamlandı, çıkılıyor...")
                break
            else:
                print("Geçersiz seçim.")
    except KuantumCokusuException as hata:
        print("SİSTEM ÇÖKTÜ! TAHLİYE BAŞLATILIYOR...")
        print(hata)


if __name__ == "__main__":
    main()

