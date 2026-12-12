# Orizont RSS — stare și istoric de proiect

## 2026-12-01 — URL-uri YouTube directe în căutare (nepublicat)

- Pentru linkul direct al unui videoclip, lista încearcă acum să preia titlul prin metadatele publice YouTube, fără API key; dacă YouTube nu răspunde cu titlu, rămâne textul generic și linkul este utilizabil. CoreSmoke: 374; `verify-source.ps1 -Mode Quick -NoRestore` a trecut. Confirmat de utilizator cu JAWS 2026: titlul real se afișează corect.
- Câmpul „Caută pe YouTube” acceptă acum și URL-uri directe de videoclip, playlist sau canal, pe lângă termeni de căutare. Sunt recunoscute linkurile standard, scurte, Shorts/live/embed, playlist, canal cu ID, `@handle`, rutele vechi `/c/` și `/user/` și feedurile RSS YouTube.
- Selectorul tipului de căutare se adaptează tipului linkului. Linkurile video sunt oferite ca rezultat direct cu comenzile existente de deschidere. Linkurile de canal/playlist sunt convertite în feed RSS și verificate; adăugarea rămâne permisă numai când feedul este funcțional. Pentru `@handle`, aplicația rezolvă ID-ul canonic din pagina publică. URL-urile care nu sunt YouTube sau au un format nerecunoscut sunt respinse cu mesaj clar; căutarea după text simplu rămâne neschimbată.
- Build Release fără avertismente/erori; `verify-source.ps1 -Mode Quick -NoRestore` trecut, inclusiv 372 CoreSmoke, 157 WorkflowSmoke, 42 RulesSmoke, 103 ShortcutsSmoke, 76 AiProviderSmoke și localizare completă: 1.745 chei în fiecare din opt limbi. Nu s-a creat distribuție. Versiunea publicată rămâne 1.6.9.
- Executabilul local de test este `bin/Release/net8.0-windows10.0.17763.0/Orizont.exe`. Utilizatorul a confirmat cu JAWS 2026 că introducerea unui URL YouTube în câmpul de căutare funcționează. Confirmarea nu afirmă separat testarea fiecărui format rar de URL.

## 2026-11-18 — Scurtături YouTube confirmate cu JAWS

- Confirmat de utilizator: Ctrl+Alt+V deschide lista videoclipurilor canalului YouTube, iar Ctrl+Alt+Y deschide dialogul de căutare YouTube. Ambele sunt în sursă, nepublicate.
- Tot nepublicate: lista canalului în limba interfeței și butonul „Traducere” din fereastra de transcript. Traducerea cu furnizorul AI implicit este confirmată de utilizator (19 noiembrie 2026); traducerea cu DeepL nu este încă verificată.

## 2026-11-15 — Verificare JAWS: fereastra de actualizare (remediată în sursă)

- Confirmat de utilizator, în copia de test: notele din „Actualizare disponibilă” se citesc rând cu rând cu săgețile. Cauza a fost lipsa atributului `AcceptsReturn="True"` la caseta notelor, singura casetă numai citire multi-linie fără el.
- Remediul este în sursă, necomis. Versiunea publicată 1.6.7 nu are remediul; notele 1.6.7 care afirmau contrariul trebuie corectate în versiunea următoare.

- Constatat de utilizator, în versiunea de test: notele din „Actualizare disponibilă” se citesc în continuare ca un singur rând, la fel ca în 1.6.6 și 1.6.7. Afirmația că se citesc rând cu rând, din notele 1.6.7, nu este confirmată de JAWS.
- Lista canalului afișează câte 30 de videoclipuri pe tranșă; „Mai multe rezultate” încarcă tranșa următoare.

## 2026-11-15 — Verificare JAWS: transcript și focus

- Confirmat de utilizator cu JAWS: Alt+K deschide opțiunile de salvare a transcriptului, iar salvarea a reușit. Escape închide ferestrele deschise și readuce focusul la locul de unde a pornit.
- Verificarea a fost făcută în versiunea de test, nu în instalarea publicată 1.6.7. Acceptanțele A02, A07, A09 și A11 rămân deschise; această confirmare nu le închide.
- Rămân de verificat în versiunea de test: lista canalului și notele din fereastra de actualizare.
- Instalatorul se verifică doar când există un instalator nou; până atunci rămâne neverificat.

## 2026-11-10 — Lucrări nepublicate după 1.6.7

- Versiunea publicată rămâne 1.6.7. În sursă, nepublicate: linkuri numai HTTP, HTTPS și mailto în Cititor, ștergerea fișierelor temporare vechi de salvare, raport pentru erorile de fundal, jurnal tehnic `jurnal.txt` în folderul de diagnostic, SDK fixat la .NET 8 prin `global.json`.
- Microsoft Edge WebView2 SDK este actualizat la 1.0.4314.35. Utilizatorul a confirmat la 10 noiembrie 2026 că WebView2 funcționează bine cu versiunea nouă.
- Verificarea completă a sursei a trecut local și pe GitHub Actions la `820e95a`.

## 2026-11-08 — Versiunea 1.6.7 publicată

- Publicată: tag `v1.6.7` pe `be49fba`, release GitHub cu installerul offline, arhiva portabilă, arhiva sursă și fișierele SHA-256. Pagina de prezentare trimite la 1.6.7 după publicare.
- Ghidurile de utilizator din pachetul 1.6.7 afișează încă 1.6.6 în antet și subsol; sursele au fost actualizate după tag, pentru versiunea următoare.
- Neverificat cu JAWS: lista canalului, Alt+K, salvarea transcriptului, notele din actualizare, focusul după Escape, instalatorul. Acceptările A02, A07, A09 și A11 rămân deschise.
- WinGet: PR-ul #462294 conține încă manifestele 1.6.6 și așteaptă moderatorul; actualizarea pentru 1.6.7 nu a fost făcută.

## 2026-11-08 — Pregătire 1.6.7 (în pregătire locală)

- Versiunea curentă publicată rămâne 1.6.6. Candidatul 1.6.7 este în pregătire locală: numărul de versiune este setat în aplicație și în instalator, `RELEASE-NOTES-1.6.7.md` și secțiunea din `CHANGELOG.md` există, iar `docs/RELEASE-STATUS.json` are candidatul în starea `preparation-in-progress`.
- Nu există pachete, tag sau release pentru 1.6.7. Pachetele se construiesc doar la cerere expresă.
- Verificare completă `verify-source.ps1 -Mode Full` trecută în worktree la commit-ul `6952168`. CoreSmoke 333 verificări; verify-source Quick, verify-release-consistency și verificarea localizării trecute.
- Funcționalități noi față de 1.6.6: rezultatele YouTube se deschid în fereastra Orizont, cu focus revenit după Escape; lista canalelor abonate; Alt+K pentru transcript; transcripturi în `Transcripts`; folderele implicite în engleză; notele din fereastra de actualizare citibile cu săgețile.
- De verificat cu JAWS înainte de pachete: lista canalului, Alt+K, salvarea transcriptului, notele din actualizare, focusul după Escape în toate ferestrele, instalatorul (folderele nesigure și dezinstalarea).

## 2026-11-07 — Fereastra YouTube: focus, liste, canale și transcript

- Videoclipurile YouTube se deschid implicit în fereastra Orizont (WebView2), inclusiv din rezultatele căutării (Enter, dublu clic) și din articolele canalelor abonate. Butonul „Deschide în browser” rămâne în browser.
- Focusul revine pe videoclipul deschis: în rezultatele căutării, în lista canalului și în lista articolelor, după închiderea playerului cu Escape.
- Meniul Feeduri → Organizare → „Vezi toate videoclipurile canalului YouTube”: listează toate videoclipurile unui canal abonat, cu „Mai multe rezultate”. Cookie-ul de consimțământ este trimis, fără el YouTube nu returnează lista.
- Lista canalului și a rezultatelor afișează titlul și canalul (ToString al rezultatului video, ca la vocile SAPI5).
- Playerul: Alt+K deschide transcriptul în fereastra de transcript. Textul de ajutor din player și din rezultate este actualizat în cele opt limbi.
- Verificări: CoreSmoke 332 trecute; verify-source Quick trecut; verificarea localizării trecută. Executabilul de test din locația standard a fost reconstruit la 19:54.
- Neverificat cu JAWS: meniul canalului, lista canalului, focusul după Escape în toate ferestrele, Alt+K. Commit local creat, nepublicat (nu este împins); comenzile sunt detaliate în WORKLOG.md (intrările din 2026-11-07).

## 2026-11-06 — Versiunea curentă 1.6.6, publicată; CLA și WinGet

- Versiunea publică curentă este 1.6.6, publicată la 6 noiembrie 2026: tag `v1.6.6` pe commit-ul `736940b`, release GitHub cu instalatorul offline, arhiva portabilă, arhiva sursă și fișierele SHA-256. 1.6.5 este versiunea publicată anterioară și rămâne doar în istoric.
- Pagina de prezentare afișează 1.6.6. Sursele ghidurilor de utilizator sunt la 1.6.6, dar pachetul publicat 1.6.6 conține ghidurile cu versiunea 1.6.5 în antet și subsol; corectarea ajunge abia în versiunea următoare.
- WinGet: pull request-ul [#462294](https://github.com/microsoft/winget-pkgs/pull/462294) a fost actualizat la 1.6.6. Semnătura CLA a fost înregistrată de utilizator prin comentariul de acceptare; verificarea `license/cla` este verde, iar eticheta `Needs-CLA` a dispărut. PR-ul așteaptă aprobarea unui moderator voluntar.
- Rămân neverificate cu JAWS: instalatorul (refuzul folderelor nesigure, dezinstalarea), canalele și playlisturile YouTube, importul transcriptului din clipboard și deschiderea în browser din dialogul transcriptului. Acceptările A02, A07, A09 și A11 rămân deschise.
- Nu există încă o versiune candidat după 1.6.6.

## 2026-11-02 — Transcript YouTube confirmat și rezultate video pe mai multe pagini

- Preluarea automată a transcriptului funcționează, confirmat manual de utilizator cu JAWS 2026. Lista pistelor se cere prin Innertube (client Android), cu rezervă pagina videoclipului; parserul citește ambele formate de subtitrare. Concluzia din 31 octombrie, „preluarea automată nu este confirmată”, este înlocuită de aceasta; rezerva din clipboard rămâne.
- Lista limbilor din fereastra transcriptului se citește curat în JAWS 2026 (numai numele limbii, cu „(generat automat)” unde este cazul).
- După unificarea helperilor comuni ai serviciilor YouTube (`Services/Rss/YouTubeCommon.cs`), utilizatorul confirmă că toate funcțiile YouTube verificate funcționează; cititorul nu a fost precizat (detalii în `WORKLOG.md`, intrarea de refactorizare).
- Utilizatorul a confirmat și descărcarea, copierea și salvarea transcriptului ca `.txt` din fereastra transcriptului (JAWS 2026, seara zilei de 2 noiembrie 2026, după ora 18:00; detalii în `WORKLOG.md`, intrarea din 2 noiembrie 2026, a doua).
- La căutarea de videoclipuri, butonul „Mai multe rezultate” încarcă pagina următoare (limita de 20 a fost ridicată la 60 pe pagină); confirmat manual cu JAWS 2026. Canalele și playlisturile păstrează limita anterioară.
- CoreSmoke 317 verificări trecut la reverificarea din 2 noiembrie, după corectarea unei erori de compilare din `tests/CoreSmoke/Program.cs` (intervenția inițială raporta 315, cifră depășită de codul actual). Executabilul din locația standard a fost reconstruit; publicare autonomă fără erori. `verify-source.ps1 -Mode Quick -NoRestore` și `verify-localization.ps1 -RequireComplete` au trecut la 2 noiembrie, după intervenția inițială. Detalii în `WORKLOG.md`.
- Nicio distribuție, arhivă, tag sau release; ultima versiune publicată rămâne 1.6.5.

## 2026-10-31 — Transcript YouTube cu rezervă prin clipboard

- În Hub-ul YouTube, butonul „Transcript YouTube” apare doar la rezultate video. Fereastra încearcă preluarea automată, apoi permite deschiderea videoclipului în browser și importul explicit al transcriptului copiat în clipboard; textul poate fi citit cu săgețile, copiat și salvat ca `.txt`.
- Preluarea automată nu este confirmată funcțional: pe un video public pagina a oferit 7 piste, dar endpointul pistei a răspuns cu HTML gol; endpointul intern `get_transcript` a răspuns HTTP 400 `FAILED_PRECONDITION`. Mesajul din aplicație oferă alternativa din browser.
- Verificare automată completă: CoreSmoke 307, `verify-source.ps1 -Mode Quick -NoRestore` trecut și 1.689 chei validate în fiecare din cele opt limbi. Acceptarea cu JAWS 2026 rămâne de făcut.
- Nu s-a creat distribuție, arhivă, tag ori release; ultima versiune publicată rămâne 1.6.5.

## 2026-10-31 — Rezultatele YouTube nu dispar dacă verificarea RSS eșuează

- Căutarea canalelor și playlisturilor păstrează candidatul găsit pe YouTube chiar dacă RSS-ul nu răspunde ori nu poate fi citit. Utilizatorul vede rezultatele verificate/neverificate, poate deschide pagina YouTube sau reîncerca verificarea RSS. Abonarea rămâne permisă doar pentru fluxurile verificate.
- CoreSmoke 304 și `verify-source.ps1 -Mode Quick -NoRestore` au trecut. Localizarea: 1.683 de chei în fiecare dintre cele opt limbi, fără chei lipsă, duplicate, valori goale sau erori de format.
- Executabilul autonom de test este în `bin/Release/net8.0-windows10.0.17763.0/win-x64/publish/Orizont.exe`. Verificarea cu JAWS 2026 pentru anunțarea stărilor, focalizare/navigare și reîncercarea fluxurilor rămâne de făcut.
- Importul transcriptelor YouTube rămâne ascuns și în afara acceptării acestei funcții. Nicio distribuție, arhivă, tag sau release nu a fost creată; ultima versiune publicată rămâne 1.6.5.

## 2026-10-31 — Hub YouTube unificat integrat local (Varianta B)

- În fereastra de descoperire RSS/podcast (`DiscoverTopicWindow`), cele trei butoane YouTube anterioare au fost consolidate într-un singur buton aerisit: „Caută pe YouTube…”. Antetul a fost curățat de textele introductive repetitive, iar câmpul de căutare a primit instrucțiuni clare pentru utilizatorii de cititoare de ecran (JAWS 2026).
- Fereastra dedicată `YouTubeSearchWindow` oferă o experiență unificată: comutare rapidă între „Canale (pentru abonare RSS)”, „Playlisturi (pentru abonare RSS)” și „Videoclipuri (pentru vizionare în browser)” prin butoane radio grupate. Tasta Enter în câmpul de căutare lansează căutarea imediat, iar focusul este transferat automat pe primul rezultat.
- Pentru canale și playlisturi, butonul „Adaugă feed verificat” adaugă feedul direct în fluxul de configurare a folderelor din Orizont RSS. Pentru videoclipuri, pe lângă „Deschide în browser”, a fost introdusă comanda „Abonează-te la canal”, care identifică și verifică fluxul RSS al canalului asociat videoclipului și permite abonarea directă.
- Parsarea YouTube a fost consolidată: `YouTubeChannelSearchService` suportă acum și formatul `lockupViewModel` (`LOCKUP_CONTENT_TYPE_CHANNEL`) pe lângă `channelRenderer`, iar `YouTubeVideoSearchService` extrage `ChannelId` când este disponibil.
- Verificări: `verify-source.ps1 -Mode Quick` a trecut integral (CoreSmoke 300, WorkflowSmoke 157, RulesSmoke 42, ShortcutsSmoke 95, AiProviderSmoke 76, LocalizationSmoke 1.643 resurse în 8 limbi, eSpeak NG 132/104, 0 mojibake, `git diff --check` curat).
- Executabil autonom de test în locația standard: `bin\Release\net8.0-windows10.0.17763.0\Orizont.exe` (SHA-256: `4049AC7C4F956708F186D9CD480E30CC9C89B03652EEC83117FF4424DA48AB92`).
- Nu s-a creat nicio distribuție sau release; v1.6.5 rămâne versiunea de referință publicată.

## 2026-10-31 — Căutare de videoclipuri YouTube integrată local

- În fereastra de descoperire RSS/podcast există un buton „Caută videoclipuri YouTube”, care deschide o fereastră dedicată cu listă de rezultate. Căutarea publică nu necesită cheie API; termenii sunt trimiși la YouTube.
- Rezultatele arată titlul și canalul și se navighează cu săgețile. Enter, dublu clic sau „Deschide în browser” deschide pagina selectată în browserul implicit. Videoclipurile sunt rezultate punctuale, nu abonamente RSS.
- Probă live: HTTP 200, 20 videoclipuri parsate din pagina YouTube (titlu/canal/ID). CoreSmoke 300; 1.616 chei localizate complet în opt limbi; codare și compilare autonomă reușite.
- Executabilul local de test, cu runtime inclus: `bin/Release/net8.0-windows10.0.17763.0/win-x64/publish/Orizont.exe`.
- Confirmare manuală de la utilizator: căutarea și găsirea videoclipurilor funcționează. Nu s-a consemnat separat cititorul folosit sau verificarea individuală a focalizării, anunțului titlu/canal și deschiderii în browser; nu prezentăm aceste detalii drept test JAWS confirmat. Fluxul depinde de HTML-ul și filtrul neoficial YouTube și se poate schimba sau limita.
- Nu s-a creat distribuție, arhivă, tag ori release; v1.6.5 rămâne ultima versiune publicată. Sonarpad a fost folosit doar ca referință, fără cod copiat; detalii în `WORKLOG.md`.

## 2026-10-31 — Căutare de playlisturi YouTube integrată local

- În fereastra de descoperire RSS/podcast, butonul nou „Caută playlisturi YouTube” caută după cuvinte-cheie pe pagina publică YouTube, fără cheie API. Căutarea canalelor existente rămâne separată.
- Sunt recunoscute formatele actual și vechi ale rezultatelor; videoclipurile nu sunt afișate ca playlisturi. Fluxul RSS standard al fiecărui playlist este verificat, iar în lista comună apar numai fluxurile funcționale cu articole. Rezultatele păstrează selecția/focusul inițial, navigarea cu săgeți și adăugarea existentă ca feed verificat.
- Probă live: pagina publică YouTube a răspuns HTTP 200 și a prezentat 20 de rezultate playlist; fluxul RSS al unui rezultat a răspuns HTTP 200 cu 14 intrări. CoreSmoke: 296 verificări; localizare: 1.595 de chei complete în opt limbi; codare: fără mojibake; `git diff --check`: fără erori.
- Executabil autonom de test în locația standard `bin/Release/net8.0-windows10.0.17763.0/Orizont.exe`. Acceptarea practică cu JAWS 2026 rămâne deschisă pentru buton, anunțul că termenii se trimit către YouTube, focus, săgeți și adăugarea feedului.
- Limită: YouTube nu oferă aici un API oficial stabil; se folosesc pagina HTML publică și filtrul ei neoficial, care se pot modifica sau limita. Nu s-a creat distribuție, arhivă, tag ori release; 1.6.5 rămâne ultima versiune publicată.

## 2026-10-29 — Căutare canale YouTube integrată local

- În fereastra de descoperire RSS/podcast există acum butonul „Caută canale YouTube”. Căutarea se face după cuvinte-cheie pe pagina publică YouTube, fără cheie API; termenul este trimis serviciului YouTube.
- Rezultatele sunt canale, nu videoclipuri. Pentru fiecare se generează fluxul RSS standard și se verifică accesul și existența articolelor; lista afișează doar fluxuri funcționale, fără duplicate. RSS-ul se adaugă drept feed obișnuit în Orizont, fără sincronizare NewsBlur.
- Limita tehnică este notată în `ROADMAP.md`: pagina publică și filtrul folosit nu sunt un API stabil și se pot schimba sau limita. Introducerea adresei unui canal rămâne varianta de rezervă.
- Teste: `verify-source.ps1 -Mode Quick` a trecut (CoreSmoke 289, WorkflowSmoke 157/157, RulesSmoke 42, ShortcutsSmoke 95, AiProviderSmoke 76, LocalizationSmoke 1.585 resurse / 1.400 texte în opt limbi, eSpeak NG 132/104 și validatorii Quick). Pagina publică YouTube pentru „NASA” a răspuns, iar fluxul RSS NASA a returnat HTTP 200 și 15 articole.
- Executabil autonom de test: `bin/Release/net8.0-windows10.0.17763.0/Orizont.exe`; hash SHA-256 pentru `Orizont.dll`: `909B63CCC6DF439762D3F6379CB2FE3CBEDA88EB34184268CB7FD763BC5B82B0`. Acceptarea practică cu JAWS 2026 rămâne deschisă. La restaurarea pentru publicare locală, NU1900 a împiedicat auditul vulnerabilităților NuGet; nu s-a creat distribuție.
- Versiunea publicată rămâne 1.6.5; `docs/RELEASE-STATUS.json` nu primește un candidat nou. Nu există distribuție sau publicare pentru această schimbare.

## 2026-10-28 — Stare: 1.6.5 publicat, WinGet în așteptare

- Release public v1.6.5 este publicat și verificat. Pagina de confidențialitate este live.
- Manifestul WinGet 1.6.5 (PR #462294) așteaptă aprobarea unui moderator. Botul cere CLA pe contul `grifnas`, cu eticheta `Needs-CLA` încă pe PR, deși verificarea `license/cla` a apărut ca reușită. Detalii în `WORKLOG.md`, intrarea din 28 octombrie.

## 2026-10-26 — Pregătire v1.6.5: candidat local, nepublicat

Stare: versiunea 1.6.5 este pregătită local (`candidateStatus` `preparation-in-progress`). Nu există distribuție, tag sau release. Ultima versiune publică rămâne v1.6.4.

Ce rămâne înainte de publicare, în ordinea propusă:
1. Verificarea practică cu JAWS 2026 și sunet real pentru bara podcastului, volum (Alt+săgeți), pauză între fereastra principală și Cititor, și tasta Application în modul text.
2. Cerere expresă pentru distribuție: `verify-source.ps1 -Mode Full` cu instalator, `verify-distribution`, arhive și hash-uri.
3. Cerere expresă pentru publicare: tag, release, push pe `main`, paginile publice (cele opt `docs/index*.html`), manifestele WinGet 1.6.5 și PR-ul WinGet.

Detalii: [WORKLOG.md](../WORKLOG.md) (intrarea din 26 octombrie 2026) și [RELEASE-NOTES-1.6.5.md](../RELEASE-NOTES-1.6.5.md).

## 2026-10-15 — Autentificarea în doi pași pe GitHub activată

Utilizatorul a activat 2FA pentru contul `grifnas`, înaintea termenului de 21 octombrie 2026. Punctul din ROADMAP este închis. Nicio modificare de cod sau distribuție.

Starea sursei: toate modificările pregătirii v1.6.2 sunt în cele șapte commituri de pe `pregatire-1.6.2`, din care ultimul este `caf6c05` (AngleSharp 1.7.1). Arborele de lucru este curat. Ramura nu este împinsă pe GitHub și `main` rămâne la 1.6.1.

## 2026-10-14 — Decizie: semnarea digitală, aprobată și amânată

Utilizatorul a analizat alternativele de semnare digitală a instalatorului (punctul 8 din auditul din 13 octombrie) și agreează propunerea: SignPath Foundation (gratuit, open source), cu Certum Open Source in the Cloud ca rezervă și Microsoft Store ca opțiune separată. Lucrarea este amânată pentru o dată ulterioară și nu se începe fără o nouă cerere expresă. Detaliile, condițiile și pașii de reluare sunt în [ROADMAP.md](ROADMAP.md), secțiunea „Lucrare aprobată și amânată — semnarea digitală a instalatorului”. Nicio modificare de cod.

## 2026-10-14 — Ghidurile utilizatorului actualizate pentru pregătirea v1.6.2

La cererea utilizatorului, cele opt ghiduri (`docs/user-guides`) descriu modificările vizibile din pregătirea v1.6.2. Paragraful despre descoperirea surselor a fost rescris (găsirea pe site, căutarea după subiect prin Feedly, cu anunțul de confidențialitate). Au fost completate paragrafele despre Cititor Orizont (text fără meniuri și liste laterale), vocea eSpeak NG (volum), AI (Escape, răspuns Gemini tăiat), OPML (feedurile neorganizate la rădăcină), articolele vechi (rămân după ce ies din flux) și actualizarea lentă (descărcare paralelă, „nimic nou”). Nu s-au adăugat secțiuni, titluri, ancore, linkuri sau taste noi; structura este identică în toate limbile. Numele comenzilor sunt cele traduse din interfață. `verify-user-guides` și verificarea codării au trecut, Quick a trecut, iar ghidurile actualizate sunt în folderul executabilului de test. Versiunea afișată în antetul și subsolul ghidurilor („1.6.0”) nu a fost schimbată; se actualizează la publicarea versiunii. Traducerile nu au revizie de vorbitor nativ.

## 2026-10-14 — Pregătire v1.6.2: căutarea după subiect prin Feedly, etapa 2

Utilizatorul a aprobat etapa 2 a studiului. `FeedDiscoveryService.SearchTopicAsync` folosește căutarea publică Feedly (`cloud.feedly.com/v3/search/feeds`, cu limba interfeței) și verifică fiecare rezultat; titlurile vin din Feedly, iar ordinea urmează relevanța. Pentru un domeniu combină descoperirea pe site cu Feedly, fără dubluri. Limitarea serviciului (429) și erorile sunt explicate. `DiscoverTopicWindow`: anunț în textul de prezentare, în ajutorul butonului și în mesajul de stare; rezultatele verificate, cu primul selectat și focalizat; căutare anulată la închidere. `TopicFeedSearchService.SearchLiveAsync` (feedsearch.dev) a fost eliminat. `THIRD-PARTY-NOTICES.md` menționează Feedly. Probă reală: „tehnologie” 6 feeduri verificate (din 20 propuse), „astronomie” 15, „jazz” 20, heise.de 15 (etapa 1: 0), bbc.co.uk 1 (feed secundar). CoreSmoke: 256. LocalizationSmoke: 1.505 resurse. Quick a trecut, iar executabilul autonom a fost refăcut. Rămâne proba practică cu JAWS 2026. Nu s-a creat distribuție.

## 2026-10-14 — Pregătire v1.6.2: găsirea feedurilor pe un site, etapa 1

Un studiu (`Studiu cautare RSS 2026-10-14.md`, păstrat în `Documents\Claude`) a arătat următoarele. Căutarea după subiect pe internet nu funcționa: termenul era trimis ca adresă la feedsearch.dev, care răspundea 400, iar eroarea era ascunsă. Descoperirea pe site propunea 8–11 adrese pe site, majoritatea nefuncționale, de verificat manual. Filtrul „Toate categoriile” nu funcționa în interfețele străine.

Etapa 1, aprobată de utilizator, este integrată local. `FeedDiscoveryService` descoperă și verifică automat feedurile: adresă de feed directă, `link rel=alternate` (RSS, Atom, RDF) și linkuri după adresă sau text, citite cu AngleSharp. Are reguli pentru YouTube (cu cookie de refuz al celor neesențiale pentru pagina de consimțământ), Reddit, GitHub, Mastodon/Fediverse, Medium, WordPress, Blogger, Ghost și Substack. Mai acoperă articolul (se caută și pe pagina principală), paginile-listă de feeduri și adresele uzuale ca rezervă. Rezultatele sunt verificate în paralel (6), fără dubluri, cu feedurile de comentarii la final. Fereastra „Găsește feeduri pe un site” afișează numai feeduri verificate, cu titlu, număr de articole și ultimul articol, iar primul rezultat primește focusul. `RssReader.DiscoverAsync` a fost eliminat; `RssReader.LoadPreviewAsync` citește și titlul fluxului. Filtrul de categorii folosește cheia categoriei, iar categoriile sunt traduse. Pe 26 de adrese reale: 24 cu feeduri verificate (anterior 21, cu multe propuneri moarte); BBC și heise nu declară feeduri în pagină. CoreSmoke: 251. Quick a trecut, iar executabilul autonom a fost refăcut. Etapa 2 (căutarea după subiect prin Feedly, cu anunț de confidențialitate) rămâne de decis. Rămâne proba practică cu JAWS 2026. Nu s-a creat distribuție.

## 2026-10-13 — Verificare automată extinsă a traducerilor

La cererea utilizatorului, localizarea a fost verificată în toate limbile interfeței și transformată în teste permanente în LocalizationSmoke: verificarea calității catalogului (trunchiere, cuvinte românești rămase, combinații de taste, cu numele locale ale tastelor: Strg, Umschalt, Maj, Mayús, Maiusc) și scanarea ferestrelor (toate cele 24, construite cu date de probă, fără afișare, profil sau rețea), plus textele modelelor citite de JAWS. Rezultat pe sursa curentă: nicio problemă în 10.129 de valori și 5.607 texte de interfață, în șapte limbi. Testul a fost validat pe resursele versiunii publice 1.6.1, unde prinde „Toate folderele” trunchiat, și pe erori introduse temporar în engleză, prinse în catalog și în trei locuri din ferestre. Lista limbilor pentru Google Translate afișa numele în engleză în toate interfețele (de exemplu „Romanian (Română)”). La cererea utilizatorului, numele sunt acum traduse în limba interfeței, cu numele nativ între paranteze când diferă: 37 de chei noi în cele opt limbi, „Română” fiind refolosită. Quick a trecut (LocalizationSmoke: 1.484 resurse, 10.388 de valori de catalog verificate), iar executabilul autonom de test a fost refăcut. A07 rămâne deschis pentru proba JAWS și revizia umană.

## 2026-10-13 — Pregătire v1.6.2: actualizare paralelă și condiționată a feedurilor

La cererea utilizatorului (propunere din audit), după măsurare conform regulii 15. Pe 39 de fluxuri publice (catalogul demonstrativ plus 9 site-uri), actualizarea succesivă dura 32–36 de secunde, din care 21 de secunde erau un singur site care nu răspundea; fără el, 10,5–12 secunde. 21 din 39 de fluxuri publică ETag/Last-Modified, iar 19 au răspuns cu 304 la a doua cerere.

Implementare locală: `FeedDownloadScheduler` (maximum 6 descărcări simultane, 2 pe site), `RssReader.LoadIfChangedAsync` (antete condiționate, 304, citire XML în afara firului interfeței) și `Feed.RssETag`/`RssLastModified`. Versiunea se reține numai după îmbinarea reușită, se trimite numai dacă feedul are articole și se șterge la schimbarea adresei. `RefreshFeedsViaRssAsync` prelucrează feedurile pe firul interfeței, în ordinea terminării, cu aceeași tratare a erorilor, anulării, păstrării și mesajelor. Măsurat cu codul nou pe 38 de fluxuri: 12,0 s înainte, 1,4 s la prima actualizare, 1,0 s la a doua (17 „nimic nou”). CoreSmoke: 238; ScaleSmoke trecut. Quick a trecut, iar executabilul autonom de test a fost refăcut. Rămâne proba practică cu JAWS 2026 pe profilul utilizatorului. Nu s-a creat distribuție.

## 2026-10-13 — Pregătire v1.6.2: textul integral extras cu SmartReader

La cererea utilizatorului (propunere din auditul din 13 octombrie), extragerea textului integral folosește SmartReader 0.9.6, cu extractorul existent ca rezervă. Prototip și comparație pe 24 de articole reale de pe 12 site-uri (GSMArena, HotNews, Digi24, Adevărul, G4Media, El País, Der Spiegel, heise, BBC, ANSA, Index.hu, g1). SmartReader elimină meniurile, listele laterale și rândurile de autor. Repară Digi24 (articol tăiat de extractorul vechi) și g1 (0 cuvinte înainte); toate frazele reale verificate sunt prezente. Index.hu (live) și heise (nerecunoscut de 0.9.6) folosesc rezerva, cu text identic celui de dinainte.

Alegerea versiunii a aparținut utilizatorului: 0.9.6 aduce System.Text.Json 8.0.5, deci aplicația rămâne pe biblioteca JSON a runtime-ului .NET 8 (8.0.31 verificat în build), fără efect asupra salvării feedurilor și setărilor. Versiunea 0.11.1 (cu rezultate mai bune pe heise) ar fi adus System.Text.Json 10 pentru toată aplicația și rămâne opțiune la trecerea pe .NET 10. CoreSmoke: 227. Quick a trecut, iar executabilul autonom de test a fost refăcut. Licențele au fost adăugate în `Licenses/` și `THIRD-PARTY-NOTICES.md`. Rămâne proba practică în Cititor Orizont. Nu s-a creat distribuție.

## 2026-10-13 — Pregătire v1.6.2: Gemini mai robust și oprirea cererilor AI cu Escape

Problema 6 din auditul din 13 octombrie. `GeminiConnection` folosea `maxOutputTokens = 2048`, din care modelele Gemini recente consumă și pentru gândire. Nu citea `finishReason`, deci un răspuns gol din cauza limitei era raportat ca „filtrat de regulile de siguranță”. Lista modelelor se cerea înaintea fiecărei întrebări, iar cererea nu putea fi anulată.

Corecția este integrată local. Conexiunea folosește un client comun, injectabil în teste, și limita 8.192. Modelul ales este păstrat pe sesiune, pentru aceeași cheie (doar amprenta SHA-256 a cheii), și este ales din nou o dată la 404. `ReadResponseText` explică `MAX_TOKENS` (textul rămâne, cu notă), filtrele de siguranță (cu motivul) și `RECITATION`; părțile de gândire nu ajung în răspuns; cheia este ascunsă din erori. `AiProviderService` transmite anularea tuturor furnizorilor. În fereastra principală, Escape oprește cererea AI în curs; o a doua cerere simultană este refuzată cu anunț. Cititorul Orizont și întrebările de continuare din fereastra de răspuns nu au încă oprire cu Escape. Zece mesaje noi sunt traduse în cele opt limbi. AiProviderSmoke: 76. LocalizationSmoke: 1.447/1.318. Quick a trecut, iar executabilul autonom de test a fost refăcut. Rămâne proba reală cu cheia utilizatorului și verificarea Escape cu JAWS 2026. Nu s-a creat distribuție.

## 2026-10-13 — Pregătire v1.6.2: volum eSpeak NG mai mare

La cererea utilizatorului (vocea eSpeak este prea încetă), setarea „Volum” (0–100) este mapată acum pe întreaga gamă eSpeak NG (0–200), prin `EspeakVolume.FromSetting`. Măsurătoare pe vocea română, pentru aceeași frază: la eSpeak 100 (maximul anterior), vârful este de 91% și RMS 2.923; la eSpeak 200 (noul maxim), RMS este 5.491, adică circa ×1,9 (+5,5 dB), cu 0,10% eșantioane peste 32.000 (limitare internă eSpeak, fără tăiere dură). SAPI5 și Gemini nu sunt afectate. CoreSmoke: 222. Quick a trecut, iar executabilul autonom de test a fost refăcut. Rămâne confirmarea auditivă a utilizatorului. Nu s-a creat distribuție.

## 2026-10-13 — Pregătire v1.6.2: eSpeak NG din foldere cu diacritice

Problema 7 din auditul din 13 octombrie a fost confirmată experimental. Copiat în trei foldere, testul eSpeak a trecut în folderul ASCII. În folderul cu „î” a eșuat, pentru că eSpeak raportează `Illegal byte sequence` la citirea `phontab`. În folderul cu „ș ț” procesul s-a oprit cu eroarea de acces 0xC0000005. Instalatorul pune aplicația sub `%LOCALAPPDATA%\Programs`, deci un nume de utilizator Windows cu diacritice ajunge în cale.

Corecția este integrată local: `NativePath.ForAnsiNativeApi` transmite neschimbate căile ASCII, folosește altfel numele scurt Windows (8.3) dacă este ASCII, iar în caz contrar motorul este raportat indisponibil, fără apel nativ și fără oprirea aplicației. EspeakSmoke folosește aceeași funcție și trece acum în toate cele trei foldere. CoreSmoke: 220. Quick a trecut, iar executabilul autonom de test a fost refăcut. Limitare: pe volumele cu numele 8.3 dezactivate, eSpeak rămâne indisponibil într-o cale cu diacritice, dar aplicația nu se mai oprește. Nu s-a creat distribuție.

## 2026-10-13 — Pregătire v1.6.2: localizarea poziției și a folderului implicit; cod mort eliminat

Problema 4 din auditul din 13 octombrie a fost reclasificată: funcția `FindRemoteForPendingDeletion`, cu potrivire parțială după nume, nu era apelată nicăieri. Dezabonarea reală caută numai după ID și adresă exactă. La cererea utilizatorului, funcția nefolosită a fost ștearsă, ca să nu fie reutilizată cu riscul ei.

Problema 5 este corectată local. Poziția din listă trece prin resurse („3 of 50” în engleză). Folderul implicit păstrează cheia internă „Neorganizate”, dar este afișat tradus în listă, filtru, dialogul de feed și mesajul de feed duplicat; filtrul este sortat după numele afișat. Exportul OPML pune feedurile neorganizate la rădăcină (`OpmlExport`), iar importul existent le readuce în „Neorganizate”. Pe parcurs s-a găsit și corectat valoarea trunchiată a resursei „Toate folderele” („A” în en/de/pt, „T” în es/fr). CoreSmoke: 217 verificări (15 noi). LocalizationSmoke: 1.437 resurse și 1.310 șiruri. Quick a trecut, iar executabilul autonom de test a fost refăcut. Rămâne proba practică cu JAWS 2026 în interfața engleză. Nu s-a creat distribuție.

## 2026-10-13 — Pregătire v1.6.2: curățarea textului nu mai șterge cuvinte din articole

Problema 3 din auditul din 13 octombrie: `RssReader.ExtractReadableText` elimina etichetele de reclamă și comentarii oriunde apăreau în text (de exemplu „publicidad”, „commento”, „Kommentar”) și tăia articolul până la final la expresii precum „Articole înrudite”, „Comentariile cititorilor” sau „o campanie editorială” aflate în frază. Curățarea afectează Cititorul Orizont și sursa trimisă la DeepL/Google Translate.

Corecția este integrată local. Etichetele se elimină numai când stau singure pe linie; marcajele de reclamă scrise integral cu majuscule se elimină și în interiorul rândului. Tăierile de final pornesc numai de la un titlu de secțiune aflat singur pe linie, inclusiv antetul GSMArena „Total reader comments: N”. Titlurile HTML încep pe linie nouă. Testele de curățare lipseau din CoreSmoke: au fost adăugate 33 de verificări, care acoperă cazurile istorice GSMArena și etichetele în cele opt limbi, plus fraze obișnuite care trebuie păstrate. Pe codul vechi, toate cele 10 fraze obișnuite și cazul „Postați comentariul dvs.” eșuau. CoreSmoke: 202. Comparația vechi/nou pe 12 pagini reale (GSMArena, HotNews, El País, Der Spiegel) arată texte identice, cu o singură excepție: la El País rămâne întreg butonul „Ir a los comentarios”, în locul fragmentului „Ir a los”. Quick a trecut, iar executabilul autonom de test a fost refăcut. Rămâne verificarea practică în Cititor Orizont. Nu s-a creat distribuție.

## 2026-10-13 — Pregătire v1.6.2: convergența stărilor NewsBlur nu mai este conflict

Problema 2 din auditul din 13 octombrie: când un articol era marcat citit (sau favorit, sau cu aceleași etichete) și în Orizont, și în NewsBlur, sincronizarea raporta conflict și nu actualiza bazele de comparație. Conflictul se repeta la fiecare sincronizare, iar o schimbare ulterioară de pe alt dispozitiv putea fi anulată; de exemplu, „necitit” pe telefon era transformat înapoi în „citit”. Testul CoreSmoke existent consfințea acest comportament.

Corecția este integrată local: `NewsBlurReadStatePolicy` întoarce `AlreadyAligned` pentru valori egale, iar decizia pe articol este mutată, cu aceeași logică, în `NewsBlurArticleStateReconciler`, unde este testată și pentru favorite și etichete. Conflictele reale (valori diferite) rămân neschimbate. CoreSmoke are 169 de verificări; testele noi eșuează pe comportamentul vechi și trec pe cel nou. Quick a trecut, iar executabilul autonom de test a fost refăcut. Aplicația nu a fost pornită după această modificare, pentru a nu declanșa o sincronizare reală fără utilizator. Rămâne proba practică: un articol citit pe ambele părți, apoi necitit pe telefon. Nu s-a creat distribuție.

## 2026-10-13 — Pregătire v1.6.2: articolele ieșite din fluxul RSS rămân local

Un audit al sursei (raportul `Audit Orizont RSS 2026-10-13.md`, păstrat în afara proiectului, în `Documents\Claude`) a arătat că actualizarea prin RSS înlocuia lista articolelor unui feed cu fereastra curentă a fluxului. Articolele ieșite din flux erau șterse, inclusiv favoritele, „Mai târziu”, etichetele și notițele AI; erau protejate doar articolele NewsBlur și, cu regula de păstrare activă, favoritele mai vechi decât limita.

Corecția este integrată local, ca pregătire pentru v1.6.2: îmbinarea este mutată în `ArticleRefreshMerge`, iar articolele ieșite din flux rămân. Ștergerea după vechime rămâne exclusiv a regulii de păstrare. CoreSmoke are 12 verificări noi (157 în total), care eșuează pe comportamentul vechi și trec pe cel nou. Quick a trecut integral. Executabilul autonom de test a fost refăcut în locația standard. Verificarea practică cu JAWS 2026 și observarea pe câteva zile a unui feed fără NewsBlur rămân de făcut. Nu s-a creat distribuție, tag sau release; v1.6.1 rămâne versiunea publică.

## 2026-10-09 — Confirmare practică a actualizării 1.6.0 → 1.6.1

Utilizatorul confirmă că actualizarea instalării existente de la 1.6.0 la 1.6.1 funcționează bine. Aceasta este o verificare practică a traseului real de upgrade. Nu dovedește instalarea prin WinGet și nu schimbă starea PR-ului WinGet, care necesită validarea și examinarea Microsoft.

**Direcția versiunii următoare:** la decizia utilizatorului, toate modificările și îmbunătățirile noi se vor trata ca pregătire pentru v1.6.2. v1.6.1 rămâne versiunea publică de referință; nu se creează distribuție, tag sau release v1.6.2 fără cerere expresă. Follow-up-urile strict legate de publicarea 1.6.1 rămân separate și etichetate ca atare.

## 2026-10-08 — Publicarea GitHub v1.6.1

Release-ul public [v1.6.1](https://github.com/grifnas/OrizontRSS/releases/tag/v1.6.1) este publicat. Utilizatorul a apăsat „Publish release”; după aceea au fost atașate și verificate toate cele șase fișiere pregătite: `OrizontSetup-1.6.1.exe`, `Orizont-RSS-1.6.1-win-x64.zip`, `Orizont-RSS-1.6.1-source.zip` și sidecar-urile SHA-256. Pagina GitHub afișează opt elemente în total, incluzând cele două arhive automate ale sursei. Tagul și ramura `main` indică commitul `161eeff6db6d931130bf79ae6ca3f5e09ea7636b`; hash-urile și dimensiunile pachetelor sunt în `docs/RELEASE-STATUS.json` și `PUBLICATION.md`.

Cele opt pagini publice și documentele de stare sunt actualizate local pentru 1.6.1; până la push și publicarea GitHub Pages, pagina live poate afișa încă 1.6.0. PR-ul WinGet existent `microsoft/winget-pkgs#431971` trebuie actualizat la 1.6.1, fără duplicare. A02, A09, A07 și A11 rămân deschise; auditul online NuGet rămâne neverificat (`NU1900`).

Verificările post-publicare au trecut: consistența release-ului, paginile în opt limbi, codarea textelor, `CoreSmoke` 145/145 și structura executabilului autonom. Buildul local de test este în `bin/Release/net8.0-windows10.0.17763.0/Orizont.exe`, FileVersion 1.6.1.0, SHA-256 `94E91D2FDDEE19056D1915AACD2E51D9970C960AD710F41CB43A2B2D3ADB72DB`; nu este pachetul public. `winget validate` nu a putut fi relansat în mediul curent deoarece `winget.exe` nu a putut porni.

## 2026-10-08 — Pregătirea locală a distribuțiilor 1.6.1 (starea anterioară publicării)

Pachetele candidate sunt generate în `bin/Release/` și verificate: `Orizont-RSS-1.6.1-win-x64.zip` (portable), `OrizontSetup-1.6.1.exe` (installer autonom offline) și `Orizont-RSS-1.6.1-source.zip`, fiecare cu sidecar SHA-256. Folderul payload a trecut `verify-distribution.ps1`: versiunea 1.6.1.0/1.6.1, runtime .NET 8.0.31 inclus, toate cele opt limbi și 444 fișiere eSpeak NG; pachetul portabil are 92.550.743 bytes, installerul 254.266.392 bytes, iar arhiva sursă regenerată după includerea manifestelor WinGet conține 755 intrări. Hash-urile portabil și installer sunt consemnate în `PUBLICATION.md`; hash-ul arhivei sursă este în sidecar-ul aferent.

`verify-source.ps1 -Mode Full -NoRestore` a trecut: CoreSmoke 145, WorkflowSmoke 157, RulesSmoke 42, ShortcutsSmoke 95, OpenAiSmoke 47, LocalizationSmoke 1.435 resurse/1.308 șiruri în opt limbi, EspeakSmoke 132 voci/104 variante, ScaleSmoke 20 verificări/50.000 articole și validatorii stricți. Încercarea `verify-all.ps1` cu restore online s-a oprit înaintea testelor la NU1801/NU1101, deoarece sursa NuGet nu era accesibilă; după restore explicit pentru win-x64 cu sursele inaccesibile ignorate, Full fără restore a trecut, iar `verify-distribution.ps1` și controlul separat al arhivelor/hash-urilor au trecut. NU1900 împiedică auditul online al vulnerabilităților NuGet; nu se declară acel audit trecut. Executabilul standard de test a fost refăcut autonom, FileVersion 1.6.1.0, cu SHA-256 `94E91D2FDDEE19056D1915AACD2E51D9970C960AD710F41CB43A2B2D3ADB72DB`. A02, A09, A07 și A11 rămân deschise, conform deciziei de a le transfera ciclului următor. La data acestei înregistrări, ultimul release public era v1.6.0; publicarea 1.6.1 este consemnată în secțiunea de mai sus.

## 2026-10-08 — Commituri locale de pregătire (înainte de push)

Schimbările candidatului și curățarea istoriei locale înainte de 1.6.0 sunt în commitul `3a176e9` (`Prepare Orizont RSS 1.6.1 candidate`). Monitorul de descărcări GitHub a fost păstrat separat în `40243b6` (`Add GitHub release downloads monitor`), nu amestecat cu aplicația. Ambele sunt commituri locale pe main, fără push. Nu s-a creat tag, distribuție sau release; ultima versiune publică rămâne v1.6.0.

## 2026-10-08 — Validare completă a sursei 1.6.1

Runnerul Full a trecut pe sursa curentă: build aplicație/installer; CoreSmoke 145, WorkflowSmoke 157, RulesSmoke 42, ShortcutsSmoke 95, OpenAiSmoke 47, LocalizationSmoke 1.435 resurse/1.308 șiruri în opt limbi, eSpeak NG 132 voci/104 variante și ScaleSmoke 20 verificări/50.000 articole sintetice. Validatorii stricți de localizare, ghiduri, codare, pagini, consistență de release și runner au trecut. A11 rămâne acceptat doar sintetic: nu s-a afișat fereastra și nu s-a făcut probă JAWS.

Buildul Full a înlocuit executabilul local autonom; restore pentru win-x64 și dotnet publish l-au refăcut la locația permanentă. Verificat: FileVersion 1.6.1.0, ProductVersion 1.6.1, .NET și WindowsDesktop 8.0.31 incluse, SHA-256 `94E91D2FDDEE19056D1915AACD2E51D9970C960AD710F41CB43A2B2D3ADB72DB`. `NU1900` a împiedicat accesul la indexul online NuGet; nu este audit de securitate. Nicio distribuție nu a fost creată.

## 2026-10-08 — Domeniul candidatului local v1.6.1

Domeniul candidatului a fost organizat în notele de versiune de lucru și rezumat în CHANGELOG. El acoperă furnizorii AI, scurtăturile configurabile și accesibilitatea, Cititorul și traducerile, salvarea/partajarea cu proveniență, autoetichetarea, NewsBlur și testele/documentația. Alertele după cuvinte-cheie sunt excluse din sursa de lucru. Această etapă definește domeniul; nu transformă notele în note finale și nu declară acceptate funcțiile.

Utilizatorul a ales să transfere probele practice restante în ciclul versiunii următoare. A02, A09, A07 și A11 rămân deschise și neverificate, nu sunt marcate ca acceptate, iar totalul rămâne 8/12. Această amânare nu blochează pregătirea 1.6.1; eventualele probleme descoperite ulterior vor fi triatate pentru versiunea următoare. Versiunea publică rămâne v1.6.0. În această etapă documentară nu s-au creat pachete, installer, arhive sau release; commiturile locale ulterioare sunt consemnate în înregistrarea separată de mai sus. Nu a fost necesară compilarea pentru modificările exclusiv documentare.

## 2026-10-07 — Pregătirea candidatului local v1.6.1

Ultimul release public rămâne **v1.6.0**. Metadatele sursei sunt pregătite pentru candidatul local `1.6.1`, afișat în aplicație drept „Orizont RSS 1.6.1”; aceasta este o versiune de test, nu un release. Notele candidate sunt în `RELEASE-NOTES-1.6.1.md`. Nu s-au creat distribuție, installer, arhivă sau release GitHub. Verificările practice care mai lipsesc rămân listate în [ACCEPTANCE-STATUS.md](ACCEPTANCE-STATUS.md); pregătirea versiunii nu le marchează automat ca închise.

Paginile publice și manifestele păstrează v1.6.0 până la o autorizare separată de distribuire/publicare. Înaintea acelei etape trebuie revizuite notele finale și verificate toate cele opt limbi.

Validarea de pregătire a trecut: `verify-source.ps1 -Mode Quick -NoRestore` (CoreSmoke 145, WorkflowSmoke 157, RulesSmoke 42, ShortcutsSmoke 95, OpenAiSmoke 47, LocalizationSmoke 1.435 resurse/1.308 șiruri, EspeakSmoke 132 voci/104 variante), validatorii Quick, verificarea paginilor în 8 limbi și cea structurală a executabilului local. Buildul de test din locația standard este autonom, cu .NET/WindowsDesktop 8.0.31 incluse. `NU1900` indică lipsa accesului la indexul online de audit NuGet în această rulare, nu confirmă un audit de securitate. Punctele practice deschise din registrul de acceptare rămân deschise.

## 2026-10-06 — Ajustarea tastei Application în Cititor Orizont

Inițial, JAWS 2026 anunța numele și instrucțiunile câmpului „Articol în modul cititor” la `Application`, fără a deschide meniul; `Shift+F10` deschidea meniul. Instrumentarea temporară a fost eliminată. În modul Text, tasta Application este lăsată mecanismului nativ WPF al meniului contextual; `Shift+F10` rămâne explicit gestionată, iar traseul WebReader nu se schimbă. **Confirmare JAWS 2026 după build:** utilizatorul a verificat că meniul se deschide acum cu `Application`.

`WorkflowSmoke` 157/157; compilarea autonomă locală a reușit în locația standard, cu .NET/Windows Desktop 8.0.31 incluse. `git diff --check` nu a raportat erori de whitespace; avertismentele LF/CRLF existente rămân. `NU1900` înseamnă că indexul online de audit NuGet nu a fost accesibil în această rulare. Confirmarea JAWS acoperă meniul în modul Text; WebReader și ferestrele rezultat Google/DeepL rămân de verificat separat. Nu s-a creat distribuție; versiunea publică rămâne v1.6.0.

## 2026-10-04 — Meniuri contextuale în traduceri

Modificare locală, nepublicată: rezultatul Google Translate în text read-only are acum un meniu contextual cu copierea selecției, articolului complet cu footer de proveniență, adresei sursei și distribuire prin e-mail/WhatsApp. Butoanele existente rămân disponibile. În DeepL, meniul existent a fost păstrat; ambele câmpuri text folosesc aceeași regulă de tratare pentru Application și Shift+F10, iar instrucțiunea este localizată în cele opt limbi. Copierea din meniul Google anunță rezultatul în bara de stare.

Verificări automate: WorkflowSmoke 156/156; LocalizationSmoke 1.435 resurse și 1.308 șiruri UI, opt limbi; codare fără mojibake; `git diff --check` fără erori de whitespace, cu avertismentele LF/CRLF deja cunoscute. Executabilul local autonom a fost recompilat în locația standard `bin/Release/net8.0-windows10.0.17763.0/Orizont.exe`. Este necesară confirmarea practică JAWS 2026 pentru ambele taste în ambele rezultate, focalizarea meniului și acțiunile lui. Versiunea publică rămâne v1.6.0; nu s-a creat distribuție.

## 2026-10-04 — Uniformizarea barelor de stare

Modificare locală, nepublicată: în Cititor Orizont, mesajele DeepL și celelalte actualizări dinamice folosesc acum mecanismul comun de anunțare UI Automation, precum Google Translate și bara principală. Toate barele vizibile din aplicație au fost aliniate ca regiuni live polite și nu pot prelua focusul de tastatură. `WorkflowSmoke` a trecut 153/153; publicarea locală autonomă a reușit în locația permanentă `bin/Release/net8.0-windows10.0.17763.0/Orizont.exe`. JAWS 2026 nu a fost verificat după schimbare; trebuie confirmate anunțurile DeepL și păstrarea focusului în articol. Versiunea publică rămâne v1.6.0; nu s-a creat distribuție.

Starea scurtă și probele pentru fiecare dintre cele 12 puncte sunt în [ACCEPTANCE-STATUS.md](ACCEPTANCE-STATUS.md). [ROADMAP.md](ROADMAP.md) păstrează ordinea și criteriile; [WORKLOG.md](../WORKLOG.md) păstrează cronologia intervențiilor. Notele datate de mai jos nu înlocuiesc registrul curent.

## 2026-10-03 — Închidere sigură în timpul sincronizării

Modificare locală, încă nepublicată: la închiderea aplicației în timpul actualizării RSS sau a sincronizărilor NewsBlur apare un dialog cu alegerea de a continua lucrul ori de a opri operațiile anulabile și aștepta salvarea locală înainte de închidere. „Continuă” este opțiunea implicită, iar Escape o păstrează; în sincronizările NewsBlur dialogul avertizează că acțiunile deja acceptate de server nu pot fi anulate. Implementarea și explicația sunt localizate în toate cele opt limbi.

Verificări automate locale: CoreSmoke 145, WorkflowSmoke 150/150, LocalizationSmoke 1.434 resurse/1.307 șiruri UI, localizare completă în opt limbi, codare fără mojibake; buildul autonom a inclus .NET și Windows Desktop 8.0.31. NU1900 a fost avertisment neblocant privind indisponibilitatea indexului online de audit NuGet. Utilizatorul a confirmat practic la 3 octombrie 2026 că scenariul testat cu JAWS 2026 funcționează conform așteptărilor. Nu s-au rulat sincronizări reale. Executabilul de test este în locația standard `bin\Release\net8.0-windows10.0.17763.0\Orizont.exe`. Nu s-a creat distribuție nouă; versiunea publică rămâne v1.6.0.

## Bază de release — 1 octombrie 2026

Ultima versiune publicată este **v1.6.0** (19 septembrie 2026); registrul canonic este [RELEASE-STATUS.json](RELEASE-STATUS.json). Ramura main și executabilul local standard includ lucru ulterior, încă nepublicat. FileVersion 1.6.0.0 al executabilului local este metadată și nu dovedește că acel fișier este identic cu binarul public. Nu s-a creat distribuție nouă. Afirmațiile mai vechi din cronologia de mai jos descriu starea de la data notată, nu starea actuală.

Punct de revenire local curent: `checkpoint-local-2026-10-01-a12`; eticheta anterioară `checkpoint-local-2026-09-30` și inventarul din `RECOVERY-2026-09-30.md` rămân disponibile. Verificările practice restante nu sunt închise.

## A12 — centralizarea rezultatelor și acceptărilor, 1 octombrie 2026

Închisă etapa de documentare A12. Utilizatorul a confirmat retrospectiv că testele cu traduceri și texte lungi au fost repetate de-a lungul lucrului la proiect; A08 este astfel acceptat funcțional, fără a cere repetarea lor. Nu s-a afirmat o nouă probă în această sesiune și nu s-a atribuit mesajului cititor de ecran ori combinație precisă de scenarii. E9 rămâne o rețetă de regresie pentru viitor.

Starea consolidată: **8/12 puncte închise local** (A10, A01, A03, A05, A04, A06, A08, A12); rămân **A02, A09, A07 și A11**. Ele păstrează criterii explicite pentru probele care chiar lipsesc: JAWS/NewsBlur și al doilea calculator; cereri Google Translate simultane; interfață în engleză și revizie lingvistică; reacția ferestrei afișate, focalizarea și navigarea JAWS. A12 închis nu este o certificare a întregului audit sau a release-ului.

Pentru rezultate automate, separăm rulările: Full a trecut într-un worktree separat pe baza consemnată în registru; ulterior, Quick pe sursa principală a trecut cu CoreSmoke 140, iar după adăugarea celor cinci teste A08, CoreSmoke singur a trecut **145/145**. Full nu a fost reluat după ultimele schimbări. Nu s-a refăcut aplicația pentru modificări exclusiv de test/documentare, nu s-a făcut distribuție și executabilul autonom a rămas neatins. Normalizarea `.gitattributes` rămâne notată separat, necesară și fără termen.

## Istoric — A08 înaintea acceptării retrospective, 1 octombrie 2026

CoreSmoke include acum 145 verificări. Cinci verificări noi acoperă encoding/decoding pentru linkuri e-mail și WhatsApp cu diacritice, caractere rezervate URI și rânduri normalizate, plus respectarea limitelor pentru articole lungi fără pierderea footerului care conține Orizont RSS, furnizorul/limba traducerii și sursa. CoreSmoke a trecut 145/145. Aceste teste nu lansează aplicațiile externe și nu înlocuiesc testul manual cu JAWS; A08 rămâne deschis pentru Text/WebReader, răspuns AI, e-mail/WhatsApp și utilizarea efectivă a unui text trunchiat.

Aceasta este înregistrarea de dinaintea centralizării A12 de mai sus; confirmarea retrospectivă ulterioară a utilizatorului a închis A08 la nivel funcțional.

## A02 — protecția aliasurilor NewsBlur integrată în sursa principală, 1 octombrie 2026

Implementarea validată mai întâi în copia izolată este acum promovată în sursele principale și compilată în buildul local de test. Înainte de mutații, oglindirea se oprește dacă există o pereche unică local-only/NewsBlur-only cu nume normalizat egal și URL diferit. La `add_url`, Orizont verifică indexul înainte și după POST și asociază local feedul doar când vede URL-ul solicitat. Un feed neașteptat poate fi eliminat automat numai dacă ID-ul a apărut după POST și numele normalizat îl identifică fără ambiguitate; apoi lipsa lui trebuie confirmată atât din index, cât și din OPML. În rest, operația eșuează în siguranță fără ștergere.

Pe sursa principală, `verify-source.ps1 -Mode Quick` a trecut: Release build 0 erori; CoreSmoke 140, WorkflowSmoke 148, RulesSmoke 42, ShortcutsSmoke 95, AiProviderSmoke 47; LocalizationSmoke 1.425 resurse/1.300 șiruri în opt limbi; eSpeak și validatorii Quick trecuți. NU1900 este avertismentul de acces la indexul online de vulnerabilități NuGet. Nu s-a lansat aplicația, nu s-a folosit profilul personal sau contul NewsBlur live și nu s-a verificat cu JAWS. A02 rămâne deschis pentru acceptarea practică JAWS/NewsBlur și proba pe al doilea calculator; nu s-a creat distribuție.

## A02 — normalizarea structurii NewsBlur, 1 octombrie 2026

În profilul NewsBlur, fluxul actual Descopera a fost abonat ca `https://www.descopera.ro/feed` (ID 533980) în folderul `diverse`. Profilul local a fost aliniat la același URL și ID; GUID-ul feedului activ și cele 10 articole au fost păstrate, iar vechea intrare FeedBurner fără articole și istoric de automatizare a fost eliminată. Asocierea locală este marcată pentru trimiterea metadatelor locale la următoarea oglindire.

Adresa Adevărul `https://adevarul.ro/rss/index` era listată în OPML în `Actualitate` și `ziare si reviste`. A fost eliminată numai plasarea din `ziare si reviste`; feedul cu ID 142667 rămâne în `Actualitate`. Snapshotul final are 56 URL-uri în index și 56 în OPML, fără URL duplicat și cu seturi identice.

Mediafax Economic actual (`http://www.mediafax.ro/rss/economic/`) răspunde valid la HTTP și HTTPS, însă NewsBlur nu îl poate asocia stabil. După eliminarea ID-ului vechi, o singură reîncercare controlată `/reader/add_url` a returnat `result=ok`, dar fără ID, iar indexul/OPML-ul au arătat că NewsBlur reatașase din nou numai FeedBurner ID 1899064. L-am dezabonat imediat din nou și am verificat absența sa finală. Intrarea locală veche GUID `fd924734-4597-4cfe-a4ea-f1f2ce194775` rămâne eliminată. Snapshoturile celor 6 articole istorice (toate citite, fără favorite/etichete) și feedurilor anterioare sunt păstrate în `%TEMP%\OrizontRSS-NewsBlur-A02-bfa9e650b3004cf999f92e60bc1ca650`. Fluxul actual GUID `872b5a42-bc35-4e86-9a3f-8db18486618a` a rămas local, cu toate cele 10 articole. Starea finală: 56 feeduri locale și 674 articole; 55 feeduri în index și OPML NewsBlur, aceleași 55 URL-uri; Mediafax actual singurul local-only, zero remote-only. Citirea codului arată că oglindirea consideră succes un răspuns 2xx la add_url fără să reverifice URL-ul efectiv adăugat; manual sync-ul poate deci reîncerca aliasul. În profilul curent, sincronizarea structurală la pornire și sincronizarea periodică sunt dezactivate. Este necesară o protecție locală testată izolat înainte de a considera A02 închis; rămâne și testul pe al doilea calculator. Verificarea a fost prin API și fișiere, fără JAWS, rulare de aplicație, build sau distribuție nouă.

## A03 — instanța unică confirmată practic, 1 octombrie 2026

La momentul probei A03, înaintea acceptării retrospective a A08 și închiderii documentare A12, erau consemnate **6/12 puncte închise local**: A10, A01, A03, A05, A04 și A06. Cu JAWS 2026 pornit, a fost lansată de două ori exact copia autonomă locală `bin/Release/net8.0-windows10.0.17763.0/Orizont.exe`. A doua lansare a afișat dialogul în engleză „Orizont RSS is already open”, cu buton OK; utilizatorul a confirmat anunțul JAWS. După închiderea dialogului, a rămas un singur proces Orizont și utilizatorul a confirmat că poate naviga normal prin articole în prima fereastră. Prima instanță a fost apoi închisă normal; procesul s-a terminat, iar aceeași copie a pornit din nou cu listele de feeduri și articole prezente. Testul practic completează verificările sintetice ale mutexului. Nu s-a comparat fiecare fișier al profilului înainte și după probă; nu se extinde confirmarea la NVDA.

Prima încercare de lansare prin calea simplă a fost redirecționată de instrument spre copia instalată din LocalAppData. Calea procesului a fost verificată; acea copie a fost închisă normal după actualizarea de pornire și nu a fost inclusă în rezultatul A03. Testul valid a folosit identificatorul explicit `process:<calea copiei locale>`.

## A02 — sincronizarea citit/necitit și timerul NewsBlur — 1 octombrie 2026

Auditul codului a găsit inversarea la trimiterea citit/necitit: ramura local-changed alegea comanda după starea NewsBlur existentă, nu după noua stare locală. S-a introdus `NewsBlurReadStatePolicy`, iar `MainWindow.xaml.cs` trimite acum citit când localul a devenit citit și necitit când localul a devenit necitit; conflictele simultane rămân neschimbate. CoreSmoke a fost extins la 132/132 pentru cele două direcții, aplicarea remote, conflict și no-op; WorkflowSmoke a trecut 148/148. Buildul Release autonom și `verify-distribution.ps1` au trecut în locația standard. Nu s-a creat distribuție sau instalator nou.

Pe contul NewsBlur autorizat, un articol real a fost marcat local citit și apoi necitit. După fiecare sincronizare manuală, interogarea API independentă a confirmat remote `read_status=1`, apoi `read_status=0`; local a rămas necitit. Testul periodic a folosit temporar minimul permis, 15 minute, și s-a declanșat automat la 15:35:51, la 4 secunde după interval. Oglindirea a trimis 2 feeduri, cu 0 erori; verificarea articolelor a acoperit 58 feeduri, cu 7 feeduri trecute prin RSS (7 reușite, 0 erori), 15 articole importate din NewsBlur și 16 articole noi RSS. Nu s-a șters nimic din NewsBlur; 305 articole expirate au fost ignorate local. Setările au fost readuse la automat oprit și 30 de minute, cu bifele de pornire inițiale păstrate; căutarea temporară a fost golită și filtrul inițial „De citit mai târziu” refăcut.

Probă live NewsBlur→Orizont, 1 octombrie 2026: un articol recent cu starea inițială necitit concordantă local/remote a fost schimbat temporar în citit în NewsBlur. Sincronizarea articolelor/stărilor la pornirea Orizont a persistat local `IsRead=true` și reperele NewsBlur corespunzătoare. Oglindirea structurală, bifa de actualizare RSS independentă la pornire, auto-sync și curățarea automată au fost oprite temporar; aplicația poate încerca în continuare RSS ca fallback pentru feedurile cu erori, iar accesarea fallback-ului nu a fost măsurată. După probă, articolul remote a fost readus la necitit, Orizont a fost închis, iar `feeds.json` și `settings.json` au fost restaurate byte-cu-byte și confirmate prin SHA-256; copiile temporare au fost eliminate. Această probă confirmă aplicarea tehnică remote→local pe profilul curent, nu anunțurile JAWS și nici propagarea între două calculatoare. Intervenția structurală ulterioară este consemnată în secțiunea A02 de mai sus; Mediafax Economic rămâne singurul feed local-only, iar testul pe al doilea PC este încă deschis. Efectul anterior al retenției din testul periodic este consemnat separat mai sus.

Diagnostic structural read-only NewsBlur, 1 octombrie 2026: profilul local are 58 de feeduri eligibile; indexul NewsBlur are 56, iar OPML are 57 de outline-uri, dar 56 de adrese unice. Cele 56 de ID-uri NewsBlur locale existente corespund unui feed remote și adresei lui; nu există abonamente remote suplimentare. Cele două lipsuri locale sunt Descopera și Mediafax: fiecare are `NewsBlurFeedId` gol și sincronizarea metadatelor în așteptare, iar local RSS a raportat actualizare reușită fără erori. În cont există deja un feed FeedBurner asociat pentru fiecare marcă, cu URL diferit; aceasta indică o posibilă echivalență/canonicalizare, nu dovedește identitatea conținutului. Codul numără apelul `add_url` drept trimis după HTTP 2xx și nu verifică apariția într-un snapshot ulterior; contorul de succes poate deci preceda confirmarea abonării. Răspunsul istoric exact al serverului nu a fost păstrat. Separat, același URL Adevărul apare în două foldere OPML (`Actualitate` și `ziare si reviste`) și o singură dată în indexul flat; parserul Orizont deduplică URL-ul, deci calea de folder este ambiguă. Au fost folosite exclusiv cereri GET și citiri locale; nu s-au modificat abonamente, setări sau articole.

## Build local de test — 30 septembrie 2026

După curățarea din 30 septembrie, unica copie locală de lucru este cea autonomă Windows x64 din `bin/Release/net8.0-windows10.0.17763.0/Orizont.exe` (FileVersion 1.6.0.0). A fost mutată integral din folderul experimental; toate cele 948 de fișiere, total 221.660.870 bytes, au fost verificate SHA-256 înainte și după mutare. Numărul anterior de 259 fișiere omitea subfolderele. Runtimeconfig include .NET și Windows Desktop 8.0.31. Cauza exactă a vechiului dialog runtime nu este stabilită. NU1900 rămâne limita auditului online de vulnerabilități.

Pornire verificată la 30 septembrie: executabilul din locația permanentă deschide fereastra Orizont RSS 1.6.0, afișează feeduri/articole și statusul sincronizării. Calea procesului a fost verificată; hostfxr.dll, hostpolicy.dll și coreclr.dll sunt încărcate din același folder local. Nu a apărut cererea de instalare .NET, iar procesul raportează Responding=True. S-a folosit profilul existent, cu sincronizarea automată autorizată. Instrumentul de control Windows a blocat repetat comenzile după detectarea intervenției utilizatorului; Ctrl+2 nu are confirmare de schimbare a focusului în observația disponibilă. Navigarea, meniurile și JAWS nu sunt declarate validate. A11 rămâne deschis.

NuGet: accesul la index a eșuat din nou la negocierea TLS, cu `Win32Exception: No credentials are available in the security package`. Aceasta este limita observată a mediului de verificare; nu stabilește cauza completă și nu dovedește prezența sau absența vulnerabilităților. Nu s-au ocolit verificările certificatului.

## Diagnostic NuGet/TLS — 1 octombrie 2026

În terminalul izolat, chiar și `curl.exe` către NuGet, GitHub și Microsoft eșuează înaintea cererii HTTP cu `SEC_E_NO_CREDENTIALS`. Aceeași cerere către `https://api.nuget.org/v3/index.json`, executată în afara izolării și fără dezactivarea verificării certificatului, a primit HTTP 200 și verificare SSL reușită. Prin urmare, eroarea observată aici aparține izolării mediului de comandă, nu este dovadă că Windows sau nuget.org necesită o reconfigurare TLS.

În afara izolării, `dotnet restore CititorRSS.Jaws.csproj --force-evaluate -p:NuGetAudit=true` a reușit fără NU1900; `dotnet list CititorRSS.Jaws.csproj package --vulnerable --include-transitive` a folosit sursa `https://api.nuget.org/v3/index.json` și a raportat că aplicația nu are pachete cu vulnerabilități cunoscute în sursele curente. Acest audit punctual este distinct de Full-ul anterior, efectuat în izolare cu auditul dezactivat. Nu s-au schimbat sursa, setările TLS/Windows sau executabilul autonom; pachetele trebuie reverificate periodic.

## Punctul 12/A12 — 1 octombrie 2026

[Registrul scurt de acceptare](ACCEPTANCE-STATUS.md) indică separat implementarea, testele automate, confirmările practice și lipsurile pentru fiecare dintre cele 12 puncte. Ghidurile în opt limbi au fost actualizate factual pentru AI, traducere, modurile Cititorului Orizont, export și backup; validatorul structural trece, dar naturalețea tuturor traducerilor nu a fost certificată de vorbitori nativi. Raportul tehnic de eroare poate include detalii din excepție, deci trebuie verificat înainte de partajare. Nu s-au schimbat codul aplicației, profilul, executabilul autonom sau distribuția publică. Runnerul Full nu a fost rerulat deoarece implicit ar suprascrie copia autonomă din locația standard; punctul 12 rămâne deschis până la verificarea completă pe un traseu sigur și acceptările practice restante.

Ulterior, verificarea `tools/verify-source.ps1 -Mode Full` a trecut într-un worktree Git detașat de la commitul `a870078`, cu `NuGetAudit=false` numai din cauza blocajului TLS al indexului de vulnerabilități. Aplicația și proiectul instalatorului au compilat cu 0 avertismente și 0 erori; au trecut CoreSmoke 127, WorkflowSmoke 148, RulesSmoke 42, ShortcutsSmoke 95, AiProviderSmoke 47, LocalizationSmoke 1.419 resurse/1.294 șiruri în opt limbi, eSpeak 132 voci/104 variante, ScaleSmoke 20/50.000 de articole sintetice și validatorii de localizare, ghiduri, codare, pagini și runner. Lista WPF a fost măsurată off-screen, nu prin JAWS. Executabilul principal și biblioteca sa au păstrat hashurile consemnate în registrul de acceptare; worktree-ul temporar a fost eliminat după verificarea statusului Git. Nu s-au folosit profilul personal sau conturile externe, nu s-a creat distribuție și nu se declară audit NuGet reușit. A12 rămâne deschis numai pentru acceptările practice și lingvistice restante.

## Verificare țintită — 1 octombrie 2026

`WorkflowSmoke` termina scenariile sintetice, dar așteptarea finală prin `DispatcherFrame` putea ține procesul deschis fără raport. Mecanismul de așteptare din `tests/WorkflowSmoke/Program.cs` folosește acum o coadă de continuări pe firul STA și raportează eroare după 45 de secunde dacă testul nu se încheie. Rularea după compilare și două relansări consecutive au trecut fiecare **148/148, exit code 0**. Nu s-au modificat scenariile sau codul aplicației. Copia standard `Orizont.exe` nu a fost recompilată, iar verificările practice JAWS rămân distincte.

Eroarea de găsire a fișierului `CititorRSS.Jaws.csproj` când artefactele erau în afara proiectului a venit din `LocalizationSmoke`, nu din `WorkflowSmoke`. Verificările celorlalte suite consemnate la 30 septembrie rămân valabile; verificarea completă nu a fost reluată la 1 octombrie. Experimentul vizual a fost întrerupt de limita temporară a tokenilor ChatGPT; blocarea ulterioară a aplicației ChatGPT, semnalată de utilizator, nu este o eroare confirmată a Orizont RSS.

## Verificări suplimentare — 30 septembrie 2026

Au trecut verificările izolate: CoreSmoke 127, RulesSmoke 42, ShortcutsSmoke 95, OpenAiSmoke 47; LocalizationSmoke 1.419 resurse/1.294 șiruri UI pentru română și cele șapte culturi localizate; EspeakSmoke 132 voci/104 variante; ScaleSmoke 20 verificări cu 50.000 de articole sintetice și listă WPF de 1.000 de articole. Validatorii strict de localizare, ghiduri, codare, pagini publice și runner au trecut (28 verificări simulate). Testele nu au apelat furnizorii AI sau NewsBlur și nu au accesat profilul personal. Compilarea instalatorului în artefacte izolate a trecut cu 0 avertismente/erori. `verify-distribution.ps1` a trecut pe copia autonomă existentă (1.6.0.0, runtime .NET 8.0.31 inclus, 444 fișiere eSpeak), după eliminarea singurului fișier generat interzis `Orizont.pdb`. Executabilul standard nu a fost recompilat; se află în `bin/Release/net8.0-windows10.0.17763.0/Orizont.exe`.

`WorkflowSmoke` nu a produs raport în reluarea din 30 septembrie cu calea izolată sub proiect și a fost oprit după peste un minut. Eroarea anterioară de găsire a csproj-ului aparținea `LocalizationSmoke` rulat cu artefactele în afara proiectului; atribuirea ei către `WorkflowSmoke` a fost greșită. Utilizatorul a clarificat că experimentul vizual din sesiunea Codex a fost întrerupt de epuizarea temporară a tokenilor ChatGPT; acest lucru nu este dovadă a unei erori Orizont. Înaintea întreruperii, meniurile de context, salvare TXT/RTF și AI/traducere erau vizibile. Procesul nu a mai apărut în snapshotul ulterior, dar motivul nu a fost confirmat; nu s-a găsit raport nou sau eveniment Windows relevant. Această întrerupere este distinctă de rularea automată `WorkflowSmoke`, oprită separat după ce nu a mai produs raport. JAWS 2026 nu rula și nu există confirmare vocală; verificarea practică rămâne deschisă.

## Stare la 30 septembrie 2026 — consolidare

Progresul celor 12 puncte: **5/12 închise complet (1, 2, 5, 6 și 7); punctele 3–4 (A02–A03) au verificări practice parțiale și încă necesită confirmare; punctul 8/A08 este în lucru — implementarea și verificarea automată sunt extinse, dar acceptarea manuală este parțială; punctul 9/A09 este implementat local și trecut automat, iar verificarea practică JAWS 2026 este amânată la cererea utilizatorului; punctul 10/A07 este implementat local și trecut automat, dar așteaptă verificarea practică și revizie lingvistică; punctul 11/A11 are repere sintetice pentru date și lista WPF, dar interfața afișată/focusul/JAWS nu au fost măsurate; punctul 12 este deschis. Așadar, punctul 7 este ultimul închis complet.** Utilizatorul a confirmat practic A01 la 28 septembrie după scenariul recomandat cu JAWS. Confirmarea utilizatorului pentru punctul 4 este parțială. Punctul 7 este confirmat cu JAWS pe ambele trasee AI; punctul 8 are confirmări limitate la scenariile enumerate mai jos. Actualizatorul de la punctul 6 a fost confirmat funcțional în versiunea curentă; nu s-a făcut instalare reală de probă. Pentru A02, oprirea tuturor opțiunilor NewsBlur suprimă oglindirea; numai sincronizarea feedurilor/folderelor produce „56 reușite, 2 cu eroare”; numai sincronizarea articolelor/stărilor confirmă articolele, iar utilizatorul confirmă acum că rezumatul final cu stările preluate și trimise este auzit după actualizarea RSS. Transferul real al unei stări și sincronizarea periodică rămân de verificat; utilizatorul nu are momentan acces la două calculatoare, deci proba de propagare se amână. Cauzele celor două erori nu sunt stabilite. Actualizarea RSS rămâne separată.

Punctul 1: `tools/verify-source.ps1` unifică suitele și validatorii local/CI/verify-all, separă Quick de Full și se oprește la prima eroare. Punctul 2: descărcarea, traducerea și reîncărcarea păstrează contextul articolului; selecția schimbată, o comandă mai nouă sau închiderea împiedică afișarea unui rezultat depășit și furtul focusului. Utilizatorul a confirmat practic cu JAWS că articolul nou nu preia conținutul celui vechi și că fereastra cititorului rămâne legată de articolul inițial la reîncărcare. Punctul 3: bifele NewsBlur de pornire sunt consultate separat de sincronizarea periodică; actualizarea RSS nu ocolește dezactivarea sincronizării NewsBlur pentru articole. Utilizatorul a autorizat testarea pe contul curent; intervalul periodic normal este de 30 de minute. Testul manual confirmă că toate opțiunile NewsBlur oprite suprimă oglindirea, numai feedurile/folderele active pornesc oglindirea (56 reușite, 2 cu eroare), iar numai articolele/stările active sincronizează articolele. Rezumatul vocal era suprascris de actualizarea RSS; utilizatorul confirmă că acum este anunțat la final, cu contorii de stare incluși. Transferul real de stare și sincronizarea periodică rămân de verificat. Punctul 4: un mutex per sesiune Windows blochează o a doua instanță înaintea citirii profilului; dialogul secundar este localizat după limba Windows și indică `Alt+Tab` către fereastra existentă.

Validarea `tools/verify-source.ps1 -Mode Quick -NoRestore` din 30 septembrie, după A07/A11: Release build 0 erori și avertisment NU1900 (indexul online de vulnerabilități NuGet indisponibil); CoreSmoke 127/127; WorkflowSmoke 148/148; RulesSmoke 42/42; ShortcutsSmoke 95/95; AiProviderSmoke 47/47; LocalizationSmoke 1.419 resurse/1.294 șiruri UI în opt limbi; eSpeak 132 voci/104 variante; validatorii strict de localizare, ghiduri, codare și runner au trecut. ScaleSmoke separat: 20 verificări cu 50.000 de articole sintetice, benchmark text integral și layout off-screen al listei WPF; verificarea paginilor publice a trecut pentru 8 limbi, linkurile de descărcare, SEO, capturi, robots.txt și sitemap.xml. Testele sunt sintetice și nu au apelat furnizori, nu au folosit profilul personal și nu au afișat ferestre pentru JAWS. Auditul vulnerabilităților nu este declarat validat. Configurația CI este pregătită local, nu publicată.

Vechiul folder de dezvoltare amesteca aplicația framework-dependent cu fișierele instalatorului. Acest folder generat a fost eliminat și înlocuit cu copia autonomă verificată prin hashuri; sursele și istoricul Git sunt păstrate. Confirmările practice anterioare rămân cele consemnate mai sus. Restaurarea prin dialog într-o instalare reală nu a fost testată.

Punctul 9/A09 este implementat local: o singură poartă atomică comună controlează comenzile Google Translate din fereastra principală și Cititor Orizont; închiderea ori schimbarea selecției oprește cererea relevantă și rezultatele nu se afișează ulterior. După terminarea apelului se poate porni din nou traducerea. Testele simulate acoperă duplicatele, anularea/refuzul, succesul, eroarea și închiderea. La 30 septembrie 2026, utilizatorul a ales să amâne confirmarea practică JAWS în ambele trasee, inclusiv anunțul stării și închiderea în timpul traducerii. Punctul rămâne deschis; nu s-a făcut apel real la Google Translate. Nicio distribuție nu a fost creată.

Actualizare la 2 octombrie 2026: utilizatorul a confirmat că o traducere reală a reușit după un răspuns temporar de limitare Google. Fereastra comună `ArticleTranslationWindow` avea textul tradus și butoanele de distribuire, dar nu avea status bar; acum include unul vizibil, localizat și expus ca live-region, cu furnizorul și limba rezultatului. Utilizatorul confirmă că JAWS 2026 rostește anunțul așteptat la deschiderea rezultatului Google Translate. Această probă nu confirmă separat focusul inițial sau rezultatul DeepL. Testele automate și buildul autonom verifică structura și textul pentru toate limbile; activarea simultană, refuz/reîncercare și anularea la închidere rămân deschise.

### Punctul 10 — localizare dincolo de catalog (30 septembrie 2026)

Scanarea codului și testele au identificat texte generate de aplicație care nu treceau prin catalogul de limbă: metadatele și validarea exporturilor TXT/RTF, mesaje de extragere a textului pentru Cititor Orizont, validarea limbii-țintă DeepL, feedbackul descărcării/verificării actualizării și câteva mesaje/nume din instalator. Acestea au fost trecute prin resursele localizate, iar comportamentul HTTP al actualizatorului păstrează tipul semantic `HttpRequestException` și codul de stare, compatibil cu testele existente.

LocalizareSmoke verifică rezultatele de export, mesajele de validare și eșecurile HTTP/rețea simulate în `ro-RO`, `en-US`, `es-ES`, `fr-FR`, `de-DE`, `pt-BR`, `hu-HU` și `it-IT`. Rezultat: 1.419 resurse și 1.294 șiruri UI; validatorul strict raportează zero chei lipsă/suplimentare, duplicate, goale, erori de formatare/termeni/structură, română neexternalizată, marcatori interni sau mojibake pentru fiecare dintre cele opt culturi. CoreSmoke 127/127, WorkflowSmoke 148/148, RulesSmoke 42/42, ShortcutsSmoke 95/95, AiProviderSmoke 47/47, ScaleSmoke 12/12 cu 50.000 articole, eSpeak 132 voci/104 variante; build Release 0 erori și NU1900 (indexul de vulnerabilități NuGet inaccesibil). Buildul instalatorului a reușit separat cu 0 erori. Verificarea paginilor publice a trecut pentru toate cele opt limbi.

Aceste rezultate confirmă acoperirea structurală și funcționarea codului localizat, nu calitatea naturală a traducerii și nici anunțurile JAWS. Pentru acceptarea A07 rămân o probă practică țintită cu JAWS 2026 în limba engleză și revizia umană a traducerilor de către vorbitori competenți, acolo unde este disponibilă. Erorile returnate nemodificate de Windows sau de servicii externe pot conține text în limba lor de origine. Nu s-a creat distribuție, release, commit sau push.

### Punctul 11 — reper automat pentru performanță (30 septembrie 2026)

`ScaleSmoke` măsoară, pe lângă colecția existentă de 50.000 de articole sintetice, un workload cu 24 de articole de câte 262.144 de caractere în `Content` și `FullContent`. La prima rulare medianele au fost: căutare locală 64,1 ms; serializare JSON indentată 58,1 ms; scriere/înlocuire snapshot 6,6 ms la 16.205.414 bytes; export TXT 2,2 ms; RTF 4,8 ms. Ultima rerulare a produs 79,1 ms, 112,0 ms, 12,8 ms la 16.205.415 bytes, 1,9 ms și 4,1 ms. Round-trip-ul păstrează textul integral, iar ambele exporturi păstrează URL-ul sursei. Lista Articole reală din `MainWindow.xaml` a fost aranjată off-screen cu 1.000 de articole sintetice: layout inițial 968,9 ms, respectiv 579,0 ms la rerulare; 5 containere din 1.000 materializate, iar testul verifică explicit `VirtualizingStackPanel` și materializarea limitată. Fereastra nu a fost afișată și evenimentul `Window_Loaded` nu a fost invocat; profilul nu a fost încărcat. Testul nu a accesat feeduri sau rețea. Valorile sunt orientative și variabile, nu praguri universale. Nu s-a optimizat codul.

A11 nu este complet: măsurătoarea JSON folosește serializarea și scrierea într-un folder temporar, nu `FeedStore` cu profil separat; testul WPF este off-screen și nu măsoară latența percepută în fereastra afișată, focalizarea, tastatura sau JAWS. Aceste verificări rămân pentru o sesiune sigură cu profil de test și/sau confirmare practică. Copia autonomă este în locația standard, iar pornirea ei a fost verificată ulterior, la 30 septembrie; navigarea și JAWS nu au fost confirmate în acea probă. Nu s-a creat distribuție nouă.

## Cronologia anterioară — nu reprezintă singură starea curentă

Secțiunile următoare păstrează dovezile și formulările din etapele respective. Pentru statutul de astăzi, inclusiv diferența dintre implementare, test automat și confirmare practică, consultă registrul de la începutul documentului.

### Punctul 8 — traducere, export și proveniență (27 septembrie 2026)

Confirmare utilizator, 28–29 septembrie: subsolul cu linkuri apare în rezultatul verificat din Cititor Orizont; utilizatorul confirmă că ambele variante de salvare, TXT și RTF, se comportă foarte bine. Utilizatorul mai confirmă că bara de stare anunță informațiile necesare despre conținutul articolului și alte stări relevante. Începând cu precizarea din 29 septembrie, JAWS 2026 este cititorul implicit pentru testele practice ale utilizatorului, dacă nu spune că a folosit NVDA. Modul Text/WebReader și accesibilitatea găsirii comenzilor din meniu rămân de verificat.

Contextul comun `ArticleDistributionContext` păstrează titlul, originalul, textul afișat, sursa, furnizorul și limba traducerii. MainWindow și Cititor Orizont folosesc același `ArticleTranslationSource` pentru pregătirea traducerii DeepL; Google din cititor traduce originalul atunci când nu există selecție, iar fereastra rezultatului păstrează originalul și traducerea separat. La reîncărcarea originalului se șterg furnizorul și limba precedente.

Copierea articolului complet, e-mailul, WhatsApp și exportul TXT/RTF folosesc footer comun cu linkul paginii Orizont RSS și URL-ul sursei; în traduceri se adaugă furnizorul și limba. Fereastra rezultatului Google are o comandă de copiere a întregului document cu proveniență. Documentele AI folosesc același context și footer, iar trunchierea pentru URI nu elimină footerul.

Verificare `tools/verify-source.ps1 -Mode Quick -NoRestore`: build Release 0 erori (NU1900 pentru indexul online NuGet indisponibil); CoreSmoke 127/127, WorkflowSmoke 125/125, RulesSmoke 42/42, ShortcutsSmoke 95/95, AiProviderSmoke 47/47, LocalizationSmoke 1.390 resurse/1.266 șiruri UI pentru ro-RO și șapte culturi, eSpeak 132 voci/104 variante; validatorii de localizare, ghiduri, codare și oprirea runnerului au trecut. Testele sunt sintetice: fără rețea reală, chei API, profil sau ferestre vizibile. Confirmare manuală parțială cu JAWS: copierea traducerii din panoul principal păstrează atribuirea Orizont RSS, furnizorul/limba și sursa; revenirea la original elimină nota traducerii; copierea din fereastra rezultatului Google include footerul. Utilizatorul confirmă salvarea TXT și RTF din Cititor Orizont, precum și faptul că bara de stare anunță informațiile necesare despre conținutul articolului și alte stări. Modul de citire și cititorul de ecran folosit pentru aceste confirmări nu au fost precizate. Rămân neconfirmate manual Cititor Text/WebReader, răspunsul AI, e-mail/WhatsApp, accesibilitatea găsirii comenzilor din meniu și păstrarea footerului după scurtarea textelor lungi. Nu s-a creat distribuție, release, commit sau push.

Actualizare 28 septembrie 2026: testele automate de traseu au fost extinse fără afișarea ferestrelor și fără acces la rețea/profil. `WorkflowSmoke` 131/131 verifică acum contextele de distribuire din fereastra principală și Cititor Orizont, fereastra Google Translate și documentele AI traduse/obișnuite; `CoreSmoke` 127/127 verifică export TXT/RTF și păstrarea footerului. Acceptarea manuală cu JAWS rămâne parțială și nu este înlocuită de aceste teste.

Confirmare practică ulterioară, 28–29 septembrie: utilizatorul a verificat că opțiunea „Copiază articolul complet” din Cititor Orizont include linkul aplicației și sursa articolului, salvările TXT și RTF se comportă foarte bine, iar bara de stare oferă anunțurile necesare despre conținut și alte stări relevante. Modul cititorului și cititorul de ecran nu au fost precizate. Rămân testele manuale pentru răspunsul AI, e-mail/WhatsApp, textele lungi, găsirea comenzilor cu tastatura și diferențele dintre modurile Text/WebReader.

Implementare ulterioară, 28 septembrie: Cititor Orizont oferă acum salvare TXT și RTF în meniul contextual (`Shift+F10`) și în meniul de sus „Cititor”. Ambele rute folosesc folderul de export configurat și păstrează sursa și atribuirea de traducere; comenzile sunt disponibile indiferent dacă este activ Text sau WebReader. Verificare: WorkflowSmoke 136/136, CoreSmoke 127/127, LocalizationSmoke 1.390 resurse/1.265 referințe UI; build Release 0 erori, avertisment NU1900 pentru indexul NuGet. Testele nu afișează fereastra, nu accesează profilul și nu dovedesc anunțarea cu JAWS; confirmarea practică rămâne necesară.

### Punctul 6 — actualizări sigure (27 septembrie 2026)

Actualizatorul selectează doar numele exacte ale instalatorului și fișierului SHA-256, descarcă suma înaintea executabilului, verifică dimensiunea/descărcarea completă, hashul și antetul PE, apoi păstrează temporar numai copia verificată. Erorile API/rețea/asset nu mai sunt prezentate drept „la zi”. La alegerea utilizatorului de a instala, aplicația parcurge închiderea obișnuită și salvează feedurile și setările înainte de lansare; dacă salvarea eșuează, instalatorul nu pornește și aplicația rămâne deschisă. CoreSmoke acoperă cazurile cu simulări, fără conexiune externă sau lansarea procesului installer.

Validare Full la 27 septembrie 2026, înaintea punctului 7: CoreSmoke 120/120, WorkflowSmoke 117/117, RulesSmoke 42, ShortcutsSmoke 95, AiProviderSmoke 47, LocalizationSmoke 1.389 resurse/1.266 șiruri în opt limbi, eSpeak 132/104, ScaleSmoke 12/50. Utilizatorul confirmă funcționarea actualizatorului în versiunea curentă. Nu s-a accesat release-ul pentru a descărca instalatorul și nu s-a instalat nimic; instalarea reală rămâne netestată.

### Punctul 7 — vocea răspunsurilor AI din ambele trasee (27 septembrie 2026)

Remediată cauza A06: `ArticleReaderWindow` deschidea `AiResponseWindow` cu serviciul vocal `null`, în timp ce `MainWindow` transmitea serviciul comun corect. Cititorul construiește acum fereastra de răspuns cu același `SpeechService`; `AiResponseWindow` cere serviciul ca parametru obligatoriu și refuză explicit o valoare nulă. Comenzile deja existente F9 (pornire/pauză/continuare configurabilă) și Escape (oprire) nu au fost schimbate.

`WorkflowSmoke` verifică traseul Cititor Orizont → fereastră răspuns AI → serviciul vocal comun și respingerea serviciului absent. Rularea `verify-source.ps1 -Mode Quick -NoRestore` a trecut: WorkflowSmoke 119/119, CoreSmoke 120, RulesSmoke 42, ShortcutsSmoke 95, AiProviderSmoke 47, localizarea 1.389 resurse/1.266 șiruri în opt limbi, eSpeak 132/104 și validatorii Quick. Aplicația Release a compilat fără erori; avertismentul NU1900 indică lipsa accesului la indexul online de vulnerabilități NuGet. Nu s-a făcut apel AI real și nu s-a afișat nicio fereastră în testele automate. Confirmarea practică solicitată a fost primită de la utilizator cu JAWS: vocea AI funcționează pe ambele trasee, cu F9 pentru pornire/pauză/continuare și Escape pentru oprire. Nu se extinde automat la NVDA.

## 27 septembrie 2026 — Stare după auditul sever

Raportul `AUDIT-2026-09-27.md` identifică 12 constatări și recomandă consolidarea înaintea funcțiilor/distribuțiilor noi. Testele existente trec, dar nu acoperă toate fluxurile. Sunt probleme confirmate în cod privind articolul selectat după await, bifele NewsBlur de pornire, citirea vocală AI din cititor, traducerea și feedbackul actualizărilor; probele sintetice au confirmat omisiuni în backup și export nelocalizat. Protecția între instanțe și oprirea pentru actualizare necesită verificări izolate. Nicio remediere funcțională nu a fost aplicată în această sesiune.

Rezultate curente: CoreSmoke 107, RulesSmoke 42, ShortcutsSmoke 95, ScaleSmoke 12, AiProviderSmoke 47, LocalizationSmoke 1.382/1.259, eSpeak și validatorii de localizare/ghiduri/codare/pagini locale trecuți. Instalator compilat cu succes după restore, cu NU1900; nu este distribuție autonomă nouă. Nu se declară validare JAWS, sincronizare live pe două dispozitive, audit de vulnerabilități sau perfecțiune lingvistică. Istoricul de mai jos rămâne istoric, nu anulează aceste constatări.

## 27 septembrie 2026 — Footer restaurat în distribuirea conversațiilor AI

Răspunsurile AI distribuite prin e-mail/WhatsApp, copiate ca document sau exportate includ acum footerul de proveniență Orizont RSS și sursa originală. Pentru acțiunea „Traducere” footerul precizează furnizorul folosit, inclusiv DeepSeek. La atingerea limitei de text pentru URI, forma scurtată păstrează footerul, iar documentul integral este copiat în clipboard. Rutele obișnuite de distribuire a articolului și fereastra traducerii Google rămân neatinse.

Verificări: CoreSmoke 107, AiProviderSmoke 47, LocalizationSmoke 1.382 resurse/1.259 șiruri UI, validatorul strict de localizare fără erori, build Release 0 erori. Buildul a raportat două avertismente NU1900 deoarece indexul de audit NuGet nu a răspuns. Utilizatorul a testat și confirmă că footerul funcționează la distribuirea testată. Canalul concret și cititorul de ecran nu au fost precizate; nu se declară separat validarea JAWS/NVDA. Nu s-a creat distribuție, release sau push.

## 26 septembrie 2026 — Normalizarea Git amânată

Normalizarea completă a liniilor LF/CRLF este notată ca sarcină viitoare, fără termen fix. Se va face doar într-un arbore de lucru curat, cu diff separat, verificări și retestare; nu se execută împreună cu modificările curente și nu implică automat publicare.

## 26 septembrie 2026 — Curățare tehnică, test la scară și audit promoțional

Etapa sigură din foaia de parcurs este închisă local. `.gitattributes` este prezent pentru normalizare controlată; renormalizarea în masă este amânată intenționat până când arborele de lucru poate fi revizuit într-un commit separat, fără amestec cu modificările curente.

`ScaleSmoke` a verificat 50.000 de articole sintetice în 100 de feeduri și 12 condiții de bază, fără rețea și fără date personale. `verify-public-pages.ps1` a verificat toate cele 8 pagini publice localizate, linkurile de descărcare, metadatele SEO, capturile, `robots.txt` și sitemap-ul. Promovarea spaniolă nu mai afirmă existența alertelor după cuvinte-cheie, deoarece funcția a fost eliminată.

Localizarea strictă este validată pentru toate cele 7 culturi și 1.320 de chei fiecare; validatorul recunoaște și denumirile locale legitime pentru Ctrl/Shift, fără schimbări funcționale în interfață. Build-ul Release, smoke testele, verificarea encodării, ghidurile și eSpeak au trecut. Nu s-a creat distribuție și nu s-a publicat nimic.

## 26 septembrie 2026 — Scurtături configurabile promovate în versiunea de lucru

Implementarea testată în copia izolată a fost integrată în versiunea de lucru, la aprobarea utilizatorului. Configuratorul este disponibil în Setări → Configurare scurtături și prin meniul Setări; 21 de comenzi pot fi căutate, schimbate, eliminate sau readuse la implicit, cu verificarea conflictelor și salvare persistentă. Rutarea și indicațiile dinamice acoperă fereastra principală, lista articolelor, Cititor Orizont și conversația AI. Profilul utilizatorului, folderul de export și calea WebView2 stabile au fost păstrate.

Ctrl+Alt+V/P/S au fost eliminate din rutarea și prezentarea curentă. Schema activă este F9 pentru citire/pauză/continuare, Shift+F9 pentru setări voce și Escape pentru oprire. Verificări automate: build Release 0 erori/avertismente, ShortcutsSmoke 95, CoreSmoke 103, RulesSmoke 42, LocalizationSmoke 1.320 resurse și 1.224 referințe. JAWS a validat experimentul; este necesară o verificare scurtă pe executabilul stabil înainte de o viitoare distribuție. Fără distribuție/publicare în această etapă.

## 26 septembrie 2026 — Validare manuală JAWS în versiunea de lucru

Verificarea cu JAWS a executabilului stabil a fost confirmată de utilizator ca fiind conformă așteptărilor pentru configurator, persistență, lista de articole, Cititor Orizont, citirea vocală, setările vocale, maximizare și fereastra AI. Nu mai există o problemă funcțională cunoscută pentru această etapă. Distribuția rămâne necreată până la o cerere expresă.

## 26 septembrie 2026 — Eliminarea scurtăturilor vocale Ctrl+Alt în experiment

La cererea utilizatorului, numai în Orizont RSS-experiment-scurtaturi au fost eliminate comenzile redundante Ctrl+Alt+V, Ctrl+Alt+P și Ctrl+Alt+S din model, rutare, configurator, meniuri, ghiduri și mesajul SAPI5. Rămân F9 pentru citire/pauză/continuare, Shift+F9 pentru Setări voce și Escape pentru oprirea citirii. Atribuirile vechi sunt ignorate la normalizarea setărilor. Nu s-a modificat versiunea principală și nu s-a creat distribuție.

Verificări după schimbare: ShortcutsSmoke 95, CoreSmoke 103, RulesSmoke 42, LocalizationSmoke 1.320 resurse și 1.224 referințe; build Release 0 erori/avertismente. Ghidurile sursă și mesajele curente nu mai afișează combinațiile eliminate; referințele din istoricul CHANGELOG și cheile vechi de resurse sunt păstrate ca istoric/compatibilitate internă, dar nu mai sunt rutate. Confirmarea manuală cu JAWS rămâne necesară pentru F9, Shift+F9 și Escape. Executabil experimental: bin/Release/net8.0-windows10.0.17763.0/Orizont.exe.



## 26 septembrie 2026 — Scurtături configurabile implementate experimental

Numai în Orizont RSS-experiment-scurtaturi: 24 de comenzi configurabile prin Setări → Configurare scurtături și buton în Setări aplicație. Captură de combinație, căutare, nume accesibile fără structuri tehnice, salvare imediată, eliminare și revenire la implicit (confirmare pentru toate). Valori păstrate în AppSettings și backup, normalizare la încărcare, conflicte interne/reservări detectate conservator. Rutare în fereastra principală, lista articolelor, Cititor Orizont și comenzile vocale din conversația AI; fără hook global. Tastele standard rămân fixe. Meniurile/ghidul/indicațiile accesibile folosesc configurația curentă. Datele utilizatorului și codul versiunii principale nu sunt modificate.

Fișiere experimentale: Services/Content/ShortcutBindings.cs, Views/ShortcutSettingsWindow.xaml(.cs), MainWindow.xaml(.cs), Models/AppSettings.cs, Storage/BackupPolicy.cs, Views/SettingsWindow.xaml(.cs), Views/HelpWindow.xaml.cs, Views/ArticleReaderWindow.xaml.cs, Views/AiResponseWindow.xaml.cs, resursele în opt limbi, tests/ShortcutsSmoke și EXPERIMENT.md. Teste: ShortcutsSmoke 102 verificări, CoreSmoke 103, RulesSmoke 42, LocalizationSmoke 1.319 resurse/1.224 referințe. Un test inițial avea KeyEventArgs sintetic fără RoutedEvent; corectat testul, apoi toate au trecut. Localizarea inițială incompletă a fost completată înainte de validarea finală. Build Release fără erori/avertismente. JAWS și folosirea reală a tuturor combinațiilor rămân de verificat; nu declarăm promovare. Executabil: ../Orizont RSS-experiment-scurtaturi/bin/Release/net8.0-windows10.0.17763.0/Orizont.exe. Fără distribuție/publicare.


## 26 septembrie 2026 — Bază izolată pentru scurtături configurabile

Creat folderul soră Orizont RSS-experiment-scurtaturi din sursele actuale, fără .git, bin/obj sau profil personal. Numai în experiment: titlu distinct și ExperimentData lângă executabil pentru feeduri, setări, diagnostic, WebView2, export implicit și fișiere temporare vocale. Build Release 0 erori/avertismente; RulesSmoke 42/42, inclusiv verificarea căii izolate. Nu s-au afișat ferestre și nu s-au accesat date personale sau conturi. Aplicația principală nu a fost recompilată/modificată; aici se consemnează doar progresul. Fereastra de configurare a scurtăturilor NU este implementată încă. Urmează inventarierea și integrarea incrementală conform EXPERIMENT.md din copia izolată, apoi testare JAWS înainte de promovare. Executabil experimental: ../Orizont RSS-experiment-scurtaturi/bin/Release/net8.0-windows10.0.17763.0/Orizont.exe. Fără distribuție/publicare.


## 26 septembrie 2026 — Eliminarea experimentului de autoetichetare

La cererea expresă a utilizatorului, folderul soră Orizont RSS-experiment-autoetichetare a fost mutat integral în Coșul de reciclare, inclusiv compilările și datele sale experimentale. Calea absolută a fost verificată înaintea operației; nu rula niciun proces Orizont. Verificat după operație: folderul experimental nu mai există la locația inițială, executabilul principal există. Versiunea de lucru și profilul ei nu au fost modificate. Recuperarea experimentului este posibilă din Coș până la golirea acestuia. Experimentul pentru scurtături configurabile va porni separat din versiunea actuală; nu a fost creat în această intervenție. Numai curățare și consemnare, fără recompilare sau distribuție.


## 26 septembrie 2026 — Rezultatele regulilor: nume accesibile și comenzi normale

Confirmare ulterioară a utilizatorului, 26 septembrie 2026: „da, funcționează într-adevăr”; verificare practică cu JAWS confirmată pentru corecția rezultatelor regulilor și accesul la comenzile obișnuite ale articolului. Etapa este validată în utilizarea testată de utilizator; mențiunea de verificare manuală în așteptare de mai jos este depășită pentru acest flux. Nu se extinde confirmarea la NVDA sau la fiecare comandă netestată individual. Salvarea persistentă fusese deja confirmată separat. Această intervenție actualizează numai cele trei fișiere de lucru, fără modificări de cod, date, recompilare sau distribuție.

Utilizatorul a confirmat persistența regulilor după repornire. Corectat PreviewRow: ToString și AutomationProperties.Name furnizează DisplayName al articolului, nu structura tehnică; primul rezultat este selectat. Enter/dublu-click închide dialogurile regulilor și deschide articolul în lista principală, respectând modul configurat. Application/Shift+F10 sau meniul contextual face aceeași trecere și deschide meniul ArticleMenu existent, cu AI, traducere, organizare și stare. Pentru a face articolul vizibil se resetează filtrele/căutarea la toate articolele. Nu se clonează comenzile și nu se aplică rezultatele regulii la simpla deschidere. Salvarea imediată, confirmarea aplicării și datele utilizatorului sunt păstrate.

Fișiere: Views/ArticleRulesPreviewWindow.xaml(.cs), Views/ArticleRulesWindow.xaml.cs, MainWindow.xaml.cs, tests/RulesSmoke/Program.cs. RulesSmoke 42/42, CoreSmoke 103/103, LocalizationSmoke 1.299 resurse/1.207 referințe în opt limbi. Prima verificare a localizării a detectat un titlu nou fără traduceri; înlocuit cu eticheta existentă Deschide și citește, apoi testul a trecut. Build Release: 0 erori/avertismente. Testele verifică numele UI Automation și identitatea articolului transmis, nu certifică focalizarea/anunțurile JAWS în ferestre reale. De verificat manual: citirea rândurilor, Enter, Application/Shift+F10 și o comandă de stare. Executabil: bin/Release/net8.0-windows10.0.17763.0/Orizont.exe. Fără distribuție/publicare; copia experimentală nu a fost modificată.


## 26 septembrie 2026 — Salvare imediată a regulilor automate

Eliminată salvarea în două etape: după acceptarea editorului, adăugarea/editarea se scrie imediat în setări; ștergerea și activarea/dezactivarea se persistă la fel. Lista are numai Închide, iar Escape/X nu anulează modificările salvate. Confirmare prin dialog localizat în toate cele opt limbi. La eșec, lista și setările din memorie păstrează ultima stare salvată; se afișează eroarea. Închiderea și comenzile concurente sunt blocate pe durata scrierii. Aplicarea explicită la articole existente rămâne separată, iar anularea editorului nu salvează. Feedurile, stările articolelor, sincronizarea și datele personale nu au fost modificate de verificări.

Fișiere: Views/ArticleRulesWindow.xaml(.cs), MainWindow.xaml.cs, Resources/UiStrings*.resx, tests/RulesSmoke/Program.cs. RulesSmoke 37/37 (inclusiv salvare/reîncărcare într-un fișier temporar și eșec de scriere simulat); CoreSmoke 103/103; LocalizationSmoke 1.299 resurse și 1.210 referințe. Verificarea manuală cu JAWS rămâne de făcut: salvare o singură dată, Escape, redeschidere și repornire. Executabilul local rămâne bin/Release/net8.0-windows10.0.17763.0/Orizont.exe. Fără distribuție nouă sau publicare.

## 26 septembrie 2026 — Rezultatele autoetichetării au devenit articole accesibile

Previzualizarea regulilor nu mai afișează un TextBox inert: articolele sunt rânduri selectabile, cu titlu și detalii sintetice. Enter/dublu-click deschide adresa articolului în browser; Shift+F10 oferă meniu contextual cu deschidere, copiere titlu și copiere adresă. Teste: build Release 0 erori/avertismente, RulesSmoke 32/32, CoreSmoke 103/103. Verificarea manuală JAWS rămâne necesară. Nu s-a creat distribuție.
## 25 septembrie 2026 — Reguli automate promovate în versiunea de lucru

La cererea utilizatorului, implementarea verificată în copia experimentală a fost integrată în sursele principale. Versiunea de lucru păstrează datele și folderul de export existente; nu s-a copiat ExperimentData și nu s-au importat reguli de test. Formularul clarifică „Ce să caute” și „Ce să facă”; acțiunea poate fi etichetare, Mai târziu sau ambele. Configurația nouă rămâne dezactivată până la activarea de către utilizator. Teste: RulesSmoke 32/32, CoreSmoke 103/103, LocalizationSmoke 1.294 resurse și 1.207 referințe, build Release 0 erori/avertismente. Verificarea manuală JAWS și prima utilizare cu datele reale rămân necesare. Nu s-a creat distribuție. Executabil local de test: bin/Release/net8.0-windows10.0.17763.0/Orizont.exe.

## 25 septembrie 2026 — Numele accesibil al regulilor, corecție experimentală

După raportarea „Row/Rule/Cititor…” la citirea regulii, numai în copia experimentală: Row.ToString întoarce starea și numele, iar ListBoxItem are AutomationProperties.Name legat explicit la Display, păstrând stilul existent. Logica regulilor, datele și aplicația stabilă nu sunt schimbate. Fișiere: Views/ArticleRulesWindow.xaml(.cs), tests/RulesSmoke/Program.cs. Build Release: 0 erori/avertismente; CoreSmoke 103/103; RulesSmoke 32/32, inclusiv numele containerului și al peer-ului UI Automation. Testul inițial fără layout nu genera containerul; corectat să măsoare lista fără afișare. Procesul acelui test eșuat a fost oprit explicit pentru deblocarea recompilării; nicio instanță Orizont nu a fost oprită. Confirmarea efectivă JAWS este încă necesară. Executabil: ../Orizont RSS-experiment-autoetichetare/bin/Release/net8.0-windows10.0.17763.0/Orizont.exe. Fără distribuție.

## 25 septembrie 2026 — Reguli automate implementate numai experimental

În copia soră `Orizont RSS-experiment-autoetichetare`: Setări → Reguli automate; editor cu activare, nume, expresii oricare/toate, titlu/text disponibil, feeduri, etichete și Mai târziu. Reguli dezactivate inițial, acțiuni additive, previzualizare fără modificări și aplicare explicită confirmată la articole existente. Evidență persistentă per feed contra reaplicării la redescărcare, inclusă în comasarea duplicatelor. RSS și import NewsBlur integrate după filtrul de retenție; bazele sincronizării sunt păstrate, inclusiv la prima asociere RSS–NewsBlur. Configurația regulilor este locală și inclusă în backup, nu sincronizată prin NewsBlur. Maparea Saved Stories existentă rămâne valabilă; etichetele nesalvate pot fi amânate de sincronizarea existentă.

Fișiere experimentale: Models/ArticleRule.cs, Services/Content/ArticleRules.cs, trei ferestre ArticleRuleDialog/ArticleRulesWindow/ArticleRulesPreviewWindow, MainWindow, modelele/setările/backupul/DuplicateCleaner, resursele în opt limbi, CoreSmoke și noul RulesSmoke. Teste: CoreSmoke 103/103; RulesSmoke 28/28 pe date fictive, fără afișare sau cont real; LocalizationSmoke 1.291 chei și 1.204 referințe. JAWS și serverul NewsBlur real rămân NEVALIDATE. Instrucțiuni: docs/AUTOMATIC-RULES.md în experiment. Codul și executabilul stabil nu sunt modificate; fără distribuție sau publicare. Executabil experimental: `../Orizont RSS-experiment-autoetichetare/bin/Release/net8.0-windows10.0.17763.0/Orizont.exe`.


## 25 septembrie 2026 — Izolare aprobată pentru regulile automate

Creată copia soră `Orizont RSS-experiment-autoetichetare`, cu sursele curente fără bin/obj. Numai în experiment: feedurile, setările, diagnosticul, profilul WebReader, fișierele vocale temporare și exportul implicit folosesc `ExperimentData` lângă executabil. Nu au fost copiate datele personale și nu a fost conectat NewsBlur. Codul și executabilul stabil nu au fost modificate. Autoetichetarea și marcarea automată Mai târziu urmează să fie implementate și testate pe date fictive; nu sunt declarate funcționale. Nu s-a creat distribuție.

Ultima actualizare: 26 septembrie 2026

## Ghid de scurtături cu căutare — implementat local la 24 septembrie

Confirmare ulterioară, 24 septembrie: utilizatorul a testat și a confirmat că ghidul funcționează. Verificarea practică solicitată este confirmată pentru utilizarea testată; nu se extinde automat la NVDA sau la toate limbile. Mențiunea de verificare în așteptare din rezultatele inițiale de mai jos este astfel depășită pentru acest test.

Fereastra existentă F1 / Ajutor și scurtături are acum căutare după tastă, descriere și categorie, cu termeni multipli și fără diferențiere după diacritice/majuscule. Focus inițial pe căutare; Tab, Enter sau Săgeată jos duc la primul rezultat dacă există; Ctrl+F revine la căutare; Escape închide direct. Lista are 31 de intrări, inclusiv comutarea Ctrl+Shift+F8 din Cititor Orizont și navigarea alfabetică. Mesaj vizual și accesibil pentru lipsa rezultatelor, număr de rezultate anunțat fără mutarea focusului în timpul tastării. Nu s-au modificat comenzile aplicației sau logica feedurilor, cititorului ori sincronizării.

Build Release fără erori/avertismente, CoreSmoke 75/75, LocalizationSmoke și validatorul complet trecute: inventar curent 1.257 chei în fiecare limbă și 1.170 referințe UI detectate. Verificarea manuală JAWS/NVDA este în așteptare; testele automate nu certifică anunțurile efective. Executabil permanent: `bin/Release/net8.0-windows10.0.17763.0/Orizont.exe`. Fără distribuție.

Decizie din 24 septembrie: descărcarea automată a textului integral per feed este eliminată din plan, pentru a evita consumul de timp și trafic pentru articole necitite. Preluarea la cerere și preferința existentă pentru deschiderea în modul standard/Cititor Orizont rămân neschimbate. Nu există implementare nouă pentru această propunere și nu se reia fără cerere nouă.

## AI multifurnizor — OpenAI, Mistral și DeepSeek confirmați (27 septembrie 2026)

OpenAI a fost transferat din experiment în versiunea de lucru, iar utilizatorul a confirmat că funcționează foarte bine. Mistral a fost integrat în versiunea de lucru, iar utilizatorul a confirmat că este în regulă. La 27 septembrie utilizatorul a confirmat: „merge foarte bine și DeepSeek”. Cititorul de ecran și setul complet de scenarii nu au fost precizate. Gemini rămâne furnizorul implicit; configurarea implicită nu se schimbă pentru profilurile existente.

Selectorul Setări AI oferă Gemini, OpenAI, Mistral și DeepSeek, cu panouri și chei proprii și modele distincte. DeepSeek are cheia protejată local, model editabil, buton către pagina oficială pentru chei și test de conexiune care enumeră modelele fără să trimită articolul. Generarea folosește Chat Completions, iar modelul inițial este `deepseek-flash`; selectorul se completează cu modelele întoarse de API. Rezumarea, traducerea, explicarea, ideile principale, întrebarea liberă și continuarea conversației rutează către furnizorul implicit în lista principală și Cititor Orizont. OpenAI păstrează Responses API cu `store=false`; Mistral și DeepSeek folosesc Chat Completions. Textul articolului este trimis numai la o acțiune AI pornită de utilizator.

Cheile furnizorilor AI sunt excluse din backup; restaurarea păstrează setările locale, cheile de pe acest calculator și modelele. Verificări automate locale pentru furnizori: AiProviderSmoke 47 verificări HTTP simulate; CoreSmoke 107 după corecția distribuirii; LocalizationSmoke 1.382 resurse/1.259 șiruri UI. Build Release: 0 erori; două avertismente NU1900 apar deoarece indexul de audit NuGet nu a răspuns. Confirmarea utilizatorului validează DeepSeek în utilizarea sa, fără ca aici să se afirme o anumită cheie, scenariu sau verificare JAWS/NVDA.

Confirmare manuală ulterioară: utilizatorul confirmă că footerul distribuției testate funcționează. Nu sunt precizate toate canalele sau cititorul de ecran, astfel că validarea JAWS/NVDA rămâne neconfirmată. Selectorul temporar per conversație și Claude rămân în afara etapei curente. Fără distribuție nouă.

## Localizare actuală — corectată și validată automat

Feedback utilizator, 23 septembrie: interfața în engleză „pare să fie în regulă”. Confirmare favorabilă pentru zonele verificate; celelalte limbi nu au încă o confirmare manuală în această etapă. Nu este o revizie exhaustivă a tuturor mesajelor.

La 23 septembrie, după auditul inițial eșuat, au fost completate 255 referințe lipsă în toate limbile și corectate textele netraduse, caracterele deteriorate, etichetele de setări și mesajele englezești din resursa română. Inventarul curent este de 1.250 chei per limbă și 1.165 referințe C#/XAML detectate, toate acoperite. Validatorul complet și LocalizationSmoke trec, inclusiv verificarea fiecărei valori compilate în toate cele opt limbi; CoreSmoke 71/71, build Release fără erori/avertismente. Rămâne verificarea manuală țintită JAWS/NVDA, iar testele automate nu certifică perfecțiunea lingvistică. Nu s-a creat distribuție. Executabil: `bin/Release/net8.0-windows10.0.17763.0/Orizont.exe`. Detalii în WORKLOG.md.

- La 22 septembrie 2026 a fost retrasă complet funcția de alerte/căutare după cuvinte-cheie pentru articole. Au fost eliminate setarea, comanda din meniul Căutare, potrivirea automată RSS/NewsBlur, fereastra de rezultate și fișierele aferente; căutarea locală obișnuită și descoperirea feedurilor după subiect rămân neatinse. Setările vechi sunt ignorate și vor fi eliminate la următoarea salvare.
- La 22 septembrie 2026 a fost eliminată vizualizarea redundantă `River of News`: reproducea lista globală a articolelor necitite deja disponibilă prin `Ctrl+Shift+U`. A rămas o singură comandă pentru acest scop, iar valorile vechi `RiverOfNews` din sesiune revin automat la vizualizarea normală.
- Verificarea retragerii a trecut: build Release cu 0 erori, CoreSmoke 71/71, codare text fără probleme și `git diff --check` fără erori. Nu s-a creat distribuție; executabilul de test este `bin/Release/net8.0-windows10.0.17763.0/Orizont.exe`.

- La 22 septembrie 2026 a fost făcută curățenia sigură a artefactelor de build: au fost eliminate folderele regenerate `bin`/`obj` din installer și testele, precum și `obj`-ul principal după recompilare; a rămas doar `bin/Release` necesar executabilului local de test. Nu au fost șterse surse, documentație, resurse sau date.
- Locația permanentă pentru compilările locale validate este acum `bin/Release/net8.0-windows10.0.17763.0/`; folderul temporar `river-removed-test` a fost eliminat după verificarea SHA-256 a copiei. Nu s-a creat distribuție.
- Au fost eliminate și ultimele două foldere temporare de test (`keyword-alert-test` și `keyword-alert-removed-test`); sursele și compilarea permanentă au fost păstrate.
- Confirmare manuală: utilizatorul a verificat că folderele temporare au dispărut și că aplicația funcționează din locația permanentă.

- La 22 septembrie 2026, deschiderea unui articol în Cititor Orizont marchează acum automat articolul și copiile duplicate ca citite și actualizează imediat lista locală. Build Release și CoreSmoke (71/71) au trecut; nu s-a creat distribuție.
- Confirmare manuală cu JAWS la 22 septembrie 2026: preferința per feed pentru deschiderea în modul standard sau în Cititor Orizont și marcarea automată ca citit funcționează.

- La 22 septembrie 2026 a fost implementată preferința per feed pentru deschiderea articolelor: setarea generală, modul standard în fereastra principală sau Cititor Orizont. Alegerea se păstrează local și în backup, iar comenzile explicite către cititor și browser rămân disponibile. Build Release și CoreSmoke (71/71) au trecut; verificarea manuală JAWS/NVDA este necesară.

- La 19 septembrie 2026 a fost publicată versiunea 1.6.0 pe GitHub: codul sursă și tagul oficial `v1.6.0` au fost trimise pe `main`, Release-ul public `v1.6.0` a fost creat și conține toate cele 8 fișiere atașate (`OrizontSetup-1.6.0.exe`, `OrizontSetup.exe`, `Orizont-RSS-1.6.0-win-x64.zip`, `Orizont-RSS-1.6.0-source.zip` și sumele lor SHA-256), iar paginile de prezentare GitHub Pages în toate cele 8 limbi au fost actualizate și verificate live la versiunea 1.6.0. Kitul instalabil include acum toate bibliotecile native WPF prin `IncludeNativeLibrariesForSelfExtract` (SHA-256 `b558c41063676d7e3607c9241f1883f545953db8af3e5c0ca01fd67091ecf7da`), fiind testat end-to-end și confirmat funcțional de utilizator. Distribuția completă este oficială.

- La 21 septembrie 2026 a fost implementat exportul articolului curent în TXT sau RTF. `Ctrl+Shift+S` folosește formatul implicit ales în Setări, iar meniul contextual oferă explicit ambele formate. Folderul implicit este `Documente\Orizont RSS\Articole`; utilizatorul poate defini o altă cale prin câmpul editabil din `Setări aplicație → Export articole`. Titlul este transformat într-un nume de fișier valid, iar duplicatele primesc sufix numeric. Compilarea Release și CoreSmoke (71/71) au trecut; nu s-a creat distribuție.

- La 21 septembrie 2026 au fost retrase intervențiile experimentale făcute în aceeași zi pentru repararea meniului contextual și a tastei `F8` din `ArticleReaderWindow`, deoarece nu au fost confirmate funcționale cu JAWS. Codul a revenit la starea stabilă de dinaintea experimentelor; problema meniului contextual rămâne neînchisă. Pentru comutarea modului de citire a fost aprobată și implementată scurtătura `Ctrl+Shift+F8`.
- Confirmare manuală utilizator la 21 septembrie 2026: combinația `Ctrl+Shift+F8` funcționează pentru comutarea între modul Text și WebReader.

- La 20 septembrie 2026 au fost corectate două regresii observate după restaurare: comenzile `R`/`F`/`L` pentru starea articolelor nu mai sunt interceptate de navigarea alfabetică, iar selectorul de foldere acceptă litere și cifre cu ciclizare de tip Windows Explorer. Compilarea și CoreSmoke au trecut; verificarea manuală JAWS/NVDA rămâne necesară.
- La 20 septembrie 2026 a fost eliminat `AutomationProperties.HelpText` lung de pe lista articolelor, deoarece JAWS îl repeta la fiecare rând. Rândurile păstrează numele accesibil direct cu starea și titlul; instrucțiunile nu mai sunt repetate la navigarea cu săgețile. Confirmarea manuală cu JAWS/NVDA după rebuild rămâne necesară.

## Scopul documentului

Acest document păstrează separat ceea ce este deja realizat, ceea ce este în lucru și ceea ce este doar planificat. O idee planificată nu este considerată o cerere de implementare până când utilizatorul nu o confirmă explicit.

## Realizat

- La 19 septembrie 2026 a fost implementată vizualizarea alternativă „WebReader” (redare HTML via WebView2) în Cititorul Orizont (`ArticleReaderWindow`), păstrând complet modul clasic Text și oferind comutare rapidă la cald prin combinația `Ctrl+Shift+F8`. Toate opțiunile meniului contextual (copiere, selectare totală, traducere completă prin Google Translate / DeepL etc.) sunt conservate în ambele moduri; verificarea manuală JAWS/NVDA rămâne necesară.
- La 19 septembrie 2026 a fost restructurată fereastra `Setări` (`SettingsWindow`) într-o interfață modernă și accesibilă organizată pe 7 categorii (General, Feeduri și actualizare, Cititor Orizont, Date și stocare, NewsBlur, Voce și sinteză, Inteligență artificială), complet navigabilă cu cititoarele de ecran JAWS/NVDA și tastatura (`Alt+C`). În categoria `Cititor Orizont` a fost adăugată selectarea modului implicit de citire (Text sau WebReader). Toate resursele au fost traduse în toate cele 8 limbi.
- Confirmare manuală la 19 septembrie 2026: utilizatorul a testat noile funcționalități și a confirmat că vizualizarea WebReader și fereastra de Setări structurată pe categorii sunt conforme așteptărilor.
- La 20 septembrie 2026 a fost verificat și restaurat complet footerul de atribuire la partajarea prin e-mail și WhatsApp din panoul ferestrei principale (`MainWindow`), aliniindu-l cu `ArticleReaderWindow` și `ArticleTranslationWindow`. A fost adăugat un rând liber distinct între corpul articolului și footer (`ArticleSharing.cs`), normalizând caracterele LF pentru WhatsApp și CRLF pentru mailto. Utilizatorul a confirmat funcționarea corectă și spațierea clară la partajare. Testele automate din `CoreSmoke` acoperă acum permanent generarea și protejarea footerului.
- La 20 septembrie 2026 au fost verificate descărcările publice ale versiunii 1.6.0 prin GitHub API: release-ul `v1.6.0` înregistrează 23 de descărcări (12 pentru arhiva portabilă `Orizont-RSS-1.6.0-win-x64.zip` și 11 pentru instalatorul `OrizontSetup.exe`). Totalul descărcărilor cumulate pe toate versiunile publice (`v1.5.3`, `v1.5.4`, `v1.6.0`) a atins 87 de descărcări.




- La 19 septembrie 2026 a fost reorganizat meniul `Căutare` din fereastra principală în 3 submeniuri logice și accesibile: `Căutare și filtrare articole` (`Caută în articole`, `Filtre articole`), `Descoperire feeduri noi` (`Caută feeduri după subiect`, `Găsește feeduri pe site`) și `Vizualizări rapide` (`Citește acum`, `Toate articolele necitite`, `Bibliotecă de notițe AI`). Toate comenzile de tastatură existente (`Ctrl+F`, `F3`, `Ctrl+Shift+F`, `Ctrl+4`, `Ctrl+Shift+U`) au fost păstrate neatinse la nivel de fereastră, iar denumirile celor 3 noi submeniuri au fost adăugate și traduse în toate cele 8 limbi ale aplicației.
- La 19 septembrie 2026 a fost implementat sistemul de verificare și actualizare automată de pe GitHub Releases (Opțiunea A): serviciul `UpdateCheckerService.cs` verifică API-ul GitHub Releases, `UpdateAvailableWindow.xaml` afișează versiunea nouă, notele de lansare și bara de progres, iar comanda din meniul Ajutor („Verifică actualizări aplicație...”) și bifa din Setări permit verificarea automată și la cerere.
- La 18 septembrie 2026 au fost mutate cele 8 fișiere HTML ale ghidului utilizatorului (`Ghid-utilizator-Orizont-RSS*.html`) din rădăcina proiectului în directorul dedicat `docs/user-guides/`. S-au actualizat MSBuild, `UserGuideLocator.cs` și scripturile de verificare din `tools/` pentru păstrarea copierii automate la compilare și funcționarea impecabilă la runtime.
- La 18 septembrie 2026 a fost eliminată citirea redundantă a titlului articolului prin `Say(...)` la selecție/focus pe articole, fiind furnizat în bara de stare contextul sintetizat al panoului (folder curent, feed, număr de articole necitite și citite, precum și indicatori de stare: Favorit, De citit mai târziu, Text complet disponibil).
- La 18 septembrie 2026 a fost configurată păstrarea și întoarcerea la ultima poziție a focusului între panouri la apăsarea tastei Escape: din cititorul Orizont se revine exact pe articolul citit, iar din lista de articole (`Articles`) se revine exact pe feedul selectat anterior în lista `Feeds`.
- La 18 septembrie 2026 a fost optimizată viteza de sincronizare și preluare a articolelor din NewsBlur prin ajustarea parametrilor de paginare (`maxPages = 5` la actualizări de rutină), eliminând descărcările lente de pagini istorice adânci.
- La 18 septembrie 2026 a fost implementat Modelul D de descoperire a feedurilor RSS pe subiecte: catalog local structurat pe categorii (sub 100 KB) combinat cu căutare live pe internet pentru feeduri de nișă (`TopicFeedSearchService.cs`, `FeedCatalog.json`, `DiscoverTopicWindow.xaml`).
- La 18 septembrie 2026 a fost configurată omiterea câmpului de căutare articole (`ArticleSearch`) din bucla de navigare secvențială cu tasta Tab prin `IsTabStop="False"`. Câmpul rămâne vizibil și accesibil prin comenzile rapide `Ctrl+F` și `F3`.
- La 18 septembrie 2026 a fost adăugată Regula 17 în [AGENTS.md](file:///c:/Users/grigo/Documents/ChatGPT/New%20project/Orizont%20RSS/AGENTS.md): orice solicitare a utilizatorului se rezolvă punctual, fără scanarea necerută a întregului proiect. Scanarea completă se efectuează doar la cererea expresă a utilizatorului sau cu avertizare prealabilă când se impune.
- La 18 septembrie 2026 a fost adăugată poziția articolului (`x din y`) în secvența de citire a articolelor pentru JAWS/NVDA, plasată exact după status (`Citit`/`Necitit`, favorit, de citit mai târziu) și titlu, urmată abia apoi de folder, sursă/feed, etichete și data publicării. Modificarea acoperă atât numele UI Automation (`Article.DisplayName`), cât și anunțurile dinamice de selecție și focalizare din `MainWindow.xaml.cs`. Verificările automate (`CoreSmoke` 128 verificări, `LocalizationSmoke` 120 verificări pe 8 limbi, `verify-localization.ps1 -RequireComplete`, `verify-user-guides.ps1`, `verify-text-encoding.ps1`, compilarea Release și `git diff --check`) au trecut cu 0 erori.
- La 17 septembrie 2026 a fost optimizată ordinea de citire a articolelor pentru JAWS/NVDA în lista de articole: statusul de citire (`Citit`/`Necitit`, favorit, de citit mai târziu) este citit primul, urmat de titlul articolului, iar detaliile de context (sursă/folder, data publicării, poziția în listă) sunt anunțate la final. Modificarea acoperă atât `Article.DisplayName` (numele UIA al elementului), cât și ordinea elementelor din șablonul de date `ListBox.ItemTemplate` și anunțurile de stare la selecție din `MainWindow.xaml.cs`. Verificările automate (`CoreSmoke` 128 verificări, `LocalizationSmoke`, `verify-localization.ps1 -RequireComplete`, `verify-user-guides.ps1`, `verify-text-encoding.ps1`, compilarea Release și `git diff --check`) au trecut cu 0 erori. În etapa respectivă nu fusese creată încă o distribuție.
- La 17 septembrie 2026 a fost finalizată Etapa 1 de optimizare structurală: fișierele au fost organizate modular din rădăcină în subdirectoare dedicate (`Views`, `Models`, `Services/Rss`, `Services/NewsBlur`, `Services/Speech`, `Services/Ai`, `Services/Content`, `Storage`, `Common`), păstrând `App.xaml` și `MainWindow.xaml` în rădăcină conform standardului WPF. Namespace-ul `CititorRSS.Jaws` a fost menținut neschimbat pentru a proteja integritatea referințelor și a XAML-ului. A fost restaurată cheia de dezabonare NewsBlur lipsă din `UiStrings.resx`, aducând inventarul la 1.191 de resurse sincronizate în toate cele opt limbi. Verificările automate (`CoreSmoke` 128 verificări, `LocalizationSmoke`, `EspeakSmoke`, `verify-localization.ps1 -RequireComplete`, `verify-user-guides.ps1`, `verify-text-encoding.ps1`, compilare Release cu installer și `git diff --check`) au trecut cu 0 erori. Distribuția locală 1.6.0 a fost creată ulterior, în aceeași zi, după actualizarea versiunii.
- La 16 septembrie 2026 au fost implementate optimizări esențiale de accesibilitate și robustețe: `StatusAnnouncer.cs` emite evenimente native UI Automation `RaiseNotificationEvent` (`ActionCompleted`, `ImportantMostRecent`) cu fallback pe `LiveRegionChanged`, asigurând recepția instantanee a mesajelor din bara de stare pe Windows 10/11 fără smulgerea focusului; `FocusFeeds()` și `FocusArticles()` din `MainWindow.xaml.cs` forțează explicit focusul direct pe elementul `ListBoxItem` selectat pentru a evita golurile de citire în JAWS/NVDA la comenzile rapide (`Ctrl+1`, `Ctrl+2`, `F6`); `RssReader.cs` a fost întărit cu parsare XML tolerantă la caractere de control, prioritizarea legăturilor Atom cu `rel="alternate"` și suport complet pentru fusurile orare textuale RFC 822 / 1123 (`GMT`, `UTC`, `EST`, `EDT`, `CET`, `CEST`, `EET`, etc.). Verificările automate `CoreSmoke` (128 verificări) și `LocalizationSmoke` au trecut cu 0 erori.
- La 15 septembrie 2026 a fost făcută o revizie de consolidare documentară și operațională: inventarul curent, limitele verificării manuale și starea publicării sunt consemnate explicit. A fost creată lista fixă de regresie manuală din `docs/MANUAL-REGRESSION-CHECKLIST.md`, pentru execuție separată cu JAWS 2026 și NVDA. Nu s-a modificat codul, configurația utilizatorului, arhiva de articole sau NewsBlur.
- Confirmare manuală JAWS 2026 la 15 septembrie 2026: scenariile de pornire, focalizare, maximizare/restaurare, liste, cititor, stări goale, căutare, meniuri contextuale, stări ale articolelor, voce, actualizare și bara de stare au funcționat conform așteptărilor. Verificarea vizuală a celor cinci teme de contrast rămâne deschisă deoarece necesită o persoană văzătoare; NVDA nu a fost retestat în această rundă.


- Sursa, tagul `v1.6.0` și Release-ul public sunt publicate pe GitHub. Sunt atașate cele opt assets pregătite: installerul specific `OrizontSetup-1.6.0.exe`, `OrizontSetup.exe`, arhiva portabilă `Orizont-RSS-1.6.0-win-x64.zip`, arhiva sursă `Orizont-RSS-1.6.0-source.zip` și fișierele lor SHA-256; GitHub mai afișează separat cele două arhive automate ale sursei. Hash-urile asseturilor pregătite corespund fișierelor locale.
- Pagina GitHub Pages este actualizată și publicată pentru versiunea 1.6.0 în română și în celelalte șapte limbi, inclusiv în metadatele SEO, cu linkurile de descărcare directă către noul pachet portabil și noul instalator. Pagina live a fost verificată.
- Sunt implementate feedurile RSS, folderele, actualizarea, filtrele, favoritele, lista „Mai târziu”, etichetele și curățarea duplicatelor.
- Sunt implementate cititorul integrat accesibil, citirea vocală, căutarea, copierea, partajarea, backupul și restaurarea.
- Partajarea prin e-mail și WhatsApp folosește acum un footer transparent și localizat: menționează că textul a fost preluat prin Orizont RSS, include linkul către pagina de prezentare și păstrează URL-ul sursei originale. Pentru textele traduse, footerul menționează serviciul efectiv folosit (DeepL sau Google Translate). Fereastra rezultatului Google Translate oferă și ea butoane de partajare pentru textul tradus; conținutul original rămâne neschimbat.
- Setările eSpeak NG oferă acum toate cele 104 variante incluse (inclusiv Ian, Mike2 și Reed), selectarea separată a limbii și reglarea înălțimii/intonației; alegerea variantei se păstrează și în backup.
- Sunt integrate Gemini, OpenAI, Mistral și DeepSeek; utilizatorul a confirmat Mistral, iar DeepSeek așteaptă testarea manuală cu cheia proprie. Traducerea DeepL rămâne o funcție separată, cu activare explicită.
- Traducerea Google Translate fără cheie API este disponibilă ca opțiune online separată în meniul AI și traducere al articolului. În Setări Inteligență artificială se pot alege limba-sursă (autodetectare implicită) și limba-țintă (limba interfeței implicită, sau o alegere explicită din 38 de limbi uzuale). Aplicația avertizează și cere confirmare înainte să trimită textul complet către endpointul web neoficial; rezultatul apare într-o fereastră accesibilă separată, iar originalul rămâne intact. Comanda este disponibilă în meniurile contextuale ale listei de articole, conținutului articolului din fereastra principală și cititorului Orizont. Preferințele de limbă se salvează și intră în backup, fără chei sau date sensibile. Instrucțiunea implicită permanentă a agentului este afișată în limba interfeței și rămâne stocată într-o formă canonică; textul personalizat nu este modificat. Această instrucțiune se aplică agentului AI, nu traducerii Google. Toate cele opt localizări și testele automate au trecut; utilizatorul a confirmat că meniul contextual din zona de conținut funcționează bine; testul din lista de articole și verificarea specifică JAWS/NVDA nu sunt încă confirmate. Nu a fost creată o distribuție.
- Înaintea traducerii DeepL sau Google Translate, aplicația folosește aceeași rezolvare a sursei: preferă `FullContent` deja curățat, dar dacă acesta conține indicii clare de chrome al paginii încearcă reîncărcarea și extracția lizibilă din elementul `article`/`main`; extractorul elimină etichete inline de publicitate, comentarii, oferte afiliate și blocuri editoriale în toate cele opt limbi ale interfeței. Aceeași curățare se aplică textului păstrat local înainte de afișarea în lista principală și în cititorul Orizont. Dacă pagina nu poate fi reîncărcată, folosește în siguranță conținutul RSS normalizat. Scopul este eliminarea reclamelor, meniurilor și elementelor HTML fără modificarea articolului original. Verificarea automată acoperă prioritatea, reextracția pentru chrome, boilerplate-ul multilingv, cache-ul local și fallbackul.
- Interfața este disponibilă în română, engleză, spaniolă, franceză, germană, portugheză, maghiară și italiană.
- Revizie concentrată a setărilor (14 septembrie 2026): denumirile setărilor aplicației, vocii și AI au fost verificate în toate limbile; mesajele Gemini/DeepL au fost uniformizate unde descriau inconsistent calea către setări. Testele verifică explicit etichetele meniului și titlurile ferestrelor. Textul bilingv exact „Configuración/Configuration” nu a fost găsit în resursele spaniole sau în XAML; utilizatorul a confirmat ulterior că forma engleză nu mai apare. Validatorul, buildul și smoke testele trec. Nu s-a creat distribuție.
- Mesajul pentru panoul gol „Conținut articol” a fost adus explicit deasupra TextBox-ului read-only prin `Panel.ZIndex=10`; apare când nu există conținut și dispare când conținutul este încărcat. Buildul și smoke testele trec; confirmarea manuală JAWS/NVDA rămâne necesară. Nu s-a creat distribuție.
- Confirmare manuală: utilizatorul a constatat că mesajul pentru panoul gol este anunțat în bara de stare. Textul nu este încă vizibil în fereastra propriu-zisă; această îmbunătățire vizuală rămâne opțională și separată.
- Evaluare curentă: bara de stare este bună și funcțională; afișarea mesajului în fereastra propriu-zisă poate fi îmbunătățită ulterior.
- La 13 septembrie 2026, auditul exhaustiv a corectat șirurile deteriorate din resursele germane, spaniole, franceze și portugheze, ghidurile localizate și istoricul vechi din `WORKLOG.md`; a eliminat 11 chei vechi/orfane din toate cele opt fișiere de resurse. Inventarul la audit era de 1.149 de chei în fiecare limbă și 1.070 de referințe UI detectate în C#/XAML. După ultimele completări, inventarul curent verificat este de 1.181 de chei în fiecare limbă și 1.100 de referințe UI. Verificarea completă a raportat zero chei lipsă/suplimentare/duplicate/goale, nepotriviri de formatare/termeni/structură, marcatori interni sau fragmente detectate de codare deteriorată. Validatorul de traduceri și smoke testele verifică aceste regresii; CI compilează și instalatorul. Rezultatele sunt doar locale; release-ul public 1.5.4 nu a fost modificat și nu s-a creat o distribuție nouă. Verificarea structurală nu înlocuiește revizia lingvistică umană sau verificarea manuală JAWS/NVDA.
- Panourile fără conținut relevant afișează mesaje distincte pentru lipsa feedurilor, lipsa selecției și filtre fără rezultate; mesajele dispar când există elemente/conținut afișat. Sunt anunțate ca regiuni live și incluse în numele accesibil al listelor și cititorului; șase formulări sunt traduse pentru toate cele opt limbi. Verificarea manuală JAWS/NVDA rămâne necesară.
- Selectarea unui folder dezactivează acum vizualizarea „Citește acum” restaurată anterior, astfel încât lista și numărul de articole să fie limitate la feedurile folderului.
- Regula de retenție pentru „Citește acum” este stabilită: articolele obișnuite respectă perioada configurată, iar favoritele și articolele „Mai târziu” rămân până la ștergerea manuală.
- Alertele sonore pentru actualizarea feedurilor sunt disponibile în Setări aplicație, cu opțiuni separate pentru finalizare reușită, articole noi și erori, plus buton de test și limitare a repetării fără articole noi.
- Direcția locală 1.6 este integrată: `Ctrl+Shift+U` afișează toate articolele necitite din toate feedurile, iar earcons se redau la schimbarea folderului și la capetele listelor Feeduri/Articole. Compilarea locală 1.6.0, în formă portabilă și installer offline, a fost creată la 17 septembrie 2026; publicarea rămâne neautorizată.
- Închiderea aplicației urmărește acum și sincronizarea manuală a articolelor/stărilor NewsBlur: îi cere anularea, așteaptă terminarea ei și abia apoi salvează și închide. Operațiile NewsBlur noi nu pornesc după începerea închiderii. Utilizatorul a confirmat că închiderea obișnuită funcționează; închiderea în timpul unei sincronizări NewsBlur active și anunțul JAWS rămân verificări manuale.
- Fereastra conversației AI are un meniu contextual accesibil, grupat pentru citire vocală, copiere, distribuire și continuarea conversației.
- Bara de stare a conversației AI emite acum evenimente live pentru cititoarele de ecran, inclusiv la schimbarea stării citirii și la maximizare/restaurare.
- Distribuția 1.5.3 pentru Windows x64 și arhiva sursă au fost generate și verificate la cererea expresă a utilizatorului.
- Verificările de compilare, localizare, voce și distribuție pentru versiunea stabilizată au fost finalizate anterior.
- Versiunea 1.5.4 include sincronizarea NewsBlur și îmbunătățiri de accesibilitate; mesajele noi au fost traduse și verificate în toate limbile.
- La 16 septembrie 2026, coada de dezabonare NewsBlur a fost întărită pentru URL-uri canonice: aliasul `www` și potrivirea unică a numelui pot lega un feed local de abonamentul remote echivalent, fără a uni automat căi diferite. Confirmarea dispariției folosește aceeași regulă, iar feedurile în așteptare nu sunt reimportate.
- Installerul local 1.5.4 este offline și include arhiva portabilă verificată; buildul 1.5.4 fără payload încorporat nu va cădea accidental la versiunea publică 1.5.3.

### Confirmarea adăugării feedurilor NewsBlur — implementată local la 16 septembrie 2026

După trimiterea unui feed local absent din NewsBlur, aplicația reîncarcă o singură dată indexul NewsBlur și asociază ID-ul numai dacă feedul reapare efectiv. Bara de stare raportează câte feeduri au fost confirmate și enumeră feedurile încă neconfirmate; nu retransmite automat feedurile și nu creează încercări speculative.

### Navigare alfabetică în lista Feeduri — implementată local la 16 septembrie 2026

Lista Feeduri este acum ordonată alfabetic după nume, cu folderul și URL-ul drept criterii secundare pentru o ordine stabilă. Cu lista Feeduri sau Articole focalizată, apăsarea unei litere selectează următorul feed, respectiv articol al cărui nume/titlu începe cu litera respectivă și revine circular la început, asemenea navigării rapide din Windows Explorer. Ordinea cronologică a articolelor rămâne neschimbată. Comenzile cu Ctrl/Alt/Windows și selecția multiplă nu sunt interceptate. A fost actualizat și textul de ajutor în toate cele opt limbi.

## În lucru acum

- Workflow-ul GitHub Actions compilează separat aplicația și instalatorul; sursele instalatorului nu mai intră accidental în proiectul aplicației principale.
- URL-ul principal GitHub Pages detectează limba preferată a browserului și redirecționează automat către una dintre cele opt pagini; pentru limbile nesuportate folosește engleza, iar paginile accesate explicit rămân stabile.
- Toate paginile publice precizează transparent că Orizont RSS a fost creat de Grigore Frișan în colaborare cu OpenAI Codex și oferă legătură către documentul complet de contribuții.
- Instalatorul autonom `OrizontSetup.exe` (și `OrizontSetup-1.6.0.exe`) pentru Windows x64 include toate bibliotecile native WPF încorporate, alegerea inițială a limbii (cu limba Windows preselectată), opțiune pentru pictogramă pe desktop și bară de stare live. Release-ul 1.6.0 este public; utilizatorul confirmă instalarea și verificarea installerului pe ambele calculatoare.
- Utilizatorul a confirmat că bara de stare și facilitățile Orizont funcționează; verificarea installerului 1.6.0 pe ambele calculatoare este închisă.
- Experimentul Android `OrizontRSSAndroid` este separat de proiectul Windows și este pus pe pauză.
- Localizarea maghiară (`hu-HU`) și italiană (`it-IT`) este implementată în aplicație, instalator, ghiduri și paginile GitHub Pages; verificarea automată pentru ambele limbi a trecut.
- Exemplele de lucru pentru feeduri sunt implementate: un feed demonstrativ local, disponibil fără internet, și un feed RSS online oficial pentru fiecare dintre cele opt limbi. Feedurile online sunt adăugate numai după verificarea faptului că răspund cu articole; feedul local este exclus din actualizările de rețea.
- Verificarea manuală din 12 septembrie a confirmat anunțarea articolelor din feedul demonstrativ local în JAWS; utilizatorul confirmă și că feedul de test este deja în lista de surse. Testarea fluxului românesc a găsit că vechiul host `rss.hotnews.ro` nu se rezolvă DNS; catalogul local a fost trecut la `https://hotnews.ro/feed`, care răspunde ca RSS. Actualizarea efectivă a feedului, focalizarea pe primul articol și eliminarea cu confirmare rămân de verificat manual.
- Pagina GitHub Pages are acum metadate SEO localizate pentru toate cele opt limbi: descriere, canonical, `hreflang`, Open Graph, Twitter Card și JSON-LD pentru site și aplicație. Au fost adăugate `sitemap.xml` și `robots.txt`, cu URL-uri publice absolute.
- Galeria publică folosește acum patru previzualizări demonstrative în limba engleză, aleasă ca limbă internațională comună; textul alternativ și descrierile rămân localizate pentru fiecare pagină.
- Manifestele WinGet pentru `Grifnas.OrizontRSS` au fost actualizate la versiunea 1.6.0 în PR-ul oficial `microsoft/winget-pkgs#431971` (commit `819cc8f04`). Setul include arhiva portabilă 1.6.0 cu hash-ul SHA-256 corespunzător (`980737F0B0A28F32267F5C28018DF5CA60C05E04788C632ABE1D3EF9D0059030`), notele de lansare și descrierile actualizate în `ro-RO` și `en-US`. Toate verificările locale `winget validate` au trecut cu succes, verificarea CLA este recunoscută, iar PR-ul se află în coada de aprobare a unui moderator comunitar Microsoft pentru admiterea pachetului în catalogul oficial WinGet. Instalarea din catalog și dezinstalarea non-administrator rămân de testat după fuzionarea PR-ului.
- Feedul Bistrițeanul a fost validat prin XML-ul primit, dar prototipul Android a primit 404. Nu se mai fac încercări speculative până la o decizie nouă și o metodă de diagnostic adecvată.
- Prima etapă NewsBlur este implementată local: fereastră accesibilă pentru autentificare cu utilizator/parolă, creare cont, deconectare și deschiderea site-ului oficial; sesiunea este protejată DPAPI, iar parola nu este salvată.
- OAuth NewsBlur este pregătit doar ca flux explicativ. Google, Facebook și alți furnizori nu sunt activați până la primirea unui client ID și secret aprobat de NewsBlur și confirmarea furnizorilor acceptați.
- Oglindirea structurii NewsBlur este implementată local în `Feeduri → Servicii externe → Sincronizează feedurile și folderele NewsBlur`. Setarea „Sincronizează feedurile și folderele NewsBlur la pornire” o controlează separat; sincronizarea periodică completă este controlată de opțiunea și intervalul automat. Feedurile noi, redenumirile și mutările se propagă în ambele sensuri; editarea adresei locale înlocuiește abonamentul remote la următoarea sincronizare. O ștergere locală confirmată se transmite către NewsBlur, iar un feed șters în NewsBlur este eliminat local împreună cu articolele lui, apoi dispare și de pe celelalte dispozitive la următoarea lor sincronizare. Conflictele concurente de nume/folder sunt amânate în fundal și pot fi rezolvate din comanda manuală. Înainte de orice modificare sau ștergere, răspunsurile OPML și feed-index trebuie să fie valide și să descrie aceeași mulțime de adrese; altfel operația se oprește fără schimbări. Ștergerea unui folder local mută feedurile în Neorganizate. Folderele goale nu au echivalent în modelul local.
- Sincronizarea bidirecțională a articolelor și stărilor este implementată local: articolele existente sunt asociate prin `story_hash`, adresă, identificator sau titlu și dată, iar articolele lipsă sunt importate din NewsBlur cu titlu, text disponibil, adresă, dată, starea citit și favorite și etichete. Prima rulare creează baza fără suprascrieri; rulările următoare pot prelua sau trimite citit/necitit, favorite și etichete. Conflictele sunt păstrate neschimbate; „Mai târziu”, notițele AI și ștergerea individuală a articolelor rămân locale.
- Primele două etape ale direcției aprobate sunt implementate local: Saved Stories/stelele NewsBlur pot fi mapate configurabil către Favorite, „Mai târziu” sau ambele, iar etichetele sunt sincronizate împreună cu starea salvată. Alegerea se găsește în Setări aplicație → Sincronizare NewsBlur. Parolele, cheile API, notițele AI și setările vocale rămân locale.
- Oglindirea bidirecțională completă a feedurilor/folderelor este implementată local: prima sincronizare a unui profil nou rămâne import unidirecțional confirmat din NewsBlur; ulterior oglindirea rulează la pornire și, dacă sincronizarea automată este activată, la intervalul configurat. Ștergerile confirmate local se propagă remote fără a cere o a doua confirmare, iar ștergerile remote sunt aplicate local numai după validarea concordanței OPML/feed-index. Conflictele de nume/folder sunt amânate în fundal și rămân rezolvabile manual. Pentru o adresă de feed editată local, abonamentul vechi intră în coada de dezabonare și noua adresă este adăugată. Folderele fără niciun feed nu pot fi oglindite deoarece modelul Orizont le deduce din feeduri. La sincronizarea manuală, dublurile locale sunt prezentate într-un dialog accesibil, cu feedurile și folderele lor; curățarea existentă se deschide numai la alegere explicită și cere confirmare separată. Duplicatele raportate de snapshotul NewsBlur sunt descrise separat, fără ștergere remote. Confirmările și conflictele NewsBlur folosesc acum dialoguri cu focalizare inițială explicită, navigare Tab și opțiune sigură implicită. Verificarea manuală cu JAWS/NVDA și contul NewsBlur rămâne necesară. Mesajele noi folosesc fallback românesc și trebuie traduse înaintea unei distribuții. Ștergerea individuală a articolelor rămâne exclusiv locală, deoarece API-ul NewsBlur nu documentează o operație corespunzătoare.
- Retenția locală este acum aplicată după încercarea de actualizare RSS chiar și când feedurile au erori; articolele obișnuite NewsBlur expirate nu sunt reimportate în Orizont. Articolele marcate salvate se importă conform mapării Favorite/Mai târziu și rămân protejate. Nicio ștergere individuală nu este trimisă către NewsBlur.
- La actualizarea manuală, la actualizarea de pornire și la intervalul automat configurat, Orizont încearcă acum mai întâi să preia articolele din NewsBlur. RSS direct este folosit pentru feedurile absente din NewsBlur sau pentru care cererea de articole eșuează; un răspuns NewsBlur valid fără articole nu declanșează fallback. Fără o sesiune NewsBlur utilizabilă, actualizarea RSS existentă rămâne sursa de rezervă. Feedurile, folderele și dezabonările nu sunt modificate de această rută automată. Verificarea manuală cu JAWS și cu o sesiune NewsBlur reală rămâne necesară.
- Inițializarea NewsBlur este acum unidirecțională pe un profil nou: prima sincronizare importă feedurile și folderele din NewsBlur, păstrează local feedurile neasociate și ignoră feedurile demonstrative; nu trimite feeduri și nu execută dezabonări. Marcajul de inițializare este local pentru profil/cont și nu se transferă prin backup. După importul salvat cu succes, sincronizările următoare sunt bidirecționale. Instalările care au deja o asociere NewsBlur verificată sunt recunoscute și continuă direct bidirecțional; sincronizarea articolelor/stărilor așteaptă inițializarea feedurilor și folderelor.
- Ștergerea unui folder în Orizont mută feedurile la categoria locală „Neorganizate”, mapată la feeduri NewsBlur de nivel superior. Sincronizarea trimite operația de mutare, nu dezabonare și nu folosește endpointul NewsBlur de ștergere a folderului, care dezabonează feedurile din acel folder. Ștergerea explicită a unui feed, inclusiv din „Neorganizate”, rămâne dezabonare separată cu confirmare. Feedurile demonstrative locale și online nu se sincronizează.
- Faza a doua este implementată local: redenumirea și mutarea feedurilor în ambele direcții folosesc o bază locală și păstrează conflictele neschimbate; există vizualizări pentru articole salvate, necitite și toate articolele NewsBlur, comandă pentru marcarea folderului selectat ca citit, iar textul complet poate fi cerut din NewsBlur înaintea fallbackului RSS.
- Setări aplicație → Sincronizare NewsBlur oferă două bife independente pentru sincronizarea feedurilor/folderelor și a articolelor/stărilor la pornire. Sincronizarea articolelor/stărilor așteaptă inițializarea structurală pe un profil nou; comenzile manuale rămân disponibile indiferent de aceste bife. Sincronizarea periodică completă se activează separat și folosește intervalul de 15, 30, 60 sau 180 de minute. Conflictele de nume/folder sunt amânate în fundal. Textele noi au fost traduse și verificate în toate cele opt limbi; verificarea JAWS/NVDA a noilor bife rămâne manuală.

### Curățarea duplicatelor și oglindirea NewsBlur — 12 septembrie 2026

- După o curățare reușită, Orizont pornește automat sincronizarea feedurilor și folderelor dacă NewsBlur este conectat. Dacă instrumentul de curățare a fost deschis din dialogul unei sincronizări deja în curs, sincronizarea existentă se reia cu lista curățată, fără o a doua rulare concurentă.
- Feedurile suprapuse eliminate prin alegere explicită intră în coada persistentă de dezabonare NewsBlur, rezolvată după ID sau adresă la sincronizare. Un feed păstrat cu aceeași adresă normalizată nu este dezabonat. Feedurile demonstrative sunt excluse.
- Inițializarea pe un profil nou rămâne unidirecțională: adresele din coada de ștergere sunt omise din importul local, dar nu sunt dezabonate remote în prima etapă; dezabonarea are loc la următoarea sincronizare bidirecțională.
- Verificări: build Release fără avertismente/erori; CoreSmoke 59 verificări; LocalizationSmoke trecut pentru toate cele opt limbi; `git diff --check` trecut cu avertismente informative LF→CRLF. Nu a fost lansată aplicația pe profilul utilizatorului și nu a fost folosită sesiunea NewsBlur reală; verificarea remote și JAWS/NVDA rămân manuale.
- Executabil local de test: `bin/Release/net8.0-windows/Orizont.exe` (necesită .NET 8 Desktop Runtime). Nu s-a creat distribuție și nu s-au schimbat versiunea publică, feedurile utilizatorului sau NewsBlur.

## Următorii pași propuși

1. Menținerea și verificarea proiectului Windows fără a schimba funcții stabile.
2. Rezolvarea numai a problemelor sau îmbunătățirilor cerute explicit.
3. Pentru orice modificare de accesibilitate, păstrarea navigării native cu tastatura și verificarea țintită cu cititoare de ecran.
4. Actualizarea acestui document și a `WORKLOG.md` după fiecare intervenție efectivă.
5. Crearea unei distribuții noi numai la cererea expresă a utilizatorului.

## Idei pentru mai târziu

- îmbunătățiri ale cititorului și ale navigării accesibile;
- extinderea testelor automate pentru colecții mari de articole;
- eventuală reluare a proiectului Android, numai după stabilirea unei strategii tehnice verificabile;
- funcții noi pentru partajare, traducere și conversații AI, dacă sunt solicitate.
- API-ul NewsBlur nu expune ștergerea individuală a articolelor; textele adăugate recent trebuie traduse și verificate în toate limbile înaintea unei distribuții.

Ideile din această secțiune nu autorizează implementarea și nu schimbă funcționalitatea existentă.

## Regula de interpretare

La reluarea proiectului, se continuă de aici. Nu se reiau experimente abandonate și nu se transformă o idee în implementare fără confirmarea utilizatorului.

## 2026-09-15 — Scheme de culori contrastante pentru vedere slabă

- Cerință aprobată: alegerea schemei de culori este prima opțiune din Setări aplicație.
- Implementare: selectorul oferă `Windows automat` (implicit, urmărește Contrast themes din Windows), `Negru pe alb`, `Alb pe negru`, `Negru pe galben` și `Galben pe albastru închis`. Alegerea se păstrează în setări și în backup și se aplică după Salvare, fără repornirea aplicației.
- Stilurile principale folosesc resurse semantice dinamice, iar schimbările temei Windows sunt reaplicate când este activ modul automat. Textul secundar nu mai folosește gri fix; inclusiv detaliile articolului respectă schema aleasă.
- Comportamente protejate: feedurile, articolele, navigarea cu tastatura, vocea, meniurile contextuale, sincronizarea NewsBlur și cheile API nu au fost schimbate.
- Localizare: cele opt resurse conțin noile etichete și mesajul explicativ; verificarea completă nu raportează chei lipsă sau suplimentare.
- Verificări: build Release reușit cu 0 erori; CoreSmoke trecut cu 97 verificări; LocalizationSmoke trecut cu 1.181 resurse și 1.100 șiruri UI; validatorul de localizare și `git diff --check` trecute.
- Verificare manuală rămasă: JAWS și NVDA trebuie folosite pentru a confirma că selectorul este primul control focalizat, că eticheta temei este anunțată și că textul/focusul rămân lizibile în toate cele cinci variante. Nu s-a creat distribuție și nu s-a modificat publicarea GitHub.
- Executabil local de test (framework-dependent; necesită .NET 8 Desktop Runtime): `bin/Release/net8.0-windows10.0.17763.0/Orizont.exe`.

## 2026-09-19 — Mod cititor dual (Text simplu și WebReader)

- Cerință aprobată: Adăugarea modului de vizualizare WebReader (cu WebView2) în fereastra Cititor Orizont (`ArticleReaderWindow`), păstrând totodată intact modul clasic de text simplu (`TextBox`).
- Mod implicit configurabil: Setări aplicație include grupul „Cititor Orizont” cu opțiunea „Mod implicit de afișare a articolelor” (`Text simplu accesibil` vs `WebReader`). În fereastra Cititor, modul se comută instantaneu prin `Ctrl+Shift+F8` sau din meniul `Cititor`.
- Accesibilitate și meniu contextual unificat: Ambele moduri împart același meniu contextual (`ReaderContextMenu`), accesibil cu `Shift+F10` sau tasta `Apps`. Meniul contextual implicit Chromium este anulat. Opțiunile de traducere Google Translate, DeepL, funcțiile AI, citirea vocală (F9) și partajarea funcționează identic, preluând selecția curentă sau textul integral al articolului.
- Navigare sigură: Linkurile apăsate în WebReader sunt delegate browserului extern prestabilit; navigarea în cititor rămâne pe articol.
- Localizare completă: Resursele din toate cele opt limbi (`ro-RO`, `en-US`, `es-ES`, `fr-FR`, `de-DE`, `pt-BR`, `hu-HU`, `it-IT`) au fost actualizate și verificate fără erori sau mojibake.
- Verificare manuală: Utilizatorul a confirmat funcționarea noii opțiuni WebReader și utilitatea acesteia ca alternativă de citire.
- Executabil local de test (framework-dependent; necesită .NET 8 Desktop Runtime și WebView2 Runtime): `bin/Release/net8.0-windows10.0.17763.0/Orizont.exe`.

## Strategie și propuneri de promovare Orizont RSS

Puncte forte diferențiatoare ale Orizont RSS (Unique Value Propositions):
- Accesibilitate nativă completă (tastatură, JAWS, NVDA, Narator, live regions UIA, eSpeak NG cu 104 variante + SAPI).
- Mod de citire dual (Text simplu rapid + WebReader WebView2 fără reclame).
- Confidențialitate și independență (stocare locală, fără telemetrie, sincronizare opțională NewsBlur).
- Traducere completă integrată (Google Translate fără cheie API / DeepL) și catalog de feeduri pe domenii.
- Interfață, ghiduri și pagini web în 8 limbi.

Canale de promovare și acțiuni identificate:

1. Comunități de accesibilitate și persoane cu deficiențe de vedere:
   - România: forumul și comunitatea Pontes, grupurile Asociației Nevăzătorilor din România (ANR), grupuri de Facebook/WhatsApp/Telegram de tehnologie asistivă.
   - Prezentări / podcasturi audio tematice (10-15 minute): demonstrație de navigare rapidă, citire vocală, WebReader și traducere.
   - Internațional: Reddit `r/Blind`, platforme specializate ([Blind Bargains](https://www.blindbargains.com/), [The Accessible World](https://theaccessibleworld.org/)), liste de discuții NVDA (groups.io), Mastodon (`#Accessibility`, `#a11y`, `#ScreenReader`, `#NVDA`, `#JAWS`).

2. Distribuție tehnică pe Windows:
   - Windows Package Manager (`winget`): pachet `winget install Grifnas.OrizontRSS` în depozitul oficial `microsoft/winget-pkgs`.
   - AlternativeTo ([alternativeto.net](https://alternativeto.net/)): profil Orizont RSS ca alternativă gratuită și accesibilă la Feedly, Inoreader, Thunderbird, QuiteRSS.
   - Directoare de software curate: Softpedia (certificare „100% Free / Clean”) și MajorGeeks.

3. Comunități RSS / Open Source:
   - Reddit: `r/rss`, `r/software`, `r/windows`, `r/opensource`.
   - GitHub: includere în liste de tip `awesome-rss` și liste de tehnologie asistivă.
   - Hacker News: postare „Show HN: Orizont RSS – Fast, accessible desktop RSS reader for Windows with dual text/web modes”.

4. Conținut demonstrativ practic:
   - Înregistrări audio/video scurte (3-5 minute) arătând viteza tastaturii, comutarea `Ctrl+Shift+F8`, citirea cu JAWS/NVDA și traducerea.
   - Articol pe blog/platforme tech (Medium, Dev.to) despre arhitectura de accesibilitate (UI Automation, regiuni live, eSpeak NG).

5. Mecanism organic integrat în aplicație (buclă virală prin partajare):
   - Partajarea articolelor și a traducerilor prin WhatsApp și e-mail include automat footerul transparent și etic: menționează preluarea prin Orizont RSS cu link direct către pagina oficială (`https://grifnas.github.io/OrizontRSS/`), indică dacă este o traducere automată (Google Translate / DeepL) și include sursa originală a articolului.
   - Fiecare distribuire realizată de utilizatori către prieteni, familie sau grupuri funcționează ca o recomandare directă, dovedind practic utilitatea aplicației.

6. Pași imediați recomandați la decizia utilizatorului:
   - Crearea paginii pe AlternativeTo.net.
   - Postare introductivă pe grupurile românești de tehnologie asistivă (Pontes / ANR).
   - Generarea și trimiterea manifestului actualizat în `winget-pkgs`.
