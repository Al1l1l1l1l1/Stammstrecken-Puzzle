# WP-050 · Redaktionelle Neuabnahme

Ausgangspunkt ist der mit GitHub abgeglichene Main-Commit `4ff6625cdcfbf2a8b1e2b15da35559dd85282d5a`. Gegenstand ist die installierbare deutsche Android-Fassung mit der Spielszene MobilePreview. Die folgenden Einzelprotokolle ordnen den Wortlaut, soweit vorhanden seine Vorfassung und beide Lesungen einander zu.

| Spielbereich | Erfasster Umfang | Einzelprotokoll |
| --- | --- | --- |
| Kampagne | Alle 240 Aufträge mit Titel, Störungsmeldung und Ergebnis, einschließlich Wiederholung und Saisonende | [240 zusammenhängende Lesungen](../Content/Reviews/WP-050/Kampagne.jsonl) |
| Kataloge | 541 ursprüngliche und 575 abschließende Leseeinheiten. Ein Brief umfasst Absender, Betreff, zusammenhängenden Text und Nachsatz. Eine Leseeinheit kann mehrere Zustände oder Felder umfassen. | [Kataloglesungen](../Content/Reviews/WP-050/Katalog.jsonl) |
| Zusammengesetzte Anzeigen | 69 ursprüngliche und 95 abschließende Spielsituationen, von der Begrüßung bis zum geteilten Fahrtnachweis | [Anzeigen im Zusammenhang](../Content/Reviews/WP-050/Anzeigen.jsonl) |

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

Die Sichtprüfung im Handyformat führte zu weiteren Korrekturen. Postfachübersicht und geöffnete Briefe haben getrennte Ansichten und passende Rückwege. In der Tageslage erscheint die zweite Abfrage nur bei verfügbarem Video. Vor einem zu teuren Kauf steht der fehlende Betrag am Gegenstand. Die Betriebsrevision erläutert ihre Wertung, ihre gewählte rote Karte zeigt helle Schrift. Im Menü der Dauerbaustelle bleiben die darunterliegenden Bahnsteigknöpfe verborgen. Die Fälle U082 bis U095 zeigen den Wortlaut im Zusammenhang.

## Welche Textquellen außerhalb der Spielhandlung liegen

Die 240 internen Einstiegsableitungen der Rätselerstellung werden nicht als Spielhilfe geladen. Entwicklungs- und Kalibrierungsszenen besitzen eigene Einstiegspunkte. Die ausgelieferte Spielszene bindet den internen Bedienplatz für Versuchsleitung nicht ein. Der in der Entwicklungsversion sichtbare Bauzeitexport und die im UI-Lesepaket benannten Fehlerfälle wurden berücksichtigt.

In der Offline-Lizenzanzeige wurden die 57 deutschen Kopf- und Zuordnungseinheiten gelesen. Jede der 56 eingebetteten fremden Lizenzfassungen stimmt byteweise mit ihrem bisherigen Quellbereich überein. 410 Bereichszuordnungen und Zuschreibungen sind erhalten. Die fremden Vertragstexte wurden weder sprachlich neu abgenommen noch juristisch beurteilt.

## Technische und praktische Prüfung

Lokale Prüfungen umfassten die 14 C#-Assemblies mit dem Compiler der installierten Unity-Version 6000.3.23f1, den gesonderten Android-Teilenpfad in C# und Java, die Textbibliotheksprüfung mit zwölf Fehlerproben, Satire-/Kosmetik-/Endlosdaten und die 13 Architekturprüfgruppen. Die Sperrdateien und Projektionen wurden aus den Quellen wiederhergestellt. Die gezielten PlayMode-Fälle prüfen die echte Ergebnisansicht einschließlich Revision von drei auf einen Stern, Übungsfahrt und Endloswertung.

Der lokale Unity-Editor konnte seinen Lizenzdienst in dieser Umgebung nicht erreichen. Aus der lokalen Kompilation folgt kein Nachweis einer laufenden Spielansicht. Die Ergebnisse von Unity, Android und der Bildprüfung werden nach Ausführung mit ihrem jeweiligen Buildstand ergänzt.
