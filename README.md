## Get_Gleisplaene_from_RIS-Stations

Die Anwendung dient dazu Gleispläne von Bahnhöfen der DB Infrago herunterzuladen. 
Dabei werden aus einem json-Export von [RIS::Stations](https://developers.deutschebahn.com/db-api-marketplace/apis/product/ris-stations/api/ris-stations#/RISStations_12911/overview) Stationen welche über einen RIL-Code verfügen, herausgefiltert und die zugehörigen Gleispläne von [Trassenfinder](https://trassenfinder.de/) heruntergeladen. 
Das Projekt liefert die oben erwähnte json nicht mit, diese muss vom User selbst bereitgestellt werden.

This project is not affiliated with Deutsche Bahn or any of its subsidiaries.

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
