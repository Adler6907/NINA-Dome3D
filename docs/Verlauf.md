# Dome3D

## 1.2.0.2

- Eigenständige Auflösung der HelixToolkit-Bibliothek ohne Point3D; Kompass-Dateisperren bleiben behoben.

**Einmaliger Hinweis für 1.2.0.0:** Das direkte Update auf 1.2.0.2 über den Pluginmanager scheitert im Praxistest an der bekannten Sperre der Kompass-PNGs durch die noch laufende Altversion. 1.2.0.0 deinstallieren, N.I.N.A. neu starten, 1.2.0.2 installieren und erneut neu starten. Falls bereits die Deinstallation scheitert, N.I.N.A. vollständig beenden und nur den alten Dome3D-Pluginordner außerhalb des Pluginverzeichnisses sichern. Profile nicht löschen. Die Neuinstallation funktioniert. Details: [Installationsanleitung](../INSTALLATION.txt).

## 1.2.0.1

- Fehler #6: Kompassgrafiken der Nord- und Südhalbkugel werden in Vorschau und Aufnahmepanel vollständig in den Speicher geladen. Der Dateistream wird unmittelbar geschlossen, damit die PNG-Dateien beim Plugin-Update ersetzt werden können.
- Keine Änderungen an Profilen oder 3D-Geometrien.

## 1.2.0.0

Alle Änderungen seit 1.1.0.0 einschließlich der beiden lokalen Zwischenstände 1.1.0.1 und 1.1.0.2.

### Montagewinkel für Guidingteleskop und Newton-Kamerastrang

- Das Huckepack-Teleskop lässt sich mit Halterung und Sattel rund um den Haupttubus oder den zweiten Tubus verschieben. Seine optische Achse bleibt parallel. Der Teleskopblick und die Schätzung des Abstands zum Nachbartubus berücksichtigen die neue Position.
- Bei jedem Newton lassen sich Okularauszug und Kamera unabhängig vom Guidingteleskop um den Tubus drehen. Die Grundplatte des Auszugs und der Fangspiegel drehen sich mit. Tubus und Sattel bleiben an ihrem Platz. Die Einstellung erscheint beim Haupt-, Zweit- und Huckepack-Teleskop jeweils nur für den Optiktyp Newton.
- Beide Winkel sind per Regler und Zahlenfeld von 0 bis 360° einstellbar. Von hinten zur Öffnung gesehen, mit dem jeweiligen Sattel unten, liegt 0° oben, 90° rechts, 180° unten und 270° links. Alle Winkel werden im aktiven Profil gespeichert. Bestehende Profile starten mit der bisherigen Position bei 0°.
- Beschriftungen, Maushinweise und die Beschreibung der neuen Funktion im Plugin liegen in allen 36 Sprachvarianten vor. Das Newton-Modell behält seine 21.004 Dreiecke.

### Präsentation in N.I.N.A.

- Das erste Bild zeigt die Plugin-Einstellungen mit Vorschau und Teleskopblick. Das zweite Bild zeigt vier Ansichten des Aufnahmepanels mit Rolldach und Kuppel.

### Einstellungen und Bedienung

- Beim Wechsel vom Aufnahmepanel zurück zu den Plugin-Einstellungen bleiben alle acht Rubriken genau so auf- oder zugeklappt wie zuvor. Auch der Zustand mit vollständig geschlossenen Rubriken bleibt erhalten. Die Überschriften erklären per Maushinweis, wie lange die Auswahl erhalten bleibt.
- Der vertikale und horizontale Bildlauf wird nach dem Aufbau der Rubriken wiederhergestellt. Bei geänderter Fenstergröße begrenzt Dome3D die Position auf den verfügbaren Bereich. Jedes geladene Profil hat einen eigenen Zustand für die laufende N.I.N.A.-Sitzung.
- Maushinweise erklären Einstellungen, Messpunkte, Einheiten, Wertebereiche, Vorzeichen und Automatikwerte. Sie stehen direkt an Beschriftungen, Reglern, Eingabefeldern, Schaltern, Auswahllisten, Farbfeldern und den Bedienelementen der Vorschau zur Verfügung. Auch deaktivierte Bedienelemente und der Farbwähler mit HSV, RGB und HEX haben Hilfetexte.
- Texte und Maushinweise folgen den 36 unterstützten Sprachvarianten von N.I.N.A. Lange Hinweise werden umgebrochen. Arabisch und Hebräisch verwenden die Schreibrichtung von rechts nach links. Auch „Offline“ ist übersetzt.

