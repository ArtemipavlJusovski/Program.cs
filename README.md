# Harjutus 1 – Tallinna ilmaennustus (Yr.no API)
Artemi Pavljukovski, K-TA-23B.

[Ülesande tingimused](https://github.com/timotr/harjutused/blob/main/hajusrakendused/weather.md)

## Käivitamine (.NET 8)
```bash
dotnet build
dotnet run --no-build
```
Rakendus teeb ühe HTTP GET päringu MET Norway /compact lõpp-punktile Tallinna koordinaatidega, loeb JSON-ist properties.timeseries ning kuvab tsükliga kuni kümne prognoosikirje aja ja õhutemperatuuri Celsiuse kraadides. Vähemate kirjete korral kuvab olemasolevad read. Päring sisaldab identifitseerivat User-Agent päist. Viga tagastab mitte-null väljumiskoodi.

## Kontrollimine
```bash
python3 tests/check.py
```
Test kasutab sünteetilist JSON-faili, sh nelja kirjet, negatiivset ja nulltemperatuuri. CI teeb eraldi ka päris MET API päringu. Failitesti prognoos ei ole reaalajas ilm.

## Hindamise tingimused
- Hetketemperatuuri lähim prognoosikirje ja järgmised tunnid.
- Vähemalt kolm tundi, kui API andmed seda võimaldavad.
- Prognoosikannete läbimine for-tsükliga.

Kood on varasema esitatud lahenduse täiendatud versioon (projekti seadistus, lühema vastuse ja vea käsitlus, automaattestid).
