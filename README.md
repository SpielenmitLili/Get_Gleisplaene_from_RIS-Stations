## Get_Gleisplaene_from_RIS-Stations

Die Anwendung dient dazu Gleispläne von Bahnhöfen der DB Infrago herunterzuladen. 
Voraussetzung ist, dass dem User eine JSON aus [RIS::Stations](https://developers.deutschebahn.com/db-api-marketplace/apis/product/ris-stations/api/ris-stations#/RISStations_12911/overview) vorliegt, sodass eine Liste der aktuellen RIL100 Abkürzungen daraus generiert werden kann. 

## Nutzung
1. Projekt herunterladen. 
2. Ins Verzeichnis "Gleisplaene_from_RIS-Stations" wechseln.
3. `dotnet build` ausführen
4. Die erstellte ausführbare Datei mit Pfad zur oben genannten JSON-Datei als Argument starten.

Anschließend sind die heruntergeladenen Kursbücher im Unterordner `downloaded` innerhalb des Ordners mit der ausführbaren Datei zu finden. 

Der Download kann im Anschluss einige Zeit dauern. 

## Systemvoraussetzungen

Diese Anwendung wurde unter Windows geschrieben und getestet. Unterstützung von anderen Betriebssystemen wie Linux oder MacOS kann gegeben sein, muss aber nicht zwingend funktionieren. 

## Verwendete Ressourcen
### Hardware
- Arbeitsplatz mit Notebook
### Software
- Windows 11 Pro 24H2 - Betriebssystem
- Visual Studio Community 2026 - Entwicklungsumgebung (IDE)
- Dotnet 10.0.302
- Google Chrome - Browser