### Vorschau und Aufnahmepanel

- Der Regler „Vorderseite transparenter“ befindet sich unter der Einstellungsvorschau. Der bisherige Profilwert bleibt erhalten und gilt in beiden 3D-Ansichten. Im Aufnahmepanel entfällt der Platzbedarf des Reglers.
- Ein Doppelklick mit der linken Maustaste wechselt zum Teleskopblick. Der nächste führt zur vorherigen 3D-Perspektive zurück. Beide Fenster lassen sich unabhängig voneinander umschalten.
- Unter „Anzeige und Beschriftung“ lässt sich der Schalter „Teleskopblick“ in beiden Fenstern ausblenden. Der Doppelklick bleibt aktiv. Bei ausgeblendetem Schalter verschwindet die gesamte untere Bedienzeile im Aufnahmepanel. Die Statuszeile ist separat schaltbar.
- Der Teleskopblick nutzt den verfügbaren Platz. Mehrere Teleskope stehen je nach Fensterform neben- oder untereinander. Vorschau und Aufnahmepanel verwenden dieselbe Berechnung für Abschattung, Bildmitte und Bildfeldrand.
- Die Vorschau arbeitet mit einer simulierten Position, dem eingestellten Verschluss und den Optikdaten des Profils. Sie sendet keine Gerätebefehle. Bei fehlenden gültigen Gerätedaten zeigt das Aufnahmepanel die 3D-Ansicht und blendet veraltete Abschattungswerte aus.

### Kuppel und RC-Gitterrohr

- Die „Spaltunterkante über Drehkranz“ lässt sich auf 0 bis 3000 mm einstellen. Der Regler hat 5-mm-Schritte, das Zahlenfeld erlaubt eine genaue Eingabe. Bei 0 mm beginnt der Spalt wie bisher am Drehkranz.
- Die waagerechte Unterkante gilt über die gesamte Spaltbreite. Kuppelschale, Verschluss, Vorschau und Teleskopblick berücksichtigen sie. Bei einer unmöglichen Kombination aus Radius, Spaltbreite und Endwinkel erscheint ein Hinweis. Das Rolldach bleibt unverändert.
- Beim RC-Gitterrohr wurde das Hauptspiegelgehäuse im 810-mm-Referenzmodell von 147 auf 294 mm verlängert. Außenmaße, 25.048 Dreiecke und 13 Materialgruppen bleiben gleich. Die Proportionen sind an Alluna angelehnt und keine Herstellerzeichnung.

### Logo in der Pluginverwaltung

- Die Pluginliste und der Kopfbereich laden das Farblogo über den Hauptzweig `main`. Dadurch steht es schon für lokal installierte Versionen vor der Veröffentlichung zur Verfügung. Die Einstellungsvorschau verwendet weiterhin die eingebettete Grafik.
- Der Versionswechsel lässt die Logo-Adresse unverändert. Die Paketprüfung kontrolliert die Adresse in den Metadaten und im Manifest.

### Hinweise von Stefan

