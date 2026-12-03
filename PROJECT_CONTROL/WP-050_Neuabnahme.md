# WP-050 · Redaktionelle Neuabnahme

Ausgangspunkt ist der mit GitHub abgeglichene Main-Commit `4ff6625cdcfbf2a8b1e2b15da35559dd85282d5a`. Gegenstand ist die installierbare deutsche Android-Fassung mit der Spielszene MobilePreview. Die folgenden Einzelprotokolle ordnen den Wortlaut, soweit vorhanden seine Vorfassung und beide Lesungen einander zu.

| Spielbereich | Erfasster Umfang | Einzelprotokoll |
| --- | --- | --- |
| Kampagne | Alle 240 Aufträge mit Titel, Störungsmeldung und Ergebnis, einschließlich Wiederholung und Saisonende | [240 zusammenhängende Lesungen](../Content/Reviews/WP-050/Kampagne.jsonl) |
| Kataloge | 541 ursprüngliche und 575 abschließende Leseeinheiten. Ein Brief umfasst Absender, Betreff, zusammenhängenden Text und Nachsatz. Eine Leseeinheit kann mehrere Zustände oder Felder umfassen. | [Kataloglesungen](../Content/Reviews/WP-050/Katalog.jsonl) |
| Zusammengesetzte Anzeigen | 69 ursprüngliche und 97 abschließende Spielsituationen, von der Begrüßung bis zum geteilten Fahrtnachweis | [Anzeigen im Zusammenhang](../Content/Reviews/WP-050/Anzeigen.jsonl) |

## Wer welchen Text gesehen hat

Die Erstleser erhielten ausschließlich nummerierte Spielerfassungen mit sichtbarer Situation. Sie paraphrasierten jeden Kampagnentitel, jede Meldung und jeden Abschluss sowie jede Einheit der übrigen Spieltexte. Die Autoren erhielten anschließend die Befunde. Eine getrennte Redaktion prüfte ihre Vorschläge. Weitere Leser in frischen Kontexten erhielten ausschließlich redigierte Fassungen. Die Nachlesungen dokumentieren auch Einwände gegen die neuen Texte. Der Schlussabgleich verglich jede freigegebene Fassung mit ihrem letzten Lesepaket. Alle Leser waren KI-Subagenten. Eine Erhebung mit menschlichen Spielern fand in diesem Auftrag nicht statt.

## Redaktionelle Entscheidungen

96 Titel, 154 Meldungen und 229 Ergebniszeilen unterscheiden sich vom Ausgangsstand. Behauptungen über die tatsächliche Wagenzahl wurden entweder entfernt oder als klar erkennbare Auskunft vor der Fahrt formuliert. Eine bereits verpasste Abfahrt bleibt verpasst. Repariert der Spieler seine Strecke, darf der Abschluss genau diesen Erfolg feststellen. Ist ein Aufzug weiter defekt, kann er das auch nach der ersten erfolgreichen Zugfahrt noch sein. Bei knappen Anzeigen hat die Handlungsinformation Vorrang.

Neben der Kampagne wurden 40 Briefe, fünf Tutorialstufen, 29 Angebote mit Gerds Kommentaren, Dienstgrade, Jubiläen, Lade- und Fahrtdurchsagen, Bahnsteigschilder, Störungsanzeigen, Menü- und Fehlertexte sowie die Bedienhinweise für Bildschirmleser gelesen. Die Quellen und Anzeigewege sind in der [Quellenübersicht](../Content/Reviews/WP-050/Quellen.md) aufgeführt. Die [Zuordnung der überdeckten Felder](../Content/Reviews/WP-050/Anzeigepfade.tsv) erklärt, welcher Wortlaut den Spieler tatsächlich erreicht.

## Anzeigelogik

