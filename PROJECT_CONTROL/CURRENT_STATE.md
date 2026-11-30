# Stammstrecken-Puzzle
Stand 30. November 2026. Die 3D-Bahnwelt (WP-047) und Texte, Post und Klang (WP-048) sind auf `rework/manus-rundum-rework` integriert.
[WP-049](../WORK_PACKAGES/WP-049_Abschluss-Sternzeiten-Geraet-und-Aufraeumen.md) läuft auf `rework/wp-049-abschluss`.
Die [Android-Prüfung](https://github.com/Al1l1l1l1l1/Stammstrecken-Puzzle/actions/runs/46425658683) bestätigt den ersten Auftrag, das Saisonende mit vorbereitetem Spielstand, Fahrzeugkauf, Ausrüstung und Fahrt, drei freie Runden und eine bewertete Betriebsrevision.
Die Sternzeiten sind anhand von 50 Rätseln mit Notizen geprüft und bleiben Schätzwerte.
Die [getestete Handy-APK direkt laden](https://github.com/Al1l1l1l1l1/Stammstrecken-Puzzle/actions/runs/46425658683/artifacts/15387258677).
Die Handy-APK aus [der jüngsten Spielprüfung](https://github.com/Al1l1l1l1l1/Stammstrecken-Puzzle/actions/runs/46441118261) erreichte im virtuellen ARM-Android den Bahnsteig nach 3,45 s. Auf dem PC zeigte die Handy-APK mit der normalen Bildschirmausgabe des virtuellen Android 15 am Bahnsteig und im letzten 10×10-Rätsel jeweils 60 Bilder/s.
Der Android-Test erreichte 240 Verbindungen und kaufte die Münchner U-Bahn. Beim anschließenden Waggonkauf verlor er die ausgewählte Angebotskarte. Die Prüfung wartet jetzt nach jedem Blättern auf einen sichtbaren Wechsel und bestätigt Kauf und Ausrüstung.
Beim Android-Test mit übersetzter Handy-APK meldete das Spiel beim Speichern einen Lesefehler. Die gesicherten Haupt-, Sicherungs- und Zwischenstände waren vollständig gültig, auch die App konnte sie sofort erneut laden. Der Schreibvorgang verwendet jetzt einen einzigen validierten Datenstand und prüft identische Bytes nach einer fehlgeschlagenen Auswertung ein zweites Mal vollständig.
Maßgeblich sind die [Satire- und Lore-Bibel](../PRODUKT/SATIRE_UND_LORE_BIBEL.md) und das [Konzept 2.1](../PRODUKT/KONZEPT_2.1_RUNDUM_REWORK.md).
Zum Bauen den Workflow Unity CI auf dem gewünschten Branch starten. Der Android-Schritt liefert die APK.
Die früheren Produktionsunterlagen liegen im [Archiv](HISTORY/).
