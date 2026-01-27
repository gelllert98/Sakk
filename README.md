# ♟️ Sakkjáték – C# / Windows / Visual Studio

Egy egyszerűen futtatható, oktatási célú sakkjáték C# nyelven, külön logikai és grafikus réteggel.
A projekt célja a sakk szabályainak megvalósítása és egy letisztult Windows-os felület biztosítása.

---

## 🚀 Funkciók

- Grafikus felület (Windows Forms)
- Teljes sakklogika:
  - szabályos lépések
  - sakk / sakkmatt felismerés
  - gyalog átváltoztatás
  - ütés, lépésjelölés
- Játékos vs. játékos mód
- Külön UI és logikai réteg (ChessUI / ChessLogic)

---

## 🖼️ Képernyőképek

<img width="1676" height="868" alt="image" src="https://github.com/user-attachments/assets/8e4948f9-a7a1-4d8e-98ad-b04100d07ff2" /> 
<img width="1342" height="976" alt="image" src="https://github.com/user-attachments/assets/c4c1d9f0-a84a-490f-a219-edc195e31638" />



---

## 🛠️ Szükséges eszközök

- Windows operációs rendszer
- Internetkapcsolat
- Visual Studio 2022 (Community – ingyenes)
- Git (a projekt letöltéséhez)

---

## 📥 Telepítés és futtatás

### 1️⃣ Visual Studio telepítése

1. Nyisd meg: https://visualstudio.microsoft.com/
2. Töltsd le a Visual Studio 2022 Community verziót.
3. A telepítőben jelöld be:
   - .NET desktop development
4. Futtasd a telepítést.

---

### 2️⃣ Git telepítése

1. Nyisd meg: https://git-scm.com/
2. Kattints a Download gombra.
3. Telepítsd alapértelmezett beállításokkal.

---

### 3️⃣ A projekt letöltése

git clone https://github.com/gelllert98/Sakk.git
cd Sakk

---

### 4️⃣ A projekt megnyitása

1. Nyisd meg a letöltött mappát.
2. Keresd meg a Chess.sln fájlt.
3. Kattints rá duplán – megnyílik Visual Studio-ban.

---

### 5️⃣ A játék indítása

1. A Solution Explorerben keresd a ChessUI projektet.
2. Ha nem félkövér, állítsd be indítási projektnek:
   - jobb klikk → Set as Startup Project
3. Futtatás:
   - F5 vagy a zöld Start gomb

---

## 📂 Projekt felépítése

ChessUI     – Grafikus felület (Windows Forms)
ChessLogic  – A sakk szabályait megvalósító háttérlogika
Chess.sln   – Visual Studio megoldásfájl

---

## ❗ Hibakeresés

Ha a program nem indul:

- Ellenőrizd, hogy Visual Studio 2022 van telepítve.
- A .NET desktop development csomag be lett jelölve.
- Indítsd újra a Visual Studio-t.
- Első indításkor várj pár percet, amíg a szükséges csomagok letöltődnek.

---

## 📘 Megjegyzés

Ez a projekt tanulási és oktatási célból készült, a C# nyelv és a rétegezett alkalmazásfelépítés bemutatására.

---

## 📄 Licenc

MIT License
Szabadon felhasználható.