- In `Dome3D/Options.xaml.cs` ist der ungenutzte Handler `Hyperlink_RequestNavigate` samt `Process.Start` entfernt. Der nicht eingebundene Aufruf kann damit unter .NET 8 keinen Fehler mehr auslösen.
- In `Dome3D/TelescopeModel/DomeModelVM.cs` übergibt die Teleskopabfrage die Hemisphäre an `LoadModel`. Der WPF-Dispatcher erstellt das Kompassmaterial mit `MaterialHelper.CreateImageMaterial`, aktualisiert die gespeicherte Hemisphäre und benachrichtigt die Anzeige. Eine neue Grafik wird nur beim ersten Aufruf und beim Halbkugelwechsel benötigt.

### Lokale Installation und Tests

- `Test-Dome3D.cmd` prüft das Projekt ohne Installation. `Install-Dome3D.cmd` führt den Build und die Windows-Prüfungen vor dem Schließen von N.I.N.A. aus.
- Eine einzelne laufende Instanz wird regulär zum Beenden aufgefordert. Bei mehreren Instanzen oder ausbleibendem Schließen bricht der Installer ab. Er beendet keinen Prozess zwangsweise.
- Sicherung außerhalb des Pluginverzeichnisses, Prüfung beider DLLs, aller zehn Modelle und beider Kompassgrafiken. Bei einem Fehler während des Austauschs versucht der Installer, die bisherige Version wiederherzustellen.
- Nach erfolgreicher Installation startet die zuvor verwendete Programmdatei erneut. Bei zuvor geschlossenem N.I.N.A. wird ein eindeutiger Standardpfad verwendet. Die Parameter `-NinaPath` und `-NoRestart` erlauben eine eigene Vorgabe.
- Neue Prüfungen für Spaltgeometrie, Teleskopblick, Vergrößerung und Verkleinerung der Vorschau, Profilwechsel, Rubriken, Bildlauf und Sprachabdeckung. `BuildRelease.cmd` erstellt das Versionspaket mit Prüfsumme, Manifest und Versionshistorien lokal.

## 1.1.0.0

- Neue Option Rolldach statt Kuppel. Gebäudelänge, Gebäudebreite, Wandhöhe, Rollrichtung und maximale Öffnung sind einstellbar. Als Dachform stehen Satteldach mit Giebel, Pultdach und Flachdach zur Wahl, dazu Neigung, Seitenhöhe, Überstand, Dicke und Dachfarbe. Die Schienen laufen auf Auslegern mit Stützen weiter. Länge, Stützenzahl und Balkenbreite sind einstellbar.
- Das Rolldach folgt dem gemeldeten Verschlusszustand. Azimut und Kuppelradius werden dafür nicht benötigt. Statuszeile und Vorschau zeigen die freie Öffnung.
- Schieberegler im Aufnahmepanel, der Kuppel oder Dach wie in einer Schnittzeichnung von vorn nach hinten ausblendet. Der Schnitt folgt dem Blickwinkel.
- Die Öffnung hinter dem Zenit nimmt auch negative Werte an (−85 bis 85°), wenn der Verschluss nicht bis zum Zenit öffnet.
- Neuer Teleskopblick im Aufnahmepanel, zunächst ausgeschaltet. Ein Kreis je Teleskop zeigt, welchen Teil von Spiegel oder Linse Kuppel, Dach, Verschluss oder Wand verdecken, für Bildmitte und Bildecken. Das Hauptteleskop nutzt Brennweite, Öffnungsverhältnis und Kamera aus N.I.N.A. Öffnung und Bildfeld sind je Teleskop einstellbar.
- Auf der Südhalbkugel war das Teleskop gegenüber Kuppel und Kompass in Ost-West-Richtung gespiegelt. Richtung und Säulenseite stimmen jetzt. Wer das mit Ausrichtungskorrekturen ausgeglichen hat, sollte sie auf 0 setzen und prüfen.
- Beim Rolldach lässt sich die Säule gegenüber der Gebäudemitte verschieben, in Rollrichtung und quer dazu (±10000 mm). Die Vorschau meldet eine Säule außerhalb der Wände.
- 53 Regler und acht Einstellungsbereiche. Alle neuen Texte liegen in den 36 Sprachvarianten vor.

## 1.0.1.0

- Neue Option Huckepack-Teleskop auf dem Haupt- oder dem zweiten Teleskop, mit eigenem Optiktyp, Farbe, Tubusmaßen, Kameradurchmesser, Verschiebung und Kamerastrang.
- Jedes Teleskop lässt sich auf dem Sattel nach vorn und hinten verschieben (±1000 mm).
- Länge des Kamerastrangs je Teleskop einstellbar, vom Tubusende bis zur Kamerarückseite (100–2000 mm, Standard 245 mm).
- Neue Option Zwei Teleskope nebeneinander, zum Beispiel RC und APO auf gemeinsamer Platte. Das zweite Teleskop hat eigenen Optiktyp, Farbe, Tubusmaße und Kameradurchmesser. Die Abstände beider Tubusmitten ab DEC-Achse sind einstellbar, die Seiten lassen sich tauschen. Die Vorschau zeigt den Abstand zwischen den Tuben und meldet Überschneidungen. Standard bleibt ein Teleskop.
- Neue Option Runde Säule mit kreisförmigem statt achteckigem Querschnitt, für gerade Säule und Knicksäule.
- Neue Option Knicksäule. Der Knick hat immer 90°. Der obere Arm liegt in der Polachse, die untere Säule ist um die Polhöhe (Standortbreitengrad oder manueller Wert) aus der Senkrechten geneigt. Armlänge und Armbreite sind einstellbar. Die gerade Säule bleibt Standard.
- Die Unterkante kurzer und breiter Knicksäulen bleibt auf der Bodenebene. Die Berechnung gilt für runde und achteckige Säulen.
- 33 Regler, sieben Einstellungsbereiche und aktualisierte Hilfe in allen 36 Sprachvarianten.
- Vielen Dank an `@adler` und `@photon` für die Erweiterungen an Teleskopen und Säulen.

## 1.0.0.0

Erste öffentliche Version mit Offline-Vorschau, Liveansicht, optionaler Kuppel und den Korrekturen zur Säulenhöhe aus 0.0.6.4.

## 0.0.6.0

- Eigene 3D-Vorschau in den Plugineinstellungen. Teleskop, Montierung, Säule und Kuppel erscheinen auch offline. Die Vorschau reagiert auf die Regler, gültige Eingaben und Änderungen des aktiven Profils.
- Fünf unabhängig aufklappbare Bereiche. Die linke Liste scrollt separat. In schmalen Fenstern steht die Vorschau oben.
- Eigene Vorschaukamera mit automatischer Einpassung. Die Kuppel lässt sich in der Vorschau ausblenden oder über Azimut und Verschluss simulieren.
- Gemeinsame Geometrieberechnung für Aufnahmepanel und Vorschau. Die OBJ-Modelle, Kompassgrafiken und bisherigen Profilschlüssel bleiben erhalten.

## 0.0.5.2

- Die Säulenfarbe wird getrennt von Tubus und Sternwarte im aktiven Profil gespeichert. Zur Auswahl stehen Farbliste, HEX-Eingabe und Farbwähler. Ohne gespeicherten Wert bleibt die Farbe #E8EBEE.
- Alle 17 Zahlenfelder in den Plugineinstellungen haben nun auch einen Schieberegler. Die Felder übernehmen weiterhin genaue Werte. Die Automatik für Säule und Fuß bleibt über 0 erreichbar.
- Eine runde Fläche ersetzt das Quadrat unter der Himmelsrose. Die Grafiken für beide Halbkugeln und das Bodengitter bleiben erhalten. Bei kleinen Kuppeln passt sich der Radius an die Innenwand an.
- Die zehn OBJ-Modelle sind gegenüber 0.0.5.1 unverändert.

## 0.0.5.1

- Die P300 hat unten eine runde Öffnung wie auf dem Foto und auf der gegenüberliegenden Seite oben eine Öffnung mit abgerundeten Ecken wie in der Zeichnung. Lage und Größe sind angenähert.
- In der HTML-Vorschau verjüngt sich die Säule zum Kopf hin. Bei Standardmaßen misst der Körper unten 500 mm und oben 300 mm. Die Geometrieberechnung im Plugin verwendete bereits diese Reihenfolge.
- Die übrigen neun OBJ-Dateien und die Profileinstellungen sind unverändert.

## 0.0.5.0

- Alle sechs Optiktypen neu aufgebaut. Gemeinsame, eigenständig modellierte Säule, Montierungsbasis, Polgehäuse und Antrieb. Die bisherigen OBJ-Dateien sind vollständig ersetzt.
- Das Kameragehäuse hat standardmäßig 110 mm Durchmesser. Die Länge von 245 mm wird unabhängig von den Tubusmaßen beibehalten. Beim Newton sitzt der Auszug seitlich.
- Die Säule hat eine einstellbare Höhe und zwei einstellbare Breiten. Die vier Justierpunkte und die Platte folgen der Oberkante.
- Die Achsen treffen sich jetzt exakt in einem gemeinsamen lokalen Ursprung. Die vorherigen kleinen Hilfsversätze der Drehachsen entfallen. Gegenwichte reagieren nur auf RA. Die optische Achse folgt der GEM-Achsenlänge aus der Kuppelkalibrierung.
- Die Tubuslänge bezeichnet jetzt das Gehäuse ohne Kamera. Ein alter Korrekturwert für die Gesamtlänge muss ggf. angepasst werden. Ohne Kuppel gelten die Modellmaße und die Einstellungen für die Ausrüstung ebenfalls.
- Beim Installieren werden zehn OBJ-Dateien und zwei Kompassgrafiken geprüft. Der Installer mit Vollbuild und Sicherung bleibt erhalten.
- Bestehende Profilkennungen bleiben unverändert. Autor im Manifest ist adler_69.

Frühere Entwicklungsstände sind hier in aufsteigender Reihenfolge dokumentiert.

## 0.0.1.1
Eigener OBJ-Import für die sechs vorhandenen Modelle. HelixToolkit-Viewport bleibt erhalten.

## 0.0.2.0
Erste Kuppelvorschau, Live-Azimut und Shutterstatus über NINA. Radius aus dem Profil. Weitere Maße und Koordinaten vorläufig. Keine Gerätesteuerung oder Kollisionsüberwachung.

## 0.0.3.0
Profilbasierte Wandhöhe, Shutterbreite und -ende, Deckkraft und optionale Tubusmaße. Montierungsversatz und GEM-Achsenlänge aus NINA. Modellgeometrie bleibt eine Vorschau; keine Gerätesteuerung oder Kollisionsüberwachung.

## 0.0.3.1
Automatischer NINA-Sprachwechsel, korrigierte Tubus-/Schellenskalierung, symbolischer halb geöffneter Warn-Shutter (rot, 1 Hz), keine Gerätesteuerung.

## 0.0.3.2
Statuszeile separat abschaltbar, normaler Status ohne Vorschau-Zusatz. Himmelsrichtungen und 15-Grad-Azimutskala als feste gekruemmte Wandgeometrie, beide separat abschaltbar. Korrektur der Zubehoergeometrie (Reflector und RC), Sprachumschaltung weiterhin aktiv. Keine Geraetesteuerung.

## 0.0.3.3
Separate lokalisierte Beschriftungen fuer die drei Schalter; zusammenhaengendes Kuppelnetz mit exaktem Spalt und rueckseitigem Abschluss sowie getrennten Innen-/Aussenflaechen in transparenter Renderreihenfolge. Alle Profileinstellungen und sonstige Funktionen bleiben erhalten.

## 0.0.3.4
Unabhängig schaltbare Himmelsrose; profilbezogene RGB-Farben mit Auswahlliste und HEX-Feld für Tubus und Sternwarte. Gemeinsame Grundfarbe für Außenwand und Kuppel, getrennte Opazitäten. Shutter-Warnfarben bleiben erhalten.

## 0.0.3.5
Anklickbare Farbmuster mit eigenem HSV/RGB/HEX-Dialog für beide Farben. Nur OK speichert die Farbe. Lokalisierte Bedienungsanleitung in der Plugin-Beschreibung (36 Sprachvarianten). Keine neuen Pakete oder Änderungen an der 3D-Szene.

## 0.0.3.6
Eigenes Dome3D-Symbol in der Aufnahmen-Werkzeugleiste; eingebettetes Farblogo in den Plugin-Einstellungen. Vorder- und rückseitige Wandmarkierungen in korrekter Renderreihenfolge, Helligkeit an Wandopazität gekoppelt; bei 0 Prozent Wandopazität unsichtbar. Bedienungsanleitung in allen Sprachvarianten ergänzt. Das Plugin-Manager-Logo benötigt weiterhin eine HTTP(S)-Bild-URL.

## 0.0.3.7
Installierte Windows-Schriften (mit N/E/S/W-Glyphen), sichtbare Buchstabenhöhe in mm (Standard 180), echte Schrifttexturen auf gekrümmter Wand und gleichmäßige Skalenstriche ohne überlappende Endkappen. Alle Optionen profilbezogen; Bedienungsanleitung in allen Sprachvarianten ergänzt.

## 0.0.3.8
NINA lädt Plugin-Listenlogos nur per HTTP(S). Das eingebettete PNG wird lokal ausschließlich auf 127.0.0.1 mit einem automatisch vergebenen TCP-Port bereitgestellt; keine Veröffentlichung oder externe Verbindung. Bei Fehler bleibt das Standard-Puzzlesymbol. Der Kurztext ist immer Englisch, die Bedienungsanleitung und Einstellungen bleiben übersetzt. Ein öffentliches FeaturedImageURL kann später beim Publizieren konfiguriert werden.

## 0.0.3.9
Eigenständig neu erstellte transparente Kompassgrafiken für Nord- und Südhalbkugel (1024 × 1024 Pixel), mit 5°-Teilung und Hauptmarkierungen alle 15°. Dateinamen, Orientierung, Profileinstellungen und Szeneneinbindung unverändert. Die sechs ursprünglichen OBJ-Modelle bleiben vorläufig erhalten.

## 0.0.4.0
Eigenständig prozedural erzeugtes RC-Modell mit geschlossenem Tubus, Gegengewichten und Achse. Nominale Geometrie angepasst; fünf andere Modelle unverändert. Vorschau, keine maßgetreue GSO-Replik.

## 0.0.4.1
RC rear imaging train extended to 245 mm in reference geometry; tube, mount and other models unchanged.


## 0.0.6.1
- Vorschau: alle fünf Shutter-Zustände; Öffnend gelb, Schließend grün, Fehler rot blinkend.
- Polhöhe automatisch aus dem aktiven NINA-Profil oder manuell 0–90 Grad; Z-Offset bleibt additiv.
- Autor: Andreas Schminder @adler_69.
- Neue UI-Texte Deutsch und Englisch (Fallback).

## 0.0.6.2
- Säulenmittelpunkt bei N/S und O/W = 0 exakt auf Kompassmitte; polhöhenabhängige lokale Verschiebung in beiden Ansichten kompensiert. Nur Visualisierung, keine Änderung der NINA-Geometrie.

## 0.0.6.3

- Fester Boden Z=0 für Kuppel, Kompass und Raster. Bei gültiger NINA-Geometrie wird die effektive Säulenhöhe aus der Achshöhe berechnet (300–5000 mm); manuelle Höhe bleibt ohne gültige Kalibrierung wirksam.

## 0.0.6.4

- Manuelle Säulenhöhe wieder wirksam in beiden Ansichten. Nur 0 aktiviert die automatische Höhe. Boden und horizontale Korrektur unverändert.
