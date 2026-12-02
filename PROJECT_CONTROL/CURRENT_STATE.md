# Stammstrecken-Puzzle

Stand 2. Dezember 2026. Nächstes offenes Arbeitspaket ist [WP-050 – Vollständige semantische und redaktionelle Neuabnahme](../WORK_PACKAGES/WP-050_Semantische-und-redaktionelle-Neuabnahme.md). Die Umsetzung steht aus.

Die Arbeitspakete WP-047, WP-048 und [WP-049](../WORK_PACKAGES/WP-049_Abschluss-Sternzeiten-Geraet-und-Aufraeumen.md) sind abgeschlossen. Das Rundum-Rework ist auf `main` und `rework/manus-rundum-rework`.
Die [geprüfte Handy-APK herunterladen](https://github.com/Al1l1l1l1l1/Stammstrecken-Puzzle/actions/runs/46500158143/artifacts/15426457457). Der [vollständige Prüflauf auf main](https://github.com/Al1l1l1l1l1/Stammstrecken-Puzzle/actions/runs/46500158143) ist grün.
Die Handy-APK bewältigte auf einem virtuellen Android mit ARM-Prozessor den ersten Auftrag, die letzte von 240 Verbindungen aus einem vorbereiteten Spielstand, den Kauf und die Fahrt mit Münchner U-Bahn, Waggon und Lackierung, drei freie Runden und eine bewertete Betriebsrevision. Der Kaltstart bis zum Bahnsteig dauerte auf diesem Gerät 3,33 s. Mit der Softwaregrafik des Servers lagen die Bildraten bei 6,9–7,1 Bildern/s und die Speicherspitze bei 630,2 MB.
Die PC-Messfassung aus denselben Spielquellen lieferte auf virtuellem Android 15 mit 6 GB und 1080 × 2400 Pixeln 60 Bilder/s am Bahnsteig und im aktiven 10×10-Rätsel sowie 30 Bilder/s in Ruhe. Kaltstarts dauerten 2,78–3,59 s, die gemessene Speicherspitze lag bei 494,1 MB. Die Zellen waren 84 Pixel breit. Die beiden Android-Fassungen stammen aus [demselben Prüflauf](https://github.com/Al1l1l1l1l1/Stammstrecken-Puzzle/actions/runs/46475468624).
Bei zusätzlicher Ausführung der Handy-APK mit Prozessorübersetzung auf dem PC traten auf Android 15 und 16 Speicherwarnungen auf. Die gesicherten Dateien waren gültig. Im gleichen virtuellen Android 15 spielte die native PC-Fassung mit dem betroffenen Spielstand bis zur Betriebsrevision weiter. Ein physisches Handy stand für die Prüfung nicht zur Verfügung.
Die Sternzeiten bleiben Schätzwerte. In 50 geprüften Rätseln waren drei Sterne mit Notizen erreichbar. Menschliche Spielzeiten zur Kalibrierung stehen aus.
Das Dienstpostfach enthält 40 Mails. 19 gehören zu festgelegten einmaligen Anlässen, 21 sind Rundschreiben.
Der iOS-Bau ist bis zum iOS-Start ausgeschaltet.
Produktgrundlagen sind die [Satire- und Lore-Bibel](../PRODUKT/SATIRE_UND_LORE_BIBEL.md) und das [Konzept 2.1](../PRODUKT/KONZEPT_2.1_RUNDUM_REWORK.md). Frühere Produktionsunterlagen liegen im [Archiv](HISTORY/).
Zum Bauen auf dem gewünschten Branch den Workflow Unity CI starten. Auf `main` stellt die abschließende Android-Spielprüfung die einzelne APK zum Download bereit.