- Bewertete Fahrt, gewertete Revision, freie Runde und ungewertete Übung haben passende Ergebnis- und Nachweisvarianten. Eine langsamere Wiederholung darf den bisherigen Rekord behalten, während ihr Beleg das aktuelle Ergebnis nennt. Eine Übung weist keine erfundene Wertung aus.
- Der Auftrag bleibt an seinem Namen erkennbar, von der Auswahl über das Rätsel bis zum geteilten Bild. Die Sterne auf dem Beleg und der Text im Stempel stammen aus derselben Fahrt. Die native Bildausgabe passt lange Zeilen an ihre verfügbare Breite an.
- Meldungen über andere Züge stehen bei der Abfahrtstafel. Tagesbonus, Ladebildschirm und Fahrt verwenden eigene Texte. Der Ergebnisbildschirm unterscheidet den Abschluss der Saison von der Pünktlichkeit einer einzelnen Fahrt.
- Die Kartenaktionen benennen Bau, Wiederaufnahme, Übungsfahrt und Revision. Werkzeughinweise unterscheiden das Setzen vom Entfernen eines identischen Inhalts. Ein Hinweis, den der Spieler selbst ins Feld übertragen muss, sagt das ausdrücklich.

Eine zusätzliche technische Gegenprüfung fand zwei Abweichungen zwischen Aktion und Anzeige. Bei einer unterbrochenen Übungsfahrt oder Revision konnte der Knopf einen Neustart ankündigen, obwohl Gleise und Uhr erhalten blieben. Fünf einzeln nachgelesene Start- und Fortsetzungsfälle stehen als U077 bis U081 im Anzeigenprotokoll. Beim letzten Gleisstück konnte die Anzeige den bereits erhöhten GP-Kontostand als Startsaldo übernehmen. Der Startsaldo wird jetzt nur aktualisiert, solange der Spieler den Bauplan noch verändern kann.

Die Sichtprüfung im Handyformat führte zu weiteren Korrekturen. Postfachübersicht und geöffnete Briefe haben getrennte Ansichten und passende Rückwege. In der Tageslage erscheint die zweite Abfrage nur bei verfügbarem Video. Vor einem zu teuren Kauf steht der fehlende Betrag am Gegenstand. Die Betriebsrevision erläutert ihre Wertung, ihre gewählte rote Karte zeigt helle Schrift. Im Menü der Dauerbaustelle bleiben die darunterliegenden Bahnsteigknöpfe verborgen. Die Fälle U082 bis U097 zeigen den Wortlaut im Zusammenhang.

## Welche Textquellen außerhalb der Spielhandlung liegen

Die 240 internen Einstiegsableitungen der Rätselerstellung werden nicht als Spielhilfe geladen. Entwicklungs- und Kalibrierungsszenen besitzen eigene Einstiegspunkte. Die ausgelieferte Spielszene bindet den internen Bedienplatz für Versuchsleitung nicht ein. Der in der Entwicklungsversion sichtbare Bauzeitexport und die im UI-Lesepaket benannten Fehlerfälle wurden berücksichtigt.

In der Offline-Lizenzanzeige wurden die 57 deutschen Kopf- und Zuordnungseinheiten gelesen. Jede der 56 eingebetteten fremden Lizenzfassungen stimmt byteweise mit ihrem bisherigen Quellbereich überein. 410 Bereichszuordnungen und Zuschreibungen sind erhalten. Die fremden Vertragstexte wurden weder sprachlich neu abgenommen noch juristisch beurteilt.

## Technische und praktische Prüfung

Lokale Prüfungen umfassten die 14 C#-Assemblies mit dem Compiler der installierten Unity-Version 6000.3.23f1, den gesonderten Android-Teilenpfad in C# und Java, die Textbibliotheksprüfung mit zwölf Fehlerproben, Satire-/Kosmetik-/Endlosdaten und die 13 Architekturprüfgruppen. Die Sperrdateien und Projektionen wurden aus den Quellen wiederhergestellt. Die gezielten PlayMode-Fälle prüfen die echte Ergebnisansicht einschließlich Revision von drei auf einen Stern, Übungsfahrt und Endloswertung.

Der lokale Unity-Editor erreichte seinen Lizenzdienst nicht. Die abschließende Abnahme lief mit Unity 6000.3.23f1 in CI. Der Spielstand `2257563c77dc99f52be6a8fe65ae1344f5c99a34` und der von GitHub gebaute PR-Mergestand `e9543462a71157934f61e486aa743074c91f1216` haben identische Dateibäume. Auf `main` kommen dazu ausschließlich die vier abschließenden Prüfdokumente.

| Prüfung | Ergebnis |
| --- | --- |
| Architektur und Datenbindungen | 13 Prüfgruppen bestanden. Der Projektor bestätigt 89 UI-Quellen und die Bindungen der 17 HumanPacks. [Architekturlauf](https://github.com/Al1l1l1l1l1/Stammstrecken-Puzzle/actions/runs/47008692646) |
| Unity | 1.738 von 1.738 EditMode-Fällen, 265 von 265 PlayMode-Fällen einschließlich 27 Smoke-Fällen und vier von vier zusätzlichen grafischen Durchläufen bestanden. [XML-Ergebnisse](https://github.com/Al1l1l1l1l1/Stammstrecken-Puzzle/actions/runs/47018374348/job/143953538533) |
| Ansicht in Unity | Drei voneinander getrennte Leser haben zusammen alle 18 neuen Hochformataufnahmen mit 1080 × 2400 Pixeln gesichtet. Darunter waren Postfach, Tageslage, Betriebshof, Stellwerk, Hinweis und Neustart, 4×4- und 10×10-Feld, Fahrtnachweise und Betriebsrevision. [Bildbelege des letzten Spielstands](https://github.com/Al1l1l1l1l1/Stammstrecken-Puzzle/actions/runs/47018374348) |
| Android | Die installierte ARM64-APK bewältigte den ersten Auftrag vom frischen Profil aus, die letzte Saisonstrecke aus einem vorbereiteten Stand mit 239 Verbindungen, den Kauf und Einsatz der Münchner U-Bahn mit Waggon und Lackierung, drei freie Runden und eine gewertete Betriebsrevision. Neun Geräteaufnahmen wurden gesichtet. [Geräteprotokoll](https://github.com/Al1l1l1l1l1/Stammstrecken-Puzzle/actions/runs/47008692592/job/143957558967) |
| APK | Der SHA-256 des direkt herunterladbaren Artefakts stimmt mit der geprüften Builddatei überein. [Installierbare APK](https://github.com/Al1l1l1l1l1/Stammstrecken-Puzzle/actions/runs/47008692592/artifacts/15678218339) · 60.005.559 Bytes · `849ef8ab63185b82a30512ad8f6cdbfde9eda7eda749858cd8f7055730badc69` |

Im ersten Android-Durchlauf brach »Angekommen« vor dem letzten Buchstaben um. Der Verzicht auf den Videobonus war kaum lesbar und kündigte eine Weiterleitung an, obwohl er nur das Bonusangebot schließt. Beim Ausrüsten einer Lackierung verdrängte ein Fahrzeugtext Gerds Kommentar. Im abschließenden Gerätelauf steht »Angekommen« auf einer Zeile. »Auf Videobonus verzichten« ist als eigene Aktion lesbar. Bei der ausgerüsteten Lackierung »Baustellengelb« stehen Gerds Name, sein Kommentar zum Baggerlack und die Aktion »Nicht mehr verwenden«. Ein gesonderter PlayMode-Fall prüft den Kommentar der Wartebank unmittelbar nach dem Ausrüsten und nach der Rückkehr vom Bahnsteig.

Die Sichtprüfung erfasste auch die Gutschrift von 10 GP und den Einkauf bei zu geringem Guthaben. Bei einem Preis von 300 GP und 10 GP Guthaben meldet das Spiel die fehlenden 290 GP. Beim freien Fahrtnachweis zählt »Verbindungen: 240 von 240« den Saisonfortschritt. Ein Schlussleser merkte an, dass die Zeile selbst den Bezug zur Saison offenlässt. Im 4×4-Einstieg verdeckt die Werkzeugleiste einen Teil des dekorativen Bauschilds. Während der Zugfahrt ist die Aufschrift vollständig sichtbar.

Der Kaltstart mit frischem Profil dauerte auf dem ARM64-Emulator 3,12 Sekunden. Die dort gemessenen 6,8 bis 7,0 Bilder/s stammen aus Softwaregrafik. Ein physisches Telefon stand nicht zur Verfügung. Die Einzeltextprüfung umfasst alle 240 Aufträge, der Gerätetest verwendete die oben angegebenen Spielstände. Produktive Werbeausspielung und eine vom Menschen gewählte externe Ziel-App im Android-Teilen-Dialog wurden nicht geprüft.
