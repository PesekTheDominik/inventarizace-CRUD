🖥️ Zadání úlohy: Inventarizace majetku (C# konzolová aplikace)
🎯 Cíl
Vytvořte konzolovou aplikaci v jazyce C#, která umožní provádět základní CRUD operace (Create, Read, Update, Delete) nad evidencí majetku. Data budou perzistentně ukládána do souboru ve formátu CSV.

📦 Popis systému
Aplikace bude spravovat seznam položek majetku, kde každá položka bude mít následující vlastnosti:

ID	Jedinečný identifikátor položky
Název	Název majetku (např. notebook)
Kategorie	Typ majetku (např. IT, nábytek)
Umístění	Místnost nebo lokalita
Datum pořízení	Datum ve formátu YYYY-MM-DD
Cena	Pořizovací cena v Kč
🛠️ Funkcionalita
Aplikace musí umožňovat:

Zobrazení všech položek

Načtení dat ze souboru CSV a výpis do konzole.

Přidání nové položky

Zadání údajů uživatelem a uložení do CSV souboru.

Smazání položky

Odstranění položky podle ID.

📁 Formát CSV souboru
Soubor majetek.csv bude mít následující strukturu:


ID,Název,Kategorie,Umístění,DatumPořízení,Cena 
1,Notebook HP,IT,Kancelář 101,2022-03-15,18500 
2,Židle, Nábytek,Kancelář 102,2021-11-10,1200
📚 Doporučení
Použijte objektově orientovaný přístup (např. třída Majetek).

Pro práci se soubory využijte System.IO.