class BasitDaireselKuyruk:
    def __init__(self):
        self.kutu = [None, None, None]  # 3 kişilik sabit koltuk (İndisler: 0, 1, 2)
        self.bas = 0                    # Kimin sırası? (İlk çıkacak olan)
        self.son = -1                   # En son kim oturdu?

    def ekle(self, sayi):
        # 1. 'son' okunu 1 ileri yürüt (3'e gelirse % 3 sayesinde 0'a döner!)
        self.son = (self.son + 1) % 3
        
        # 2. Sayıyı o koltuğa oturt
        self.kutu[self.son] = sayi

    def cikar(self):
        # 1. 'bas' okunun gösterdiği koltuğu boşalt (None yap)
        self.kutu[self.bas] = None
        
        # 2. 'bas' okunu bir yan koltuğa yürüt (3'e gelirse 0'a döner!)
        self.bas = (self.bas + 1) % 3
k = BasitDaireselKuyruk()

k.ekle(10)
print(f"10 eklendi -> Dizi: {k.kutu} | bas: {k.bas} | son: {k.son}")

k.ekle(20)
print(f"20 eklendi -> Dizi: {k.kutu} | bas: {k.bas} | son: {k.son}")

k.ekle(30)
print(f"30 eklendi -> Dizi: {k.kutu} | bas: {k.bas} | son: {k.son}")

k.cikar()
print(f"Eleman çıktı -> Dizi: {k.kutu} | bas: {k.bas} | son: {k.son}")

k.ekle(40)
print(f"40 eklendi (başa sardı) -> Dizi: {k.kutu} | bas: {k.bas} | son: {k.son}")