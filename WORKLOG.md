# Jurnalul intervențiilor Orizont RSS

## 2026-12-12 — Buton „Mai multe articole” și Ctrl+Shift+M (necomis, de testat)

- Cerere: un buton „Mai multe”, ca la YouTube, cu aceeași combinație de taste, valabil și în celelalte ferestre cu buton de tip „Mai multe”.
- Modificat: `MainWindow.xaml` (buton „Mai multe articole” în panoul Articole, sub filtre); `Services/Content/ShortcutBindings.cs` (comanda `LoadMore`, implicit Ctrl+Shift+M, configurabilă); `MainWindow.xaml.cs` (comanda încarcă articolele din feedul selectat); `Views/YouTubeSearchWindow.xaml.cs` și `Views/YouTubeChannelVideosWindow.xaml.cs` (aceeași combinație apasă „Mai multe rezultate” din fereastră); `Resources/UiStrings*.resx` (textul butonului și ajutorul, în cele opt limbi); `tests/ShortcutsSmoke/Program.cs` (24 de comenzi).
- Verificat: `verify-source.ps1 -Mode Full` trecut; ShortcutsSmoke 107 verificări; localizare 1752 resurse. Neverificat în aplicație și cu JAWS.
- Pentru feedul paginat, comanda este aceeași ca meniul Feeduri; în ferestrele YouTube, comanda este „Mai multe rezultate”.

## 2026-12-12 — Mai multe articole din feedurile paginate (necomis, de testat)

- Cerere: feedul `thehaikufoundation.org/category/features/moon-and-finger/feed/` dă doar 10 articole. Verificat: pagina 1 are 10 articole, fără link „pagina următoare”, dar `?paged=2` întoarce alte articole, iar titlul spune „Page 2 of 3”.
- Modificat: `Models/Models.cs` (`Feed.NextFeedPage`, implicit 2; 0 când feedul nu mai are ce aduce); `Services/Rss/RssReader.cs` (`LoadPageAsync`: adaugă `paged=N` la adresă); `MainWindow.Refresh.cs` (`LoadMoreArticlesAsync`: îmbină pagina cu aceeași logică de la actualizare, aduce articolele noi și oprește paginarea la o pagină goală, fără articole noi sau la 404); `MainWindow.xaml` (intrarea „Încarcă mai multe articole din feedul selectat” în meniul Feeduri); `Resources/UiStrings*.resx` (cinci texte noi, în cele opt limbi).
- Verificat: `verify-source.ps1 -Mode Full` trecut; localizare 1750 de resurse. Neverificat: comanda din aplicație și comportamentul cu JAWS.
- De știut: paginarea merge pe feeduri WordPress (`?paged=N`). Pentru feedurile fără această convenție, prima încercare va primi o pagină identică sau 404 și paginarea se oprește.

## 2026-12-01 — Căutare YouTube după URL direct

- Îmbunătățire cerută: când se introduce URL-ul unui videoclip, aplicația solicită titlul prin endpointul public oEmbed YouTube, fără cheie API. Titlul real apare în lista de rezultate și este accesibil numelui elementului; dacă solicitarea eșuează ori nu există titlu, rămâne mesajul generic, iar videoclipul poate fi deschis în continuare.
- Verificare suplimentară: CoreSmoke 374 verificări; validarea rapidă `verify-source.ps1 -Mode Quick -NoRestore` a trecut, inclusiv WorkflowSmoke 157, RulesSmoke 42, ShortcutsSmoke 103, AiProviderSmoke 76 și localizarea/codarea completă. Testul verifică URL-ul oEmbed și decodarea titlului. Confirmat de utilizator cu JAWS 2026: titlul real al videoclipului introdus prin URL se afișează corect.
- Cerere confirmată: câmpul din fereastra „Caută pe YouTube” acceptă atât cuvinte-cheie, cât și URL-uri directe pentru videoclipuri, playlisturi și canale.
- Implementare: `YouTubeLinkParser` detectează domenii YouTube permise, normalizează linkuri `watch`, `youtu.be`, `shorts`, `live`, `embed`, `playlist`, `channel/UC...`, `@handle`, vechile rute `/c/` și `/user/`, precum și fluxurile RSS YouTube cu `channel_id` sau `playlist_id`. Un URL necunoscut nu este trimis ca termen de căutare; se oferă un mesaj explicativ. Textul obișnuit păstrează căutarea actuală.
- Comportament: selectorul trece automat la tipul recunoscut. Videoclipul devine un rezultat direct, cu comenzile existente de deschidere în Orizont/browser. Pentru playlisturi și canale, aplicația construiește feedul RSS, încearcă verificarea lui și permite abonarea numai dacă feedul are articole. Handle-ul de canal este rezolvat din pagina publică YouTube, cu pagina canonică și titlul canalului; dacă verificarea RSS eșuează, candidatul rămâne disponibil pentru reîncercare.
- Accesibilitate/localizare: numele, HelpText-ul câmpului, mesajele de detectare și de eroare sunt localizate în română, engleză, spaniolă, franceză, germană, maghiară, italiană și portugheză braziliană. Confirmare practică a utilizatorului cu JAWS 2026: introducerea unui URL YouTube în câmpul de căutare funcționează.
- Fișiere atinse: `Services/Rss/YouTubeLinkParser.cs`, `Services/Rss/YouTubeDirectLinkService.cs`, `Services/Rss/YouTubeChannelSearchService.cs`, `Views/YouTubeSearchWindow.xaml(.cs)`, toate cele opt `Resources/UiStrings*.resx`, `tests/CoreSmoke/Program.cs`, `WORKLOG.md`, `docs/PROJECT-STATUS.md`, `docs/ROADMAP.md`.
- Verificare finală: `verify-source.ps1 -Mode Quick -NoRestore` trecut; compilare fără avertismente sau erori; CoreSmoke 372, WorkflowSmoke 157/157, RulesSmoke 42, ShortcutsSmoke 103, AiProviderSmoke 76, LocalizationSmoke 1.745 resurse și 1.528 texte UI sursă, verificarea calității traducerilor 12.215 valori / 29 ferestre / 6.636 texte vizibile sau accesibile în șapte limbi, eSpeak NG 132 voci / 104 variante; validatoarele de localizare, ghiduri, codare și consistență au trecut. Nu s-a creat distribuție, arhivă, tag sau release; 1.6.9 rămâne versiunea publicată.
- Executabil de test în locația standard: `bin/Release/net8.0-windows10.0.17763.0/Orizont.exe`. Confirmarea cu JAWS 2026 este înregistrată; nu se pretinde aici verificarea separată a fiecărui format special de URL.

## 2026-11-20 — Actualizarea la 1.6.9 confirmată de utilizator

- Confirmat de utilizator: actualizarea din fereastra „Actualizare disponibilă” a instalat 1.6.9, iar installerul funcționează conform așteptărilor.
- Rămân de verificat: dezinstalarea și refuzul folderelor nesigure, cu JAWS. Acceptările A02, A07, A09 și A11 rămân deschise.

## 2026-11-20 — Lista limbii țintă DeepL din Setări (necomis, de testat cu JAWS)

- Lista avea aceeași construcție ca lista veche din transcript: `ComboBoxItem` construite în cod. Acum conține texte simple, iar codurile stau în paralel, după index (`_deepLTargetCodes`).
- Numele afișate vin din `DeepLConnection.TargetDisplayName`, mutat din fereastra de transcript: numele în limba interfeței, cu numele nativ în paranteză. Testul de localizare respingea „Română” ca text netradus în listă.
- Neatinse, aceeași construcție: listele Google Translate din Setări (sursă și țintă). De retestat și de reparat după același model, dacă e nevoie.
- Verificat: `verify-source.ps1 -Mode Full` trecut.

## 2026-11-20 — Opțiuni notate pentru mai târziu (nu prioritare)

- Notate în `docs/ROADMAP.md`, la secțiunea „Opțiuni posibile, nefiind prioritare”: marcaje cu timp și linkuri (varianta A), redarea doar a secvenței în playerul oficial (varianta B). Excluse: descărcarea fluxului video sau audio.

## 2026-11-20 — Salvarea fragmentului din transcript: retrasă

- Cerere inițială înțeleasă greșit: utilizatorul voia secvențe din videoclip, nu din transcript. Funcția care salva un fragment din transcript a fost scoasă din cod, din XAML și din resurse; nu a rămas nimic din ea.
- Verificat după scoatere: `verify-source.ps1 -Mode Full` trecut.

## 2026-11-20 — Audit de accesibilitate (Codex): primele două puncte (necomis, de testat cu JAWS)

- Verificat în cod: Delete era tratat de fereastra principală înainte de lista de foldere, deci putea șterge un folder cu lista deschisă; Escape era interceptat de fereastră (oprire actualizare, AI sau voce) înainte de listă. Corectat: cu o `ComboBox` deschisă focalizată, `Window_PreviewKeyDown` nu mai tratează Escape și Delete.
- Anunțul de selecție (`ComboBoxSelectionAnnouncer`) se emite acum numai dacă focalizarea este încă pe control, lista e închisă și valoarea afișată este încă cea anunțată.
- Instrucțiunea despre Tab din feeduri: decizia (varianta A, aleasă de utilizator) este corectarea textului. Propoziția „Tab trece la căutarea din Articole” a fost scoasă din ajutorul listei de feeduri, din XAML și din cele opt limbi. Ordinea Tab rămâne neschimbată; căutarea se ajunge prin meniu, `Ctrl+F` sau `F3`.
- Verificat: `verify-source.ps1 -Mode Full` trecut. Neverificat cu JAWS.

## 2026-11-19 — Anunț la schimbarea selecției: confirmat o singură dată de utilizator

- Confirmat de utilizator: notificarea anunță limba o singură dată la fiecare săgeată, fără dublare.
- Rămâne de înțeles cauza primară: nu s-a stabilit dacă problema era nemodalitatea ferestrei sau altceva. Notificarea rezolvă simptomul.

## 2026-11-19 — Butonul Închide din fereastra de transcript (necomis)

- Constatat de utilizator: butonul „Închide” nu funcționa cu clic; doar Escape închidea fereastra. Cauză: butonul avea `IsCancel="True"` fără handler de clic, deci Escape era singura cale.
- Modificat: `Views/YouTubeTranscriptWindow.xaml` (`Click="Close_Click"`) și `Views/YouTubeTranscriptWindow.xaml.cs` (`Close_Click` închide fereastra).
- Verificat: `verify-source.ps1 -Mode Full` trecut. Confirmat de utilizator: butonul funcționează cu clic.

## 2026-11-19 — Anunț explicit la schimbarea selecției în listele din transcript (necomis, de retestat)

- Constatat de utilizator: nici după trecerea la texte simple, JAWS nu anunța limba la săgeți, în ambele liste ale ferestrei de transcript.
- Standard: tipul de control ComboBox din UI Automation cere modelul ExpandCollapse și evenimentul de schimbare a valorii, dacă lista expune valoarea; o schimbare de selecție trebuie semnalată cititorului de ecran.
- Diferență găsită: fereastra de transcript se deschide nemodal (`Show`) din player, care conține WebView2; căutarea YouTube, unde lista merge, se deschide modal (`ShowDialog`). Cauza exactă nu este dovedită.
- Modificat: `Common/ComboBoxSelectionAnnouncer.cs`, nou: la o schimbare de selecție de la tastatură, cu lista închisă, ridică notificarea UIA (`RaiseNotificationEvent`) cu textul ales, ca bara de stare, pe care JAWS o citește. Atașat la „Limbă transcript” și „Limba țintă a traducerii”.
- Verificat: `verify-source.ps1 -Mode Full` trecut. De retestat cu JAWS; poate apărea dublarea anunțului dacă JAWS citește și singur.

## 2026-11-19 — Lista limbii țintă: JAWS nu anunța limba la săgeți (necomis, de retestat)

- Constatat de utilizator: traducerea funcționează cu DeepL și cu AI, iar limbile apar în listă, dar trecerea cu săgețile era tăcută; JAWS citea limba doar cu Insert+săgeată.
- Prima încercare (obiecte cu `ToString` și `ItemContainerStyle` cu `AutomationProperties.Name`) nu a schimbat nimic, confirmat de utilizator. Nici lista „Limbă transcript”, construită la fel, nu era citită corect.
- Model care funcționează, după utilizator: lista „Tip căutare” din căutarea YouTube, care conține doar texte simple, fără stil de accesibilitate pe elemente.
- Modificat: ambele liste din fereastra de transcript conțin acum doar textul afișat. Pistele de subtitrare și codurile limbilor țintă stau în liste paralele (`_tracks`, `_translationTargetCodes`), după indexul selectat. Stilurile `ItemContainerStyle` au fost scoase. Limbile țintă se afișează ca în lista Google Translate: numele în limba interfeței, cu numele nativ în paranteză (testul de localizare respingea „Română” ca text netradus).
- De observat: lista limbii țintă DeepL din Setări folosește tot `ComboBoxItem` construite în cod și poate avea aceeași problemă. Neschimbată.
- Verificat: `verify-source.ps1 -Mode Full` trecut. De retestat cu JAWS.

## 2026-11-19 — Limba țintă a traducerii transcriptului (necomis)

- Cerere: o listă pentru alegerea limbii țintă, ca traducerea să nu fie obligatoriu în limba interfeței.
- Modificat: `Views/YouTubeTranscriptWindow.xaml` (lista „Limba țintă a traducerii”, înaintea butonului „Traducere”); `Views/YouTubeTranscriptWindow.xaml.cs` (lista conține „Limba interfeței aplicației” și cele 28 de limbi DeepL, ca în Setări; pornește de la limba țintă DeepL din Setări; DeepL primește codul limbii alese, iar furnizorul AI primește numele ei); `Resources/UiStrings*.resx` (eticheta nouă și o cerere AI care numește limba țintă, în cele opt limbi; cererea veche, „în limba interfeței”, a fost scoasă).
- Verificat: `verify-source.ps1 -Mode Full` trecut; localizare 1732 de resurse, fără lipsuri. Neverificat cu JAWS și fără o traducere reală într-o limbă aleasă.

## 2026-11-19 — Traducerea transcriptului cu AI confirmată de utilizator

- Confirmat de utilizator: butonul „Traducere” → „Cu furnizorul AI implicit” din fereastra de transcript traduce transcriptul. Traducerea cu DeepL nu a fost încă verificată.

## 2026-11-18 — Ctrl+Alt+V și Ctrl+Alt+Y confirmate de utilizator

- Confirmat de utilizator: ambele scurtături funcționează. Ctrl+Alt+V deschide lista videoclipurilor canalului YouTube, iar Ctrl+Alt+Y deschide dialogul de căutare YouTube.

## 2026-11-18 — Ctrl+Alt+Y pentru căutarea pe YouTube (necomis)

- Cerere: Ctrl+Alt+Y să deschidă dialogul de căutare YouTube, cu lista tipurilor de căutare (canale, playlisturi, videoclipuri).
- Modificat: `MainWindow.xaml` (meniul Descoperire feeduri noi → „Caută pe YouTube”, cu Ctrl+Alt+Y); `MainWindow.xaml.cs` (`YouTubeSearchDialog_Click` deschide `YouTubeSearchWindow` direct; adăugarea unui canal sau playlist ales folosește aceeași cale ca „Caută feeduri după subiect”, extrasă în `AddDiscoveredFeedAsync`); `Services/Content/ShortcutBindings.cs` (comanda `YouTubeSearch`, configurabilă); `tests/ShortcutsSmoke/Program.cs` (23 de comenzi). Fără texte noi: „Caută pe YouTube” era deja tradus.
- Comportament: focusul pornește în câmpul de cuvinte, ca înainte; lista tipului de căutare este la Tab. Vizionarea videoclipurilor nu este blocată în timpul unei actualizări; numai adăugarea unui feed este.
- Verificat: `verify-source.ps1 -Mode Full` trecut; ShortcutsSmoke 103 verificări; WorkflowSmoke 157/157. Neverificat cu JAWS.

## 2026-11-18 — Ctrl+Alt+V pentru videoclipurile canalului YouTube (necomis)

- Cerere: o combinație de taste pentru „Vezi toate videoclipurile canalului YouTube”, de exemplu Ctrl+Alt+V.
- Modificat: `Services/Content/ShortcutBindings.cs` (comanda nouă `ChannelVideos`, implicit Ctrl+Alt+V, configurabilă ca celelalte); `MainWindow.xaml.cs` (comanda este tratată în fereastra principală); `MainWindow.xaml` (meniul Feeduri → Organizare arată Ctrl+Alt+V); `tests/ShortcutsSmoke/Program.cs` (22 de comenzi și verificarea combinației implicite). Numele comenzii folosește textul de meniu existent, deja tradus.
- Verificat: `verify-source.ps1 -Mode Full` trecut; ShortcutsSmoke 99 de verificări.
- Neverificat cu JAWS. Ghidurile de utilizator nu menționează încă scurtătura.

## 2026-11-18 — Lista videoclipurilor canalului în limba interfeței (necomis)

- Constatat de utilizator: titlurile din „Vezi toate videoclipurile canalului YouTube” apăreau în engleză. Cauza: `YouTubeChannelVideosService` cerea fix `hl=en`, atât la prima pagină, cât și la paginile următoare, din commitul `8a1c380`. Căutarea video folosea deja limba interfeței.
- Modificat: `Services/Rss/YouTubeChannelVideosService.cs` primește limba (`FirstPageAsync` și `NextPageAsync`), cu engleza ca rezervă; `Views/YouTubeChannelVideosWindow.xaml.cs` trimite limba interfeței, ca fereastra de căutare.
- Limită: YouTube arată titlul în limba cerută doar dacă autorul canalului a pus o traducere; altfel rămâne titlul original.
- Verificat: build fără erori și fără avertismente; `verify-source.ps1 -Mode Full` trecut. Neverificat pe un canal real, cu JAWS.

## 2026-11-18 — Buton „Traducere” cu submeniu în fereastra de transcript (necomis)

- Cerere: renunțarea la butonul de încărcare a limbilor; în locul lui, un buton de traducere cu submeniu: DeepL și furnizorul AI implicit din setări.
- Modificat: `Views/YouTubeTranscriptWindow.xaml` (butonul „Traducere” cu meniul „Traduce cu DeepL” și „Cu furnizorul AI implicit”); `Views/YouTubeTranscriptWindow.xaml.cs` (traducerea transcriptului; setările se citesc din `FeedStore`, cheile se decriptează cu `SecretProtector`, ca în fereastra principală); `Resources/UiStrings*.resx` (șapte texte noi, în cele opt limbi). Încărcarea limbilor a fost anulată și nu mai există în cod.
- Comportament: traducerea înlocuiește textul transcriptului din fereastră; după traducere se poate copia sau salva. Dacă DeepL sau furnizorul AI nu sunt activate, sau lipsește cheia, fereastra afișează mesajul corespunzător.
- Verificat: build fără erori și fără avertismente; `verify-localization.ps1 -RequireComplete` trecut (1731 de chei, fără lipsuri); `verify-source.ps1 -Mode Full` trecut.
- Neverificat: traducerea reală cu DeepL sau cu un furnizor AI, și comportamentul cu JAWS.

## 2026-11-15 — Confirmări după publicarea v1.6.8 (confirmate de utilizator)

- Instalarea cu installerul 1.6.8 a reușit, cu JAWS.
- Actualizarea din 1.6.4 prin fereastra „Actualizare disponibilă” a descărcat și instalat 1.6.8. Butoanele sunt dezactivate în timpul descărcării, ca de obicei.
- Rămân de verificat: dezinstalarea și refuzul folderelor nesigure. Copia de test `bin\Test-1.6.6` a fost ștearsă.
- Nelucrat: trimiterea manifestelor WinGet 1.6.8, acceptările A02, A07, A09 și A11.

## 2026-11-15 — Publicarea v1.6.8, la cererea expresă a utilizatorului

- Push la commiturile locale pe `main` (până la `e801ae9`). Tagul `v1.6.8` pe `b4f5f95`, commitul din care s-au construit pachetele și hash-ul instalatorului. Release-ul GitHub `v1.6.8` cu installerul offline, arhiva portabilă, arhiva sursă și cele trei fișiere `.sha256`. Digest-urile GitHub coincid cu cele locale.
- Corpul release-ului este textul public din notele 1.6.8, fără „candidat” sau „nepublicat”. Asta este textul pe care verificarea de actualizări îl afișează utilizatorilor, din câmpul `body` al release-ului.
- Abatere: `RELEASE-NOTES-1.6.8.md` din arbore a fost actualizat la starea publicată, dar copia din pachete (instalator și ZIP) spune încă „candidat”. Se corectează la următoarea versiune.
- După publicare: `RELEASE-STATUS.json` la 1.6.8; pagini și ghiduri la 1.6.8 (linkurile `releases/latest` funcționează acum); README, CHANGELOG și PUBLICATION la 1.6.8; notele și manifestele WinGet 1.6.7 scoase din arbore (istoric în Git și pe GitHub); manifestele 1.6.8 rămân nesubmise.
- Instalatorul 1.6.8 nu a fost verificat cu JAWS (instalare, dezinstalare, folder nesigur). Acceptările A02, A07, A09 și A11 rămân deschise.
- Verificat: `verify-release-consistency.ps1` și `verify-source.ps1 -Mode Full` trecute după modificările de publicare.

## 2026-11-15 — Caseta notelor: AcceptsReturn confirmat cu JAWS (necomis)

- Confirmat de utilizator, în copia de test: notele din „Actualizare disponibilă” se citesc acum rând cu rând cu săgețile. Ipoteza despre `AcceptsReturn="True"` s-a confirmat.
- Copia de test (`bin\Test-1.6.6`, compilată cu versiunea 1.6.6 doar pentru a deschide fereastra) a fost ștearsă. Executabilul principal de 1.6.7 nu a fost atins.
- Notele 1.6.7 publicate (`CHANGELOG.md` linia 13, `RELEASE-NOTES-1.6.7.md` linia 21) afirmă că notele se citeau rând cu rând. Asta nu era adevărat pentru 1.6.7, iar remediul este doar în sursă. Textul publicat nu l-am modificat; de corectat în notele versiunii următoare.
- Modificarea (`Views/UpdateAvailableWindow.xaml`, un atribut) este necomisă.

## 2026-11-15 — Caseta notelor: AcceptsReturn pentru JAWS (necomis, de testat)

- Ipoteză: caseta `ReleaseNotesTextBox` din `Views/UpdateAvailableWindow.xaml` era singura casetă numai citire multi-linie fără `AcceptsReturn="True"`. JAWS ar putea-o vedea ca pe un câmp cu un singur rând. Celelalte casete numai citire, citite corect, au atributul, iar stilul `ReadOnlyDocumentStyle` îl setează implicit.
- Modificat: un atribut în XAML, `AcceptsReturn="True"`. Nu s-a schimbat niciun text și nu s-au adăugat șiruri noi.
- Verificat: `dotnet build` fără erori și fără avertismente; `verify-localization.ps1 -RequireComplete` trecut.
- De testat de utilizator, în versiunea de test: săgețile în caseta notelor din „Actualizare disponibilă”. Dacă JAWS citește rând cu rând, ipoteza se confirmă; dacă nu, cauza rămâne deschisă.
- Nu s-a modificat nicio notă publicată.

## 2026-11-15 — Verificare JAWS: fereastra de actualizare nu citește rând cu rând (constatat de utilizator)

- Constatat de utilizator, în versiunea de test: notele din „Actualizare disponibilă” tot se citesc ca un singur rând, la fel ca în 1.6.6 și 1.6.7. Remediul din 8 noiembrie (`NormalizeLineEndings` și `IsReadOnlyCaretVisible`) nu a rezolvat problema pentru JAWS.
- Afirmația din `CHANGELOG.md` (linia 13) și din `RELEASE-NOTES-1.6.7.md` (linia 21), că notele se citesc rând cu rând cu săgețile, este nevalidată de o probă JAWS și este contrazisă de această constatare. Nu a fost modificată, pentru că face parte din notele publicate pentru 1.6.7 pe GitHub; decizia de a corecta notele este a utilizatorului.
- Cauza nu este identificată. Nu am schimbat codul în această etapă.
- Lista canalului afișează câte 30 de videoclipuri pe tranșă, probabil dimensiunea paginii de la YouTube; „Mai multe rezultate” încarcă tranșa următoare. Nu am verificat cifra în cod.

## 2026-11-15 — Pachete 1.6.8 construite local (fără tag, fără publicare, fără push)

- Cerere explicită: construirea pachetelor 1.6.8 local. Nu s-a creat tag, nu s-a publicat nimic, nu s-a făcut push, nu s-a atins WinGet.
- Commituri locale: `fc68402` (pregătirea) și `b4f5f95` (adresa și hash-ul instalatorului 1.6.8). Aplicația din pachete este construită din codul comun celor două; `b4f5f95` schimbă doar instalatorul.
- Aplicația: `dotnet publish` autonom, `bin\Release\distribution-1.6.8`; `verify-distribution.ps1` complet, 444 fișiere eSpeak, versiunea 1.6.8.0.
- Pachete, copiate și în `bin\Release`, unde le cere `verify-release-consistency.ps1`:
  - `Orizont-RSS-1.6.8-win-x64.zip`, 91 190 374 octeți, SHA-256 `91018D157A14C004EDFE7F7AB69DB707DE94D58DAA9413652FE8AB099A73EDEE`, 998 de intrări, `Orizont.exe` la rădăcină.
  - `Orizont-RSS-1.6.8-source.zip`, 14 723 901 octeți, SHA-256 `19DE01BA81180D6E46ED8A5745511DEAAF6C4222CE8FF9CA1E7BD37188BDCBB4`, din `git archive` la `b4f5f95`.
  - `OrizontSetup-1.6.8.exe`, 252 988 901 octeți, SHA-256 `147624A9042E744503695A7E8969ADB8D3DBCF8D930EAC18020DB4E55EBAD7C1`, cu arhiva portabilă încorporată, versiunea de produs 1.6.8.
  - Fiecare are fișierul `.sha256` alături.
- Registru: `docs/RELEASE-STATUS.json` are candidatul 1.6.8 în `distribution-prepared`, cu numele pachetelor și al sidecar-urilor. `verify-release-consistency.ps1` trece.
- Verificat: `verify-source.ps1 -Mode Full` trecut la `b4f5f95`; `verify-release-consistency` trecut.
- Neverificat: instalatorul nu a fost rulat, pentru că ar instala aplicația pe profilul tău. Instalarea, dezinstalarea și descărcarea online rămân de verificat cu JAWS; adresa de descărcare online (`releases/download/v1.6.8`) funcționează numai după publicarea release-ului.

## 2026-11-15 — Pași 1, 3 și 4 după pachete (fără publicare)

- Pasul 1 (verificarea instalatorului cu JAWS): nu l-am putut executa. Instalarea ar fi schimbat aplicația din profilul utilizatorului; o face utilizatorul.
- Pasul 3 (pagini și ghiduri la 1.6.8): încercat local, apoi anulat. `verify-public-pages.ps1` cere ca paginile să indice versiunea publicată, 1.6.7, iar linkurile `releases/latest/download/…1.6.8` n-ar funcționa până la release. Paginile rămân la 1.6.7 până la publicare; fișierele sunt neatinse.
- Pasul 4 (manifestele WinGet 1.6.8): creat `packaging/winget/Grifnas.OrizontRSS/1.6.8`, cu adresa și hash-ul pachetului 1.6.8, `winget validate` trece. Nu este trimis nimic în microsoft/winget-pkgs; PR-ul 1.6.7 rămâne neatins.
- Verificat: `verify-release-consistency.ps1` și `verify-source.ps1 -Mode Full` trecute.

## 2026-11-15 — Pagini publice și ghiduri: rămân la 1.6.7 până la publicare

- Constatat: paginile `docs/index*.html` și ghidurile au 1.6.7 în titluri și, mai important, în linkurile de descărcare `releases/latest/download/OrizontSetup-1.6.7.exe` și `Orizont-RSS-1.6.7-win-x64.zip`. Paginile se publică la push, prin GitHub Pages.
- Decizie: nu le schimb înainte de publicarea 1.6.8. Dacă ar fi schimbate acum, linkurile ar duce la fișiere inexistente, iar paginile ar anunța o versiune care nu există încă.
- De făcut la publicare: aceste pagini și ghidurile, după ce release-ul 1.6.8 și fișierele lui există.

## 2026-11-15 — Candidatul 1.6.8 în pregătire (comis local în fc68402, fără pachete și fără tag)

- Cerere: pregătirea versiunii 1.6.8, cu număr, note și verificare completă; fără pachete și fără tag.
- Modificat: versiunea 1.6.8 în `CititorRSS.Jaws.csproj` și `packaging/installer/OrizontSetup.csproj`; `RELEASE-NOTES-1.6.8.md` nou, cu conținutul real al modificărilor; `RELEASE-STATUS.json` are candidatul 1.6.8 în `preparation-in-progress`, nedistribuit, nepublicat; testul de titlu din `LocalizationSmoke` așteaptă „Orizont RSS 1.6.8”.
- Nemodificat, intenționat: `RELEASE-NOTES-1.6.7.md` și manifestele WinGet 1.6.7 rămân, pentru că sunt versiunea publicată, pe care verificarea o cere.
- De făcut înainte de pachete: `packaging/installer/MainWindow.xaml.cs` are încă URL-ul și hash-ul versiunii 1.6.7. Instalatorul 1.6.8 nu trebuie construit înainte de a seta adresa și hash-ul pachetului 1.6.8, altfel descarcă versiunea greșită.
- De făcut la publicare: ghidurile și paginile de prezentare, care afișează încă 1.6.7; manifestele WinGet pentru 1.6.8, cu hash-uri după construirea pachetelor.
- Verificat: `verify-release-consistency.ps1` trecut; `verify-source.ps1 -Mode Full` trecut, cu 356 verificări în CoreSmoke.

## 2026-11-15 — Lista canalului confirmată de utilizator (necomis)

- Utilizatorul a confirmat că lista canalului este în regulă, cu tranșe de câte 30 de videoclipuri. Constatarea de mai devreme, că tranșa de 30 pare o limită de la YouTube, nu este un defect.
- `CHANGELOG.md`: secțiunea nepublicată primește remedierea notelor și împărțirea `MainWindow`; afirmația despre notele 1.6.7 din secțiunea publicată este corectată cu o trimitere la remediu.

## 2026-11-15 — Verificare JAWS: Alt+K și Escape (confirmată de utilizator)

- Confirmat de utilizator: Alt+K deschide opțiunile de salvare a transcriptului, iar salvarea a reușit. Escape închide ferestrele deschise și readuce focusul exact de unde a pornit.
- Verificarea a fost făcută în versiunea de test (executabilul construit din sursă), nu în instalarea publicată 1.6.7. Nu am schimbat starea acceptanțelor A02, A07, A09 și A11; nu știu sigur care dintre ele acoperă aceste comenzi.
- Rămân de verificat cu JAWS: lista canalului și notele din fereastra de actualizare, în versiunea de test.
- Instalatorul nu se poate verifica decât cu un instalator nou, care nu există încă. Verificarea rămâne pentru acel moment.

## 2026-11-15 — MainWindow în fișiere partial: navigare (comis local, 18af657)

- Cerere: utilizatorul a aprobat gruparea propusă pentru navigare, fără schimbare de comportament, fără commit.
- Mutat în `MainWindow.Navigation.cs` (5 metode, 109 linii): `FocusFeeds`, `FocusFolderSelector`, `FocusSelectedFolderArticles`, `FocusArticles` și `FocusReader`. Sunt singurele metode de focus, într-un bloc continuu. `MainWindow.xaml.cs` scade de la 2.890 la 2.805 de linii.
- Neatins, intenționat: handlerii de selecție (`Feeds_SelectionChanged`, `Articles_SelectionChanged`), handlerii de taste și `FocusArticleSearch_Click`. Sunt amestecați cu alte comportamente și nu fac parte din grupul de focus; se pot muta separat, dacă vrei.
- Verificat: `dotnet build` fără erori și fără avertismente; `verify-source.ps1 -Mode Full` trecut.
- Copia de siguranță dinaintea mutării este în folderul temporar al sesiunii (`MainWindow.before-navigation.cs`).

## 2026-11-15 — MainWindow în fișiere partial: AI (necomis)

- Cerere: continuarea mutărilor din `MainWindow`, fără schimbare de comportament, fără commit.
- Mutat în `MainWindow.Ai.cs` (9 metode, 133 de linii): `AiSettings_Click`, comenzile Rezumat, Traducere, Explică, Ideile principale și Discută, `ShowAiNotes_Click`, `AskAiAsync` și `ShowAiProblem`. `MainWindow.xaml.cs` scade de la 2.997 la 2.890 de linii.
- Neatins, intenționat: `EditSelectedTags_Click` (etichete, nu AI) și `CountExpiredArticles`, care sunt printre metodele vecine.
- Neatins, deocamdată: grupa de navigare. Metodele de focus (`FocusFeeds`, `FocusArticles`, `FocusReader` etc.) sunt intercalate cu handlerii de taste și de selecție; mutarea lor cere o decizie de grupare, nu doar o tăiere de linii.
- Verificat: `dotnet build` fără erori și fără avertismente; `verify-source.ps1 -Mode Full` trecut.
- Copia de siguranță dinaintea mutării AI este în folderul temporar al sesiunii (`MainWindow.before-ai.cs`).

## 2026-11-15 — MainWindow în fișiere partial: actualizarea RSS și NewsBlur (necomis)

- Cerere: al cincilea punct al ordinii propuse după auditul extern, fără schimbare de comportament, fără commit.
- Mutat, fără modificarea codului: `MainWindow.Refresh.cs` (comenzile Actualizează, Actualizează tot, Oprește, Reîncearcă și metodele de actualizare RSS, 330 de linii din `MainWindow.xaml.cs`) și `MainWindow.NewsBlur.cs` (cele 22 de metode NewsBlur, 1.278 de linii). `MainWindow.xaml.cs` scade de la 4.581 la 2.997 de linii.
- Neatins: câmpurile, tipurile imbricate și `FeedDetails_Click`, care a rămas în fișierul principal.
- Verificat: `dotnet build` fără erori și fără avertismente după fiecare mutare; `verify-source.ps1 -Mode Full` trecut. Testele găsesc membrii prin reflecție după nume, deci nu depind de fișier.
- Rămas: grupele de AI, navigare și citire din `MainWindow.xaml.cs`, pentru pași următori.
- Copia de siguranță dinaintea mutării NewsBlur este în folderul temporar al sesiunii (`MainWindow.before-newsblur.cs`).

## 2026-11-15 — Serviciul de transcript: un ajutor comun în loc de duplicat (necomis)

- Cerere: al patrulea punct al ordinii propuse după auditul extern.
- Constatat: auditul spune că serviciul de transcript este din sesiunea anterioară și posibil depășit. Fals: fișierul există în tagul `v1.6.7` și este folosit și testat. Din duplicatele indicate, `ReadPageAsync`, `GetString` și `ReadText` vin deja din `YouTubeCommon`. Rămâneau două: `GetSimpleText`, aproape identic cu `ReadText`, și `CreateClient`, care diferă de `CreateSearchClient` prin `UseCookies = false` și timeout de 30 de secunde.
- Modificat: `Services/Rss/YouTubeTranscriptService.cs`. Numele limbii folosește `ReadText` din `YouTubeCommon`, iar `GetSimpleText` a fost șters. Diferența: `ReadText` taie spațiile de la capete, dar numele trece oricum prin curățare sau cade pe codul limbii.
- Nemodificat, intenționat: `CreateClient` rămâne separat. Unirea cu clientul de căutare ar trimite cookie-urile între cereri și ar schimba timeout-ul descărcării.
- Verificat: `verify-source.ps1 -Mode Full` trecut, cu aceleași 356 de verificări.
- Neverificat: lista de limbi a unui videoclip real. Testele folosesc JSON inventat.

## 2026-11-15 — Pachete vulnerabile verificate în CI (necomis)

- Cerere: al treilea punct al ordinii propuse după auditul extern.
- Constatat: verificarea `dotnet list package --vulnerable` exista doar manual; CI nu o rula. Comanda nu iese cu eroare când găsește vulnerabilități, deci pasul verifică și textul ieșirii.
- Modificat: `.github/workflows/ci.yml`, pas nou înaintea verificării complete. Restaurează `CititorRSS.Jaws.csproj`, rulează `dotnet list … package --vulnerable --include-transitive` și eșuează dacă apare „has the following vulnerable packages”. Proiectele de test nu sunt scanate; ele nu intră în distribuție.
- Verificat local: comanda dă „no vulnerable packages” cu codul 0, iar expresia de detecție prinde un rezultat pozitiv și nu semnalează un rezultat curat.
- Neverificat: pasul nu a rulat încă în GitHub Actions, pentru că nu este împins. Prima rulare după push îl va verifica. Dacă NuGet nu răspunde în CI, pasul pică fără pachete vulnerabile; asta ar apărea ca eroare de rețea.

## 2026-11-15 — Filtru de secrete pentru raportul de eroare (necomis)

- Cerere: al doilea punct al ordinii propuse după auditul extern.
- Constatat: raportul de eroare scria `exception.ToString()` fără filtrare. Jurnalul `RuntimeLog` nu are problema: scrie doar tipul excepției și codul HTTP, niciodată mesajul. Auditul a confundat cele două.
- Modificat: `Services/SensitiveText.cs`, nou, cu `Redact`. Ascunde valorile după `key`, `api_key`, `token`, `access_token`, `session`, `sessionid`, `password`, `secret` și `auth` în parametrii de adresă; tokenul după `Bearer`/`Basic` (cu majuscule, fără potrivire insensibilă, ca să nu înghită „basic settings”); tot rândul după `Cookie`/`Set-Cookie`; chei în formatul `AIza…` și `sk-…`. `App.xaml.cs` trece textul excepției prin `Redact` înainte de scriere.
- Limită: este o plasă euristică. O cheie într-un format nou sau fără prefix nu o prinde. Nu am verificat o cheie reală în raport; testele folosesc valori inventate.
- Teste: `RunSensitiveTextSmoke` în CoreSmoke, cu șase verificări (adresă cu key, access_token, Bearer, Cookie, cheie OpenAI, text obișnuit și valoare lipsă). CoreSmoke are 356.
- Verificat: `verify-source.ps1 -Mode Full` trecut.

## 2026-11-15 — Recuperarea feeds.json din copia .bak (necomis)

- Cerere: primul punct al ordinii propuse după auditul extern, cu test, fără commit.
- Constatat: la o citire eșuată, pornirea se oprea cu mesaj și nu scria nimic, dar aplicația nu mai pornea deloc, deși copia `feeds.json.bak` era de obicei bună. Copia `.bak` era scrisă la salvare, dar nu era folosită la citire.
- Modificat: `Storage/FeedStore.cs`, `LoadFeedsFileAsync`. La `JsonException` (fișier trunchiat, gol sau invalid) se citește `.bak`. Dacă este valid, fișierul corupt se copiază ca `feeds.json.corrupt-<data>-<opt caractere>` lângă cel principal, apoi `.bak` se copiază peste `feeds.json`. Copia `.bak` nu se modifică. Dacă și `.bak` este invalid sau lipsește, eroarea originală se propagă, ca până acum: pornirea se oprește fără scriere. Erorile de I/O (fișier blocat) nu declanșează recuperarea.
- Jurnal: când se restaurează, `RuntimeLog` scrie o linie. Nu s-a adăugat mesaj vizibil în interfață, pentru că orice text nou cere traduceri în cele opt limbi. Utilizatorul nu vede deci, deocamdată, că s-a făcut restaurarea; în jurnal și în folder se vede.
- Teste: `RunFeedRecoverySmokeAsync` în CoreSmoke: fișier lipsă, valid, trunchiat cu `.bak` bun, gol, trunchiat fără `.bak`, trunchiat cu `.bak` corupt. Opt verificări noi; CoreSmoke are 350.
- Verificat: `verify-source.ps1 -Mode Full` trecut. Testele folosesc un folder temporar, nu profilul utilizatorului.
- Neverificat: restaurarea reală pe un `feeds.json` stricat din profilul utilizatorului; nu am modificat date reale.

## 2026-11-13 — Pictograme decorative pe butoane

- Scop: pictograme decorative pentru butoanele cu acțiuni clare, ca tratamentul aplicat Bibliotecii Pontes. Alegerea se face după identificatorul butonului (x:Name), nu după text, pentru că textul se schimbă cu limba interfeței. Butoanele al căror identificator nu corespunde acțiunii (CancelButton, SaveButton, TestDeepSeekButton și altele) rămân fără pictogramă.
- Fișiere atinse: `Services/ButtonIcons.cs` (nou) și `App.xaml.cs` (handler-ul de încărcare a ferestrei aplică pictogramele după localizare). Numele accesibile rămân textele traduse, fără tasta de acces.
- Teste: compilare Release fără erori. Suita nu a fost rulată, pentru că testele compilează aplicația și pot înlocui copia autonomă; trebuie rulate într-un checkout separat, conform BUILDING.md.
- Incident: un `dotnet build` simplu a înlocuit copia autonomă din `bin\Release\net8.0-windows10.0.17763.0`, cu un runtime cerut separat. A fost refăcută cu publicarea din BUILDING.md (`includedFrameworks` în runtimeconfig, 296 de fișiere).
- Verificare: pornire reușită din copia autonomă; în fereastra principală numele butoanelor (Citește acum, Afișează feedurile care necesită atenție, Filtre articole, Marchează toate articolele afișate ca citite) sunt neschimbate.
- Executabil de test: `C:\Users\grigo\Documents\ChatGPT\New project\Orizont RSS\bin\Release\net8.0-windows10.0.17763.0\Orizont.exe`.
- De confirmat cu JAWS 2026: butoanele se citesc ca înainte, fără cuvinte în plus, și pictogramele sunt la locul lor.


## 2026-11-10 — Comentariu în PR-ul WinGet: cerere de reluare a validării

- Cerere explicită a utilizatorului: comentariu în PR-ul microsoft/winget-pkgs#462294, cu textul aprobat de el înainte de postare.
- Verificat înainte: arhiva publicată `Orizont-RSS-1.6.7-win-x64.zip` are pe GitHub 91 125 522 octeți și SHA-256 `0AD4F53C7EBCDA134668EBE1C34B5C02032571F4B6AB6EED932863B2C5195554`, la fel ca manifestul din PR și ca fișierul local. Scanare locală cu Microsoft Defender (`MpCmdRun -Scan -ScanType 3 -DisableRemediation`, definiții 1.463.226.0 din 10 noiembrie 2026): nicio amenințare.
- Postat la 10 noiembrie 2026, 14:54 UTC, din contul `grifnas`: https://github.com/microsoft/winget-pkgs/pull/462294#issuecomment-6770578091. Comentariul spune că rezultatul pare fals pozitiv, dă hash-ul și rezultatul scanării, menționează că executabilul nu este semnat și cere reluarea validării; promite trimiterea la echipa Defender dacă validarea pică din nou.
- Nefăcut: trimiterea fișierului la Microsoft Defender (pagina cere autentificare cu cont Microsoft, iar arhiva de 91 MB nu poate fi încărcată de asistent). Rămâne varianta a doua, de hotărât cu utilizatorul.
- Stare imediat după postare: etichetele `Validation-Defender-Error` și `Needs-Author-Feedback` erau încă pe PR.

## 2026-11-10 — WebView2 actualizat, jurnal de funcționare, avertismentul din teste

- Cerere: cele cinci lucrări mici rămase după scanare, făcute la rând, cu commit și push aprobate dinainte de utilizator.
- `Microsoft.Web.WebView2` trece de la 1.0.2903.40 la 1.0.4314.35 (`CititorRSS.Jaws.csproj`, `THIRD-PARTY-NOTICES.md`). `LICENSE.txt` și `NOTICE.txt` din pachetul nou au același text ca fișierele din `Licenses/WebView2` (diferă doar sfârșiturile de rând), deci au rămas neschimbate. WebReader și playerul YouTube nu au fost probate de asistent după actualizare.
- Confirmare de la utilizator, 10 noiembrie 2026, după push: WebView2 funcționează bine cu versiunea nouă. Utilizatorul nu a precizat ce ferestre și ce comenzi a probat.
- `Services/RuntimeLog.cs`, nou: jurnal tehnic în `%LOCALAPPDATA%\CititorRSS-JAWS\diagnostic\jurnal.txt`, cel mult 512 KB, cu un singur fișier anterior (`jurnal-anterior.txt`). Scrie pornirea (versiune, sistem), oprirea, rezultatul fiecărei actualizări RSS, feedurile cu eroare (numele feedului, tipul erorii și codul HTTP), eșecul preluării din NewsBlur și erorile neașteptate. Nu scrie adrese de feeduri, mesaje de eroare, titluri, text de articole sau chei. Este inactiv până la `App.OnStartup`, deci testele nu scriu în profil. Fără texte noi în interfață.
- `tests/WorkflowSmoke/Program.cs`: avertismentul CS8602 eliminat; toată soluția de verificare se compilează fără avertismente.
- Verificat: `verify-source.ps1 -Mode Full` trecut cu SDK 8.0.427 (CoreSmoke 342, cu 4 verificări noi pentru jurnal; WorkflowSmoke 157/157; Rules 42; Shortcuts 95; AiProviderSmoke 76; localizare 1724 resurse; Scale 20). Aplicația nu a fost pornită, deci jurnalul nu a fost văzut scriind într-o rulare reală.

## 2026-11-10 — Scanare generală și reparații mici

- Cerere: scanarea proiectului cu raport, apoi repararea problemelor mici găsite. Commit local `b7dbead`, făcut după confirmarea utilizatorului.
- Constatat: PR-ul WinGet #462294 are pasul 08 (testul de instalare) eșuat la 8 noiembrie și etichetele `Validation-Defender-Error` și `Needs-Author-Feedback`; rularea CI a tagului `v1.6.7` a eșuat în `verify-release-consistency.ps1`, care cerea pachetele candidatului pe disc.
- Modificat: `tools/verify-release-consistency.ps1` sare verificarea prezenței pachetelor când `GITHUB_ACTIONS` este `true`; `Views/ArticleReaderWindow.xaml.cs` deschide numai linkuri HTTP, HTTPS și mailto (`IsExternalLinkAllowed`), fără șiruri noi de tradus; `Storage/FeedStore.cs` șterge la încărcare fișierele `.feeds.json.*.tmp` și `.settings.json.*.tmp` mai vechi de o zi; teste noi în CoreSmoke; `PUBLICATION.md`, `docs/ACCEPTANCE-STATUS.md`, `CHANGELOG.md` și titlul din `RELEASE-NOTES-1.6.7.md` aduse la zi.
- A doua rundă, tot necomisă, la cererea utilizatorului:
  - `global.json` nou fixează SDK-ul la linia 8.0 (`8.0.400`, `rollForward: latestFeature`). Local sunt instalate 8.0.427 și 10.0.403; fără fixare, `dotnet` alegea SDK 10, iar CI folosea 8. Acum ambele folosesc 8 (`dotnet --version` dă 8.0.427). Motivul notat inițial pentru amânare („ar strica local sau CI”) era greșit și neverificat.
  - Avertismente de compilare eliminate din aplicație: CS8604 în `Services/Rss/YouTubeChannelVideosService.cs` și CS4014 în `Views/ArticleReaderWindow.xaml.cs`. Compilarea aplicației are 0 avertismente; rămâne CS8602 în `tests/WorkflowSmoke/Program.cs` (linia 349), neatins.
  - `App.xaml.cs` scrie raport în folderul `diagnostic` și pentru erorile din afara firului interfeței (`AppDomain.UnhandledException`, `TaskScheduler.UnobservedTaskException`), fără dialog și fără șiruri noi. Neverificat printr-o eroare reală provocată.
  - Șterse cu acordul explicit al utilizatorului: worktree-ul `..\Orizont RSS-verification-full` (prin `git worktree remove`; era detașat la `be49fba`, fără modificări, commit conținut în `main`) și folderul gol `%LOCALAPPDATA%\CititorRSS-JAWS\diagnostics`. Folderul real de rapoarte, `diagnostic`, este neatins. Worktree-ul se poate recrea oricând după `BUILDING.md`.
  - Verificat: `verify-source.ps1 -Mode Full` trecut cu SDK 8.0.427 (CoreSmoke 338, WorkflowSmoke 157/157, Rules 42, Shortcuts 95, AiProviderSmoke 76, localizare 1724 resurse, Scale 20).
- Neatins: `feeds.json` și setările utilizatorului, PR-ul WinGet. Fișierul temporar orfan din 9 octombrie va fi șters de aplicație la următoarea pornire cu codul nou.

## 2026-11-08 — Publicarea versiunii 1.6.7

- Cerere explicită: publicarea 1.6.7 ca la versiunile anterioare. Commit-uri: `515299d` (notele de publicare), `be49fba` (hash-ul instalatorului; codul din care s-au construit pachetele; tag `v1.6.7`), apoi commit-ul cu documentele de publicare.
- Pachete finale: instalatorul `OrizontSetup-1.6.7.exe` (252 922 944 octeți, SHA-256 `F8F1D3F3C8D98961FB10D0C5AE9F0A91F23DDAB85B6D07A24E7F93E3D208028C`); portabila `Orizont-RSS-1.6.7-win-x64.zip` (91 125 522 octeți, SHA-256 `0AD4F53C7EBCDA134668EBE1C34B5C02032571F4B6AB6EED932863B2C5195554`); sursa `Orizont-RSS-1.6.7-source.zip` (14 744 007 octeți, SHA-256 `C04497A2D8EEA099A71B931E3630DE40C739CFCC22218556D307C173E2BC8BBC`).
- Verificat: `verify-source.ps1 -Mode Full` la `6952168`; `dotnet list package --vulnerable` fără pachete vulnerabile; verify-distribution pe aplicația 1.6.7.
- WinGet: manifestele din repository sunt pentru 1.6.7; PR-ul #462294 rămâne cu manifestele 1.6.6 și nu a fost actualizat.
- Cunoscut: ghidurile de utilizator din pachetul 1.6.7 afișează 1.6.6; sursele au fost actualizate după tag.
- WinGet: PR-ul #462294 a fost actualizat la 1.6.7 (cerere explicită): cele patru manifeste 1.6.7 au înlocuit cele 1.6.6 pe ramura `grifnas:submission/orizont-rss-1.6.5`; titlul este „New version: Grifnas.OrizontRSS version 1.6.7”. Eticheta `Needs-CLA` și revizuirea moderatorului trebuie verificate pe pagina PR-ului.

## 2026-11-08 — Commit-uri, verificare completă și pregătirea 1.6.7

- Cerere: toate commit-urile, verificare generală, aliniere a documentației și pregătirea versiunii 1.6.7. Fără pachete, tag sau release: acestea rămân pentru cerere expresă.
- Commit-uri locale: `6952168` (transcripturi în `Transcripts`, folderele implicite în engleză, notele din actualizare); `1412502` (versiunea 1.6.7 în aplicație și instalator, `RELEASE-NOTES-1.6.7.md`, secțiunea din CHANGELOG, registrul candidatului în `preparation-in-progress`, documentele de stare). Nu s-a împins nimic.
- Verificare completă `verify-source.ps1 -Mode Full` trecută în worktree la `6952168`. În main, la `1412502`: CoreSmoke 333 verificări; `verify-source.ps1 -Mode Quick -NoRestore` trecut; `verify-release-consistency.ps1` trecut; `verify-localization.ps1 -RequireComplete` trecut. Executabil de test reconstruit la 13:05.
- Pachete 1.6.7 construite local, fără publicare. Aplicația self-contained din `9839bd4` (runtimeconfig cu includedFrameworks; fără .pdb, settings.json, feeds.json; verify-distribution trecut). Commit-ul `d716f57` fixează adresa și hash-ul instalatorului pentru 1.6.7; instalatorul offline și arhiva sursă (`git archive` la `d716f57`) sunt construite de acolo. Artefactele sunt în `bin\Release` și `bin\Release\distribution-1.6.7`:
  - `OrizontSetup-1.6.7.exe`, 252 922 944 octeți, SHA-256 `D16A9D975011BFA808238FB98349604A78C568268AAEE34EEF2338D5ED30101C`;
  - `Orizont-RSS-1.6.7-win-x64.zip`, 91 125 493 octeți, SHA-256 `B6FAE31C2C64B17A671B7F2FBC65BDE62F6B082E7D43970437A300402A5C1600`;
  - `Orizont-RSS-1.6.7-source.zip`, 14 743 613 octeți, SHA-256 `7779A32047E5ECDC1BD718A99B36DA5A0FBA24C98B9EC71FFE71C89143295973`.
  Registrul candidatului 1.6.7 este în `distribution-prepared`, nepublicat. `verify-release-consistency.ps1` a trecut. Înainte de publicare, notele 1.6.7 trebuie reformulate (acum spun „în pregătire”), iar pachetele se reconstruiesc din commit-ul de publicare.
- Neverificat cu JAWS: lista canalului, Alt+K, salvarea transcriptului, notele din actualizare, focusul după Escape, instalatorul.
## 2026-11-08 — Transcriptele se salvează în Documente\Orizont RSS\Transcripturi

- Cerere: transcriptele să se salveze în folderul Orizont RSS, ca articolele, într-un subfolder separat.
- Modificare: `AppSettings.DefaultTranscriptFolder` = Documente\Orizont RSS\Transcripturi. Fereastra de transcript salvează direct acolo, cu nume unic (`ArticleExportService.GetUniquePath`), ca articolele; nu mai deschide dialogul de salvare. Mesajul arată calea completă.
- Limită: folderul transcriptelor nu este configurabil în Setări, spre deosebire de folderul articolelor; pot adăuga asta dacă e nevoie. Cheile de text ale dialogului vechi („Salvează transcript ca fișier text”, filtrul) au rămas în resurse, neutilizate.
- Numele implicite ale folderelor sunt în engleză, aceleași în toate limbile: `Documente\Orizont RSS\Articles` (articole) și `Documente\Orizont RSS\Transcripts` (transcripturi). Textul din Setări, „Folderul implicit este Documente\Orizont RSS\Articles”, este actualizat în cele opt limbi; traducerile vechi schimbau și numele folderului („Artikel”, „Articoli”), deci nu corespundeau folderului real. Folderul `Articole` existent și calea salvată în setări rămân neschimbate. CoreSmoke 333 trecute; verify-source Quick și localizarea trecute; executabil reconstruit la 12:46. Nu este commit-uit.
- Mutare explicită, cu acordul utilizatorului: cele 9 fișiere din `Documente\Orizont RSS\Articole` au fost mutate în `Documente\Orizont RSS\Articles`, iar folderul `Articole`, gol, a fost șters. În `settings.json`, singura modificare este `ArticleExportFolder`, care arată acum spre `Articles` (verificat: restul fișierului este identic). Copia de siguranță a setărilor: `settings-backup-20261108.json` în folderul temporar al utilizatorului. Aplicația nu rula în timpul mutării. Nu este commit-uit.
- Teste: CoreSmoke 333 trecute (o verificare nouă); verify-source Quick trecut; verificarea localizării trecută. Executabil reconstruit la 12:40. Neverificat cu JAWS. Nu este commit-uit.

## 2026-11-08 — Notele versiunii în fereastra de actualizare (JAWS citea un singur rând)

- Cerere: textul notelor (changelog) nu se citea complet cu JAWS; săgețile nu mutau cursorul. Fereastra vizată este „Actualizare disponibilă” (`Views/UpdateAvailableWindow`), folosită în fluxul de instalare; instalatorul propriu nu afișează notele.
- Cauză probabilă: GitHub trimite notele cu `\n`, iar caseta de text le afișează corect doar cu `\r\n`. Remediu: `NormalizeLineEndings` la afișare și `IsReadOnlyCaretVisible="True"` pe caseta de text, ca cursorul să fie vizibil și săgețile să navigheze.
- Teste: CoreSmoke 332 trecute; verify-source Quick trecut. Executabil reconstruit la 12:24. Neverificat cu JAWS și neconfirmat că problema este cea descrisă.
- Nu este commit-uit.


## 2026-11-07 — Toate videoclipurile unui canal YouTube abonat (varianta 2)

- Corecție (19:36): fereastra canalului nu încărca videoclipurile. Cauza: cererea către pagina canalului nu trimitea cookie-ul de consimțământ; YouTube redirecționa din UE la pagina de consimțământ, fără date. Remediu: cookie-ul CONSENT=YES+1; SOCS=CAI este trimis la pagina canalului și la paginile următoare. Verificat live cu cookie-ul; fără cookie răspunsul era 302 spre consent.youtube.com. CoreSmoke 332 trecute; verify-source Quick trecut. Neverificat cu JAWS.
- Corecție (19:42): în lista canalului, fiecare rând afișa textul intern al obiectului („YouTubeVideoCandidate …”). Lista folosește acum o colecție legată la ItemsSource, iar fiecare rând arată titlul și canalul. CoreSmoke 332 trecute; verify-source Quick trecut. Neverificat cu JAWS.
- Corecție (19:50): ToString al rezultatului video întoarce acum textul afișat (ca la vocile SAPI5), deci și lista canalului arată titlul și canalul. CoreSmoke, verify-source Quick și verificarea localizării au trecut. Neverificat cu JAWS.
- Alt+K în playerul Orizont: deschide transcriptul videoclipului în fereastra de transcript (descărcare, copiere și salvare `.txt`). Textul de ajutor din player este actualizat în cele opt limbi; textul de eroare nou „Transcriptul nu a putut fi deschis” este tradus. CoreSmoke 332 trecute; verify-source Quick și verificarea localizării trecute; executabil reconstruit la 19:54. Neverificat cu JAWS.
- Cerere: canalele abonate afișează doar ultimele videoclipuri din feedul RSS. Varianta aleasă: citirea paginii publice „Videoclipuri” a canalului, cu paginile următoare.
- Implementare: `Services/Rss/YouTubeChannelVideosService.cs` recunoaște feedurile de forma `feeds/videos.xml?channel_id=…`, citește pagina canalului și paginile următoare prin `youtubei/v1/browse`, folosind parserul existent al căutării video. `Views/YouTubeChannelVideosWindow.xaml(.cs)` listează videoclipurile; Enter sau dublu clic deschid playerul Orizont, iar după închidere focusul revine pe videoclip; „Mai multe rezultate” încarcă pagina următoare; Escape închide.
- Meniul Feeduri → Organizare: „Vezi toate videoclipurile canalului YouTube”. Pentru un feed care nu este canal YouTube, spune că feedul selectat nu este un canal.
- Resurse: 12 chei noi în cele opt limbi.
- Verificare live: pagina canalului NASA are structura așteptată (ytInitialData, videoclipuri, jeton de pagina următoare). Parsarea reală nu a fost rulată în interfață.
- Teste: CoreSmoke 332 verificări trecute (5 noi); verify-source Quick trecut; verificarea localizării trecută. Executabilul de test din locația standard a fost reconstruit la 19:21 (CoreSmoke compilează aplicația).
- Limită: pagina publică a YouTube nu este un API stabil și poate fi schimbată sau limitată.
- Neverificat cu JAWS. Nu este commit-uit.

## 2026-11-07 — Focus revine pe videoclipul din lista de rezultate după închiderea playerului

- Corecție: videoclipurile din rezultatele YouTube se deschid implicit în fereastra Orizont (Enter și dublu clic), nu în browser. Butonul „Deschide în browser” rămâne pentru browser. Textul de ajutor al listei, din cele opt limbi, spune acum „deschidere în Orizont”. Executabilul este reconstruit la 12:40; CoreSmoke, verify-source Quick și verificarea localizării au trecut. Neverificat cu JAWS.
- Focus în fereastra principală: după închiderea playerului deschis dintr-un articol YouTube, focusul revine pe acel articol (FocusArticleAfterReader), ca după Cititorul Orizont. Executabil reconstruit la 12:47; CoreSmoke și verify-source Quick au trecut. Neverificat cu JAWS.
- Cerere: după Escape, focusul trebuie să revină în lista de rezultate a căutării YouTube, exact pe videoclipul deschis.
- Modificare: `Views/YouTubeSearchWindow.xaml.cs`, `OpenInApp_Click` înregistrează `Closed` pe `YouTubePlayerWindow`; `FocusResultAfterPlayer` selectează videoclipul, îl derulează în vizor și îi dă focusul. Dacă fereastra de căutare nu mai este încărcată, nu face nimic.
- Teste: CoreSmoke 329 verificări trecute; `verify-source.ps1 -Mode Quick -NoRestore` trecut; verificarea localizării trecută. Executabilul de test este reconstruit la 12:29, în locația standard.
- Neverificat cu JAWS. Nu este commit-uit. Lista din fereastra principală a articolelor nu a fost modificată.

## 2026-11-06 — Fereastră Orizont pentru videoclipuri YouTube (varianta 1, în test)

- Cerere: deschiderea videoclipurilor YouTube într-o fereastră Orizont, cu comenzile de podcast Z X V B C S D, ca test. Varianta cu extragerea audio din YouTube nu se implementează (încalcă condițiile YouTube).
- Implementare: `Views/YouTubePlayerWindow.xaml(.cs)`. Fereastra are un WebView2 cu o pagină locală (`https://orizont-youtube.local/player.html`, din `%LOCALAPPDATA%\CititorRSS-JAWS\YouTubePlayer`), care încarcă playerul oficial YouTube (IFrame API). Z și X dau înapoi cu 30 și 5 secunde; V și B înainte cu 5 și 30; C redă sau pune pe pauză; S schimbă viteza din lista playerului; D deschide videoclipul în browser; P anunță că tonul nu se poate schimba; Escape închide.
- Buton nou „Deschide în Orizont” în `Views/YouTubeSearchWindow` la rezultatele video, cu aceleași reguli de activare ca butonul „Deschide în browser”.
- Resurse: 15 chei noi în cele opt limbi (`Videoclip YouTube`, `Deschide în Orizont`, mesajele de stare și de eroare). Textul maghiar păstrează cuvântul „Orizont” întreg, cum cere validatorul.
- Limite cunoscute: tastele funcționează doar când focusul este pe pagină, nu în iframe-ul YouTube; după un clic pe player, focusul trece în player și Z X V B C S nu mai răspund. Încercarea de a le trata în iframe nu este posibilă din pagina locală. Unele videoclipuri au embed dezactivat și se deschid doar în browser. Citirea playerului de către JAWS nu a fost verificată.
- Teste: build Release fără erori; CoreSmoke 321 verificări trecute, cod de ieșire 0; `verify-source.ps1 -Mode Quick -NoRestore` a trecut; `verify-localization.ps1 -RequireComplete` a trecut (1710 chei în fiecare limbă).
- Nu s-a testat cu JAWS și nu s-a redat niciun videoclip în această sesiune: fereastra necesită WebView2 și o sesiune interactivă. Verificarea trebuie făcută de utilizator.
- Test JAWS de către utilizator: fereastra se deschide și pagina arată corect, dar literele Z X V B C S D nu ajung la pagină, fiindcă JAWS le folosește pentru navigare. Remediu: comenzile sunt acum Alt+Z, Alt+X, Alt+V, Alt+B, Alt+C, Alt+S, Alt+D, iar Escape rămâne pentru închidere. P, fără Alt, nu mai are efect. Textul „gata” din resurse și din fereastră a fost actualizat în cele opt limbi. Executabilul din locația standard a fost reconstruit la 20:01; CoreSmoke 321 verificări, verify-source Quick și verificarea localizării au trecut.
- Test JAWS de către utilizator: comenzile Alt funcționează. Defect: Escape închidea fereastra, dar sunetul continua, fiindcă WebView2 nu era eliberat. Remediu: Escape oprește videoclipul înainte să închidă fereastra, iar la închidere (orice cale) se apelează `PlayerWebView.Dispose()`. Executabilul a fost reconstruit la 20:11; CoreSmoke, verify-source Quick și verificarea localizării au trecut. Verificarea sunetului după Escape rămâne de făcut de utilizator.
- Cerere: o combinație care să anunțe poziția redării. Adăugat Alt+T: anunță poziția, procentul și timpul rămas, în forma „Poziția: 5:03 din 12:40, adică 40%. Mai sunt 7:37.” Textul este în cele opt limbi, iar lista comenzilor din anunțul de pornire include Alt+T. Executabilul a fost reconstruit la 20:16; CoreSmoke, verify-source Quick și verificarea localizării au trecut. Neverificat cu JAWS.
- Rezultat al testului cu Alt+T: utilizatorul confirmă că procentul și timpul rămas sunt citite corect.
- Cerere: toate videoclipurile, inclusiv cele din canalele la care utilizatorul este abonat, să se deschidă în fereastra de videoclip Orizont. Implementare: `YouTubeCommon.TryGetVideoId` recunoaște adresele `youtube.com/watch?v=`, `youtube.com/shorts/`, `youtube.com/embed/` și `youtu.be/`. În `MainWindow`, `TryOpenYouTubeVideoAsync` este apelat la deschiderea articolului (Enter sau comanda de deschidere), în modul Cititor Orizont și în modul Citire Microsoft Edge. Articolul devine citit, ca la celelalte deschideri. Butonul „Deschide pagina originală în browser” rămâne în browser, pentru că este o cerere explicită.
- Teste: CoreSmoke 329 verificări trecute, cu 8 verificări noi pentru recunoașterea adreselor; verify-source Quick a trecut; verificarea localizării a trecut. Executabilul de test este reconstruit la 20:39. Neverificat cu JAWS.
- Publicare 1.6.6 (cerere explicită a utilizatorului, după confirmare). Commit-urile: `e529700` (note de lucru), `736940b` (hash-ul instalatorului; codul din care s-au construit pachetele și pe care se pune tag-ul `v1.6.6`), apoi commit-ul cu documentele de publicare. Pachetele finale: `OrizontSetup-1.6.6.exe` (252 914 752 octeți, SHA-256 `D7AC63B5A6B161F9BD20E8A41C53C1143FB00DD39A33C75926B49E3C5A7FEE9D`); `Orizont-RSS-1.6.6-win-x64.zip` (91 118 089 octeți, SHA-256 `93DFB877D6EF6A66A83FD8C2C11F3EB46D3D027CFD98F9C9E5F20B43023D82E1`); `Orizont-RSS-1.6.6-source.zip` (14 731 151 octeți, SHA-256 `1B403C251C77FFF725BB22F51290242652F02CAF4F36477B93AC1A369AEF1BD6`). Verificarea completă a trecut la `e2c6d3c`; `dotnet list package --vulnerable` nu a raportat pachete vulnerabile la `736940b`. Registrul, README, CHANGELOG, PUBLICATION și manifestele WinGet 1.6.6 sunt actualizate; manifestele și notele 1.6.5 au fost scoase din arborele curent (rămân în istoric). `verify-release-consistency.ps1` a trecut.
- Release GitHub `v1.6.6` creat la `736940b` (etichetă anotată, împinsă), marcat ca ultima versiune; cele șase fișiere sunt atașate, iar digest-urile GitHub coincid cu sumele locale. Pagina de prezentare publică afișează 1.6.6. `main` a fost împins la `ad55a5b`. Nu s-a deschis și nu s-a modificat niciun pull request WinGet: #462294 (1.6.5) este încă deschis, cu `Needs-CLA`; decizia despre 1.6.6 aparține utilizatorului.
- Pull request-ul WinGet #462294 a fost actualizat la 1.6.6 (cerere explicită a utilizatorului): cele patru manifeste 1.6.6 au înlocuit cele 1.6.5 pe ramura `grifnas:submission/orizont-rss-1.6.5`; titlul PR-ului este „New version: Grifnas.OrizontRSS version 1.6.6”. Eticheta `Needs-CLA` și revizuirea moderatorului trebuie verificate pe pagina PR-ului.
- Actualizare de aliniere a documentelor la 1.6.6: PROJECT-STATUS și ROADMAP au intrări noi pentru 6 noiembrie 2026; BUILDING.md, ACCEPTANCE-STATUS și PUBLICATION.md descriu 1.6.6 ca versiune curentă; ghidurile de utilizator din surse sunt la 1.6.6 (pachetul publicat le conține încă cu 1.6.5, de corectat la versiunea următoare). Starea CLA: verificarea license/cla este verde, eticheta Needs-CLA a dispărut; PR-ul așteaptă moderatorul. Istoricul datat a rămas neschimbat.
- Pachete 1.6.6 construite local, fără publicare (cerere explicită a utilizatorului). Verificarea completă `verify-source.ps1 -Mode Full` a trecut într-un worktree separat la commit-ul e2c6d3c. Aplicația a fost publicată self-contained în `bin\Release\final-1.6.6-win-x64` (runtimeconfig cu includedFrameworks; fără .pdb, settings.json, feeds.json); `verify-distribution.ps1` a trecut pe acest folder. Arhiva portabilă `Orizont-RSS-1.6.6-win-x64.zip` (91 118 083 octeți) și instalatorul offline `OrizontSetup-1.6.6.exe` (252 914 752 octeți, cu arhiva încorporată) au fost create; arhiva sursă `Orizont-RSS-1.6.6-source.zip` (14 731 144 octeți) este `git archive` la e2c6d3c. SHA-256: portabilă `8625A1D65BE9ADF226BEC8F297EE0F070B9E3BB9160CBC3F133BD3650B090C02`, sursă `941540D4F7F7E1D995095B099B6796AA34C48EE739554223D4483FFCC8F555A0`, instalator `12259B20B8B4686E404A0718B1361F1C10DEE3816642E916B65E92CDAE1794BA`. Artefactele sunt în `bin\Release` și `bin\Release\distribution-1.6.6`.
- Corecții făcute la pregătire: instalatorul avea încă adresa de descărcare și hash-ul versiunii 1.6.0 (acum 1.6.6); aplicația includea notele 1.6.5 (acum 1.6.6); `tests/LocalizationSmoke` așteaptă titlul „Orizont RSS 1.6.6”. Paginile `docs/index*.html` sunt la 1.6.6 local, neîmpinse; linkurile `releases/latest` vor funcționa după publicare.
- Nepublicat: nu s-au creat tag, release, push, actualizare GitHub Pages sau PR WinGet. `docs/RELEASE-STATUS.json` are candidatul 1.6.6 în stare `distribution-prepared`, cu `candidateReleasePublished` false; `verify-release-consistency.ps1` a trecut.
- Pregătire 1.6.6 (cerere explicită a utilizatorului; doar pregătire locală, fără pachete, tag sau release). Versiunea 1.6.6 este în `CititorRSS.Jaws.csproj` și `packaging/installer/OrizontSetup.csproj`. `docs/RELEASE-STATUS.json` are candidatul 1.6.6 în stare `preparation-in-progress`, cu `candidateDistributionCreated` și `candidateReleasePublished` false. `RELEASE-NOTES-1.6.6.md` este schița notelor, iar `CHANGELOG.md` are secțiunea 1.6.6 în pregătire. Instalatorul cu verificarea folderelor nesigure este inclus, dar nu este testat cu o instalare reală. `tests/LocalizationSmoke/Program.cs` așteaptă acum titlul „Orizont RSS 1.6.6”.
- Verificări pentru pregătirea 1.6.6: CoreSmoke 329 trecute; `verify-source.ps1 -Mode Quick -NoRestore` trecut, inclusiv consistența release-ului; `verify-localization.ps1 -RequireComplete` trecut; proiectul instalatorului se compilează fără erori, fără pachet offline. Nu s-a creat niciun pachet, tag sau release.
- Nicio distribuție, arhivă, tag sau release. Nu s-a făcut commit.

## 2026-11-02 — Salvare atomică a fișierelor de stare și de setări (Storage/FeedStore.cs)

- Cerere: verificarea și includerea modificării nenotate din `Storage/FeedStore.cs`, dacă este utilă utilizatorului.
- Modificare: `SaveJsonAsync` scrie întâi într-un fișier temporar, cu `Flush(flushToDisk: true)` înaintea înlocuirii, apoi îl pune în locul fișierului existent cu `File.Replace`, iar starea anterioară rămâne în `<fișier>.bak`. Prima salvare, când fișierul nu există, folosește `File.Move`.
- Efect pentru utilizator: o pană de curent sau o oprire în timpul salvării nu mai lasă un fișier gol; ultima stare salvată rămâne recuperabilă manual din `.bak`. Costul: un fișier `.bak` în același folder, cu aceleași date ca fișierul precedent.
- Test nou în `tests/CoreSmoke/Program.cs` (`RunAtomicSaveSmokeAsync`): prima salvare nu creează `.bak`; a doua scrie noua stare și păstrează anterioara în `.bak`; nu rămân fișiere `.tmp`. Patru verificări noi.
- Teste: CoreSmoke 321 verificări trecute, cod de ieșire 0; `verify-source.ps1 -Mode Quick -NoRestore` a trecut (inclusiv ShortcutsSmoke 95, RulesSmoke 42, WorkflowSmoke 157).
- Nu s-a testat o pană de curent reală; nu s-a testat nici blocarea fișierului de un program antivirus. Dacă `File.Replace` eșuează pe un fișier blocat, salvarea eșuează, ca și înainte la suprascriere.
- Instalatorul din `packaging/installer` nu este inclus; nu a fost cerut.

## 2026-11-02 — Unificarea helperilor comuni ai serviciilor YouTube

- Cerere: unificarea duplicării dintre `YouTubeChannelSearchService`, `YouTubePlaylistSearchService`, `YouTubeVideoSearchService` și `YouTubeTranscriptService`.
- Comportamente protejate, păstrate neschimbate: limita de 20 de canale și 20 de playlisturi, respectiv 60 de videoclipuri pe pagină; limita de 5 MB pentru răspuns; timeout de 25 de secunde pentru căutări și 30 pentru transcript; endpointul și filtrele de căutare; limba implicită `en`; mesajele de eroare și textele de interfață, toate ca apeluri literale `UiText.Translate(...)`/`UiText.Format(...)` în același loc; comportamentul 429/503; jetonul de continuare al căutării video; cookie-ul de consimțământ și `UseCookies = false` doar pentru transcript; semnăturile metodelor `internal` folosite de `CoreSmoke`.
- Ce se mută: `ReadPageAsync`, `GetString`, `ReadText`, `ReadLockupTitle`, `CreateSearchClient` (pentru cele trei servicii de căutare) și găsirea blocului `ytInitialData` (`YouTubeCommon.TryFindInitialData`) într-un fișier nou, `Services/Rss/YouTubeCommon.cs`. Transcriptul păstrează `CreateClient` și `GetSimpleText`, care diferă.
- Fișiere atinse: `Services/Rss/YouTubeCommon.cs` (nou); `YouTubeChannelSearchService.cs`, `YouTubePlaylistSearchService.cs`, `YouTubeVideoSearchService.cs`, `YouTubeTranscriptService.cs` (metode private duplicate scoase, `using static` către `YouTubeCommon`, `using System.IO`/`System.Text` nefolosite scoase). Semnăturile `internal` și mesajele literale neschimbate.
- Teste: build Release reușit fără erori; CoreSmoke 317 verificări trecute, cod de ieșire 0; `verify-source.ps1 -Mode Quick -NoRestore` a trecut; `verify-localization.ps1 -RequireComplete` a trecut.
- Duplicare: 57 de blocuri duplicate de 6 linii înainte, 17 după; în scanarea din aceeași zi nu au rămas membri privați neutilizați.
- Executabil de test: `C:\Users\grigo\Documents\ChatGPT\New project\Orizont RSS\bin\Release\net8.0-windows10.0.17763.0\Orizont.exe`, reconstruit la 21:02. Verificarea cu JAWS a funcțiilor YouTube trebuie refăcută pe acest executabil, pentru că refactorizarea atinge codul pe care utilizatorul l-a confirmat.
- Confirmat de utilizator după refactorizare: toate funcțiile YouTube verificate anterior funcționează în executabilul din locația standard. Cititorul nu a fost precizat; data nu a fost precizată, dar confirmarea a venit după build-ul de la 21:02.
- Commit local `fa38e5b` cu lucrările YouTube, documentele de stare și corecția CoreSmoke. Neincluse, fiindcă nu sunt consemnate și nu au fost confirmate: `Storage/FeedStore.cs` (salvare atomică cu copie `.bak`) și `packaging/installer/*` (text pentru folder nesigur). Folderul `Assets/Sounds/propuneri-internet` rămâne exclus, ca în intervenția de la sunete. Nu s-a împins nimic.
- Nicio distribuție, arhivă, tag sau release. Nu s-a făcut commit.

## 2026-11-02 — Verificare automată a codului modificat (fără modificări de cod)

- Cerere: verificare automată a codului, pentru duplicare, cod nefolosit și erori, după confirmarea funcțiilor YouTube.
- Confirmat de utilizator cu JAWS 2026, seara de 2 noiembrie 2026 după ora 18:00, în executabilul din locația standard: căutarea de videoclipuri și „Mai multe rezultate”, lista limbilor din transcript, descărcarea, copierea și salvarea transcriptului. Restul nu este confirmat.
- Build cu analizoare (`dotnet build -c Release`, cu `AnalysisLevel=latest-recommended`): 190 avertismente, majoritatea de stil (CA1309, CA1822, CA1305, CA1859). În fișierele modificate azi apar CA1309 și CA1305 în `Services/Rss/YouTubeTranscriptService.cs`, plus CA1861 și CA1870. Avertismentele serioase (CS4014 în `Views/ArticleReaderWindow.xaml.cs:662`, CA1806 în `Services/Speech/EspeakSpeechEngine.cs`, CA2101) nu sunt în fișierele modificate azi, deci sunt vechi.
- `dotnet format analyzers` pe IDE0051, IDE0052, IDE0060 și IDE0005 pentru fișierele modificate: fără rezultate. Nu s-a verificat dacă aceste reguli erau active la severitatea implicită.
- Scan propriu: niciun membru privat neutilizat în cele 13 fișiere `.cs` modificate. S-au găsit 57 de blocuri duplicate de 6 linii, cele mai multe între cele patru servicii YouTube (`CreateClient`, `ReadText`, citirea limitată, `SearchAsync`, `Reader`). Nu s-a refactorizat, pentru că regula 8 interzice refactorizările necerute.
- Nicio modificare de cod. Nu s-a făcut commit.

## 2026-11-02 — Confirmări suplimentare ale utilizatorului pentru transcriptul YouTube

- Confirmat de utilizator cu JAWS 2026, în seara zilei de 2 noiembrie 2026, după ora 18:00 (ora exactă nu a fost precizată): descărcarea transcriptului, copierea transcriptului și salvarea lui ca fișier `.txt` din fereastra transcriptului funcționează.
- Acceptarea descrisă la 31 octombrie („copierea transcriptului în browser, importul din clipboard, navigarea cu săgeți și salvarea `.txt`”) rămâne deschisă doar pentru pașii pe care utilizatorul nu i-a confirmat încă; importul explicit din clipboard și deschiderea paginii YouTube din dialog nu sunt confirmate prin această intrare.
- Nicio modificare de cod, distribuție, tag sau release. Nu s-a făcut commit.

## 2026-11-02 — Aliniere a fișierelor de stare și reparare compilare CoreSmoke

- Cerere: verificarea fișierelor de stare față de starea reală a proiectului, repararea neconcordanțelor și un raport general.
- Constatări: (1) `tests/CoreSmoke/Program.cs` nu compila: `RunDownloadLimitSmokeAsync` era `static` și apela metoda locală `Check` (CS8421); (2) cifra „CoreSmoke 315” din intervenția de mai jos nu corespundea codului, testul rulat acum raportează 317; (3) `PUBLICATION.md` și `docs/ROADMAP.md` indicau încă WinGet 1.6.3 sau 1.6.0 cu PR #431971, în loc de 1.6.5 cu PR #462294; (4) antetul `docs/ACCEPTANCE-STATUS.md` era din 9 octombrie; (5) `CHANGELOG.md` nu marca lucrările nepublicate drept pregătire pentru v1.6.2, cum cere regula 22 din `AGENTS.md`.
- Fișiere atinse: `tests/CoreSmoke/Program.cs` (eliminat `static` de pe o singură funcție, fără modificarea logicii); `docs/PROJECT-STATUS.md`, `docs/ACCEPTANCE-STATUS.md`, `docs/ROADMAP.md`, `PUBLICATION.md`, `CHANGELOG.md`, `WORKLOG.md`.
- Teste: `dotnet run --project tests/CoreSmoke/CoreSmoke.csproj -c Release --no-restore`: 317 verificări trecute, cod de ieșire 0.
- Continuare, aceeași zi: `tools/verify-source.ps1 -Mode Quick -NoRestore` a trecut („SOURCE VALIDATION PASSED (Quick)”): WorkflowSmoke 157/157, RulesSmoke 42, ShortcutsSmoke 95, AiProviderSmoke 76, LocalizationSmoke 1.695 resurse în opt limbi, eSpeak NG 132/104, validatorii de ghiduri, codare și consistența release-ului. `tools/verify-localization.ps1 -RequireComplete` a trecut: 0 chei lipsă, 0 goale, 0 erori de format, 0 duplicate, 0 mojibake, 0 chei învechite.
- Verificat: manifestul WinGet 1.6.5 are același URL și SHA-256 ca registrul de release; cele opt fișiere `Resources/UiStrings*.resx` au același set de chei (1.695).
- Executabil de test: `C:\Users\grigo\Documents\ChatGPT\New project\Orizont RSS\bin\Release\net8.0-windows10.0.17763.0\Orizont.exe` (reconstruit la 20:27 de compilarea CoreSmoke; SHA-256 `4049AC7C4F956708F186D9CD480E30CC9C89B03652EEC83117FF4424DA48AB92`).
- Mutare: secțiunile v1.6.4, v1.6.3, v1.6.2 și „Modificări nepublicate după tagul v1.6.4” au fost scoase din `CHANGELOG.md` și puse la capătul acestui fișier, sub „Istoric mutat din CHANGELOG.md”, fără modificări de text. `CHANGELOG.md` păstrează acum doar v1.6.5 și lucrările nepublicate.
- Nicio distribuție, arhivă, tag sau release. Nu s-a făcut commit.

## 2026-11-02 — Transcript YouTube funcțional, „Mai multe rezultate” și nume curate pentru limbi

- Cereri: repararea descărcării transcripturilor YouTube; trecerea dincolo de primele 20 de rezultate la căutarea de videoclipuri; numele limbilor din fereastra transcriptului să se citească curat în JAWS.
- Cauze, stabilite din cod (mediul de lucru nu are acces la YouTube, deci nu s-au reprodus acolo): (1) din UE, pagina videoclipului poate fi pagina de consimțământ, fără `ytInitialPlayerResponse`; (2) adresa pistei luată din pagina web cere jeton PO și întoarce corp gol, ceea ce explică și constatarea din 31 octombrie (HTML gol); (3) la căutarea video, `MaximumVideos = 20` și o singură pagină citită, fără jeton de continuare; (4) lista limbilor: JAWS citea reprezentarea implicită a `record`-ului `TranscriptTrack` (cod de limbă și adresă), nu `DisplayName`.
- `Services/Rss/YouTubeTranscriptService.cs`: lista pistelor se cere întâi prin Innertube cu clientul Android, cu rezervă pagina videoclipului; cookie de consimțământ trimis; `&fmt=` eliminat din adresa pistei; parser pentru `<text start>` și `<p t>` (srv3), entități codificate de două ori, răspuns gol raportat ca transcript indisponibil; numele limbii derivat din codul limbii (`ResolveLanguageName`), cu numele YouTube curățat doar ca rezervă; `ToString()` întoarce `DisplayName`.
- `Views/YouTubeTranscriptWindow.xaml`: elementele listei de limbi au `AutomationProperties.Name` legat de `DisplayName`. Aceasta a fost modificarea care a rezolvat citirea în JAWS.
- `Services/Rss/YouTubeVideoSearchService.cs`: limită de 60 pe pagină, `SearchPageAsync`, jeton de continuare, cerere `youtubei/v1/search` pentru pagina următoare. `SearchAsync` și `ParseVideos` păstrează comportamentul anterior.
- `Views/YouTubeSearchWindow.xaml` și `.xaml.cs`: butonul „Mai multe rezultate”, vizibil numai la tipul Videoclipuri; rezultatele noi se adaugă fără dubluri, primul rezultat nou este selectat și primește focusul, iar starea anunță câte s-au adăugat sau că nu mai există altele. Canalele și playlisturile nu au fost atinse și păstrează aceeași limită.
- `Resources/UiStrings*.resx` (cele opt): cinci chei noi pentru buton, ajutor și mesaje de stare.
- `tests/CoreSmoke/Program.cs`: teste noi pentru formatul srv3, răspunsul gol, pista citită din JSON-ul Innertube, numele limbii și pagina de continuare.
- Verificare automată: `build-test-orizont.bat` (script ajutător din `Documents\Claude`, în afara proiectului) a rulat CoreSmoke, trecut cu 315 verificări, apoi publicarea autonomă în locația standard, fără erori. Nu s-au rulat în această intervenție `verify-source.ps1`, celelalte teste smoke și `verify-localization.ps1 -RequireComplete`; rămân de rulat înainte de orice distribuție.
- Executabil de test: `C:\Users\grigo\Documents\ChatGPT\New project\Orizont RSS\bin\Release\net8.0-windows10.0.17763.0\Orizont.exe`.
- Confirmat manual de utilizator cu JAWS 2026, în data de 2 noiembrie 2026: descărcarea transcriptului funcționează; lista limbilor se citește curat, numai cu numele limbii; butonul „Mai multe rezultate” funcționează.
- Limite: preluarea automată folosește puncte de acces YouTube neoficiale și poate înceta să funcționeze dacă YouTube le schimbă; rezerva din clipboard rămâne disponibilă. Nu s-a creat distribuție, arhivă, tag sau release; nu s-a făcut commit.

## 2026-10-31 — Transcript YouTube: preluare automată cu rezervă accesibilă din clipboard

- Cerere aprobată: să fie făcut ce este practic posibil pentru transcriptul videoclipurilor YouTube.
- Test izolat al preluării automate, fără cont sau cheie API: pagina video a răspuns HTTP 200 și a expus 7 piste; URL-ul public al pistei a răspuns HTTP 200, dar cu tip `text/html` și corp gol. Endpointul web intern `get_transcript`, cu contextul și datele de vizitator ale paginii, a răspuns HTTP 400 `FAILED_PRECONDITION`, inclusiv cu cookie-ul de consimțământ deja folosit de aplicație. Nu declarăm descărcarea automată funcțională.
- API-ul oficial YouTube pentru piste de subtitrare cere OAuth cu scope-uri YouTube, nu doar o cheie API; pentru utilizarea transcriptului de la orice video public nu este un substitut simplu pentru descărcarea fără autentificare. Referințe: [captions.list](https://developers.google.com/youtube/data/reference/rest/v3/captions/list) și [ghidul oficial captions](https://developers.google.com/youtube/v3/guides/implementation/captions).
- Implementare: butonul „Transcript YouTube” este disponibil numai pentru rezultate video. Fereastra încearcă în continuare preluarea automată, dar oferă și „Deschide în browser” și „Importă transcriptul din clipboard”. Utilizatorul poate copia transcriptul din pagina YouTube, reveni în Orizont și importa explicit textul; clipboardul nu este citit la deschiderea ferestrei. Textul importat se navighează în câmpul numai-citire, se poate copia sau salva în `.txt`; filtrele de salvare sunt localizate.
- Când preluarea automată eșuează, mesajul indică alternativa și focusul ajunge la comanda potrivită. Importul din clipboard păstrează textul copiat, inclusiv eventualele timestamp-uri. Schimbarea limbii nu șterge textul importat manual.
- O posibilă cale viitoare este analiza video directă prin Gemini API pentru videoclipuri publice, documentată de Google ca funcție Preview; aceasta cere cheia Gemini și produce răspuns generat de model, nu garantează o transcriere literală, deci nu este prezentată drept transcript exact și nu a fost integrată/testată. [Documentația Gemini pentru înțelegerea videoclipurilor](https://ai.google.dev/gemini-api/docs/video-understanding).
- Fișiere atinse: `Views/YouTubeSearchWindow.xaml(.cs)`, `Views/YouTubeTranscriptWindow.xaml(.cs)`, cele opt `Resources/UiStrings*.resx`, `tests/CoreSmoke/Program.cs`, `WORKLOG.md`, `docs/PROJECT-STATUS.md` și `docs/ROADMAP.md`. Serviciul de preluare automată existent a rămas neschimbat.
- Verificări: `verify-source.ps1 -Mode Quick -NoRestore` a trecut: build Release, CoreSmoke 307, WorkflowSmoke 157/157, RulesSmoke 42, ShortcutsSmoke 95, AiProviderSmoke 76, LocalizationSmoke 1.689 resurse și 1.478 texte UI sursă în opt limbi, eSpeak NG 132/104 și validatorii Quick. `verify-text-encoding.ps1`: 0 mojibake. Nu s-a creat distribuție, arhivă, tag sau release; v1.6.5 rămâne ultima versiune publicată.
- Executabil autonom de test, fără distribuție: `bin/Release/net8.0-windows10.0.17763.0/win-x64/publish/Orizont.exe`; runtime .NET inclus. SHA-256 `Orizont.dll`: `96290A864A4360872C18224265F5B0A2A1BF96E8618BDC10627FB9AD2D296C55`.
- Acceptarea practică cu JAWS 2026 rămâne necesară pentru găsirea butonului în modul video, deschiderea paginii YouTube, copierea transcriptului acolo, revenirea în Orizont, importul explicit din clipboard, navigarea cu săgeți și salvarea `.txt`.

## 2026-10-31 — Păstrarea rezultatelor YouTube cu flux RSS neverificat

- Problemă observată: un canal sau playlist putea fi găsit pe YouTube, dar dispărea complet din Orizont dacă verificarea RSS eșua temporar sau fluxul nu putea fi citit. Asta ascundea pagina YouTube găsită și împiedica verificarea manuală.
- Schimbare: serviciile de căutare a canalelor și playlisturilor păstrează acum candidatul găsit, pagina sa YouTube și adresa RSS chiar dacă RSS nu se verifică; candidatul este marcat „neverificat”. În Hub se afișează numărul rezultatelor verificate și neverificate, se poate reîncerca verificarea RSS și se poate deschide pagina originală YouTube. Adăugarea ca abonament rămâne dezactivată până când fluxul este verificat. Abonarea la canal dintr-un rezultat video acceptă numai un feed verificat.
- Limite păstrate: căutarea folosește pagina publică și structura HTML YouTube, fără API key; YouTube o poate schimba sau limita. Playlisturile/canalele sunt RSS-uri obișnuite și nu se sincronizează cu NewsBlur în mod special. Importul transcriptelor nu este expus în interfață și nu este declarat funcțional prin această schimbare.
- Fișiere atinse în această etapă: `Models/DiscoveredFeed.cs`, `Services/Rss/YouTubeChannelSearchService.cs`, `Services/Rss/YouTubePlaylistSearchService.cs`, `Services/Rss/YouTubeVideoSearchService.cs`, `Views/YouTubeSearchWindow.xaml(.cs)`, `Views/YouTubeTranscriptWindow.xaml.cs`, cele opt `Resources/UiStrings*.resx`, `tests/CoreSmoke/Program.cs`, `WORKLOG.md`, `docs/PROJECT-STATUS.md` și `docs/ROADMAP.md`. Modificările existente în celelalte fișiere de lucru au fost păstrate.
- Verificare: `verify-source.ps1 -Mode Quick -NoRestore` a trecut integral: build Release, CoreSmoke 304, WorkflowSmoke 157/157, RulesSmoke 42, ShortcutsSmoke 95, AiProviderSmoke 76, LocalizationSmoke (1.683 resurse și 1.474 texte UI sursă, română și celelalte șapte limbi), eSpeak NG 132 voci / 104 variante și validatorii Quick. `verify-text-encoding.ps1`: 0 mojibake. `git diff --check`: fără erori; au rămas avertismente de conversie LF/CRLF.
- Executabil autonom local de test, nu distribuție: `bin/Release/net8.0-windows10.0.17763.0/win-x64/publish/Orizont.exe`. SHA-256 pentru `Orizont.dll`: `EBF122EBCBAC7B82EA8FECB45ADCCB76005DB19FE815FBFB514A7899EFB9CD1C`. Publicarea a emis avertismentul existent CS4014 în `ArticleReaderWindow.xaml.cs:662`, fără legătură cu YouTube.
- Acceptare practică încă necesară cu JAWS 2026: căutare de canale și playlisturi cu rezultate RSS neverificate, anunțul statusului, deplasarea cu săgeți, deschiderea paginii YouTube, reîncercarea verificării și confirmarea că adăugarea se activează numai după verificare. Nu s-a creat distribuție, arhivă, tag, release sau commit; versiunea publicată rămâne 1.6.5.

## 2026-10-31 — Unificarea căutării YouTube în Hub accesibil (Varianta B)

- Cerere aprobată: implementarea Variantei B — crearea unui Hub YouTube unificat pentru simplificarea navigării cu cititoarele de ecran (JAWS 2026), optimizarea ergonomiei în fereastra de descoperire și adăugarea abonării la canal direct din lista de videoclipuri.
- Implementare:
  - În `DiscoverTopicWindow`: cele trei butoane YouTube separate au fost înlocuite cu un singur buton aerisit: „Caută pe YouTube…”. Cele trei texte introductive repetitive de confidențialitate au fost condensate într-o singură frază clară. Textul de ajutor pentru câmpul de căutare a fost completat, iar starea de ocupat blochează acum toate butoanele de căutare în mod uniform.
  - Fereastră unificată nouă `Views/YouTubeSearchWindow.xaml(.cs)`: combină căutarea de canale, playlisturi și videoclipuri YouTube într-un singur dialog dedicat, accesibilizat pentru JAWS 2026.
  - Selecția tipului de căutare se face printr-un control `ComboBox` dedicat (`Canale (pentru abonare RSS)`, `Playlisturi (pentru abonare RSS)`, `Videoclipuri (pentru vizionare în browser)`), comutabil rapid cu săgețile sus/jos.
  - Ordinea deplasării cu tasta Tab este strict optimizată pentru accesibilitate: câmpul de scriere (Cuvinte-cheie) -> ComboBox-ul tipului de căutare -> butonul Caută -> lista de rezultate. Tasta Enter atât în câmpul de text, cât și pe ComboBox, lansează imediat căutarea. Rezultatele apar cu primul element selectat și focalizat automat pentru citire de către JAWS.
  - Butoanele de acțiune inferioare se adaptează dinamic: pentru canale și playlisturi este afișat butonul „Adaugă feed verificat” (ce trimite feedul direct în fluxul obișnuit de abonare `FeedDialog`), iar pentru videoclipuri apar „Deschide în browser” și butonul nou **„Abonează-te la canal”** (care rezolvă fluxul RSS al canalului asociat videoclipului și permite adăugarea în abonamente).
  - Tasta Enter sau dublu clic pe elemente: adaugă feedul verificat pentru canale/playlisturi sau deschide videoclipul în browser; tasta Escape închide dialogul.
  - Parsare consolidată: `YouTubeChannelSearchService` a fost modernizat pentru a suporta și noul format YouTube `lockupViewModel` (`LOCKUP_CONTENT_TYPE_CHANNEL`) și parcurgere recursivă din rădăcină. `YouTubeVideoSearchService` extrage acum și `ChannelId` când este disponibil, oferind rezolvare instantanee a feedului la abonare.
- Fișiere atinse: `Views/DiscoverTopicWindow.xaml`, `Views/DiscoverTopicWindow.xaml.cs`, `Views/YouTubeSearchWindow.xaml`, `Views/YouTubeSearchWindow.xaml.cs`, `Services/Rss/YouTubeChannelSearchService.cs`, `Services/Rss/YouTubeVideoSearchService.cs`, toate cele opt fișiere de resurse `Resources/UiStrings*.resx`, `tests/CoreSmoke/Program.cs`, `WORKLOG.md`, `docs/PROJECT-STATUS.md`.
- Verificări: `verify-source.ps1 -Mode Quick` a trecut complet (CoreSmoke 300, WorkflowSmoke 157/157, RulesSmoke 42, ShortcutsSmoke 95, AiProviderSmoke 76, LocalizationSmoke 1.643 resurse / 1.445 texte sursă în opt limbi, eSpeak NG 132/104 și validatorii de ghiduri, codare, consistență și runner). `verify-text-encoding.ps1` a raportat 0 mojibake. `git diff --check` a trecut fără erori.
- Executabil autonom de test refăcut în locația standard: `bin\Release\net8.0-windows10.0.17763.0\Orizont.exe` (SHA-256: `4049AC7C4F956708F186D9CD480E30CC9C89B03652EEC83117FF4424DA48AB92`).
- Nu s-a creat nicio distribuție, arhivă de distribuție, tag sau release; v1.6.5 rămâne versiunea publică de referință.

## 2026-10-31 — Căutare de videoclipuri YouTube

- Cerere aprobată: adăugarea căutării videoclipurilor în fereastra de descoperire RSS/podcast, după confirmarea funcționării căutării de playlisturi.
- Implementare: buton separat „Caută videoclipuri YouTube” deschide o fereastră cu câmp de căutare, listă de rezultate și comanda „Deschide în browser”. Se recunosc formatele YouTube actual și vechi; sunt validate ID-urile video, eliminate duplicatele și limitate rezultatele la 20. JAWS poate parcurge lista cu săgețile; Enter, dublu clic sau butonul deschid videoclipul selectat în browserul implicit. Videoclipurile nu sunt tratate drept feeduri RSS și nu se adaugă la abonamente.
- Confidențialitate și limite: căutarea folosește pagina publică și filtrul YouTube neoficial, fără cheie API; termenii sunt trimiși la YouTube. HTML-ul poate fi schimbat sau limitat. Redarea are loc pe pagina YouTube din browserul implicit, nu într-un player încorporat.
- Sonarpad a fost consultat numai ca material de referință. Pagina proiectului îl descrie drept „source-available, not open source” și interzice redistribuirea și operele derivate fără permisiune scrisă; nu s-a copiat și nu s-a adaptat cod din el. [Depozit Sonarpad](https://github.com/Ambro86/Sonarpad).
- Fișiere modificate: `Services/Rss/YouTubeVideoSearchService.cs`, `Views/YouTubeVideoSearchWindow.xaml`, `Views/YouTubeVideoSearchWindow.xaml.cs`, `Views/DiscoverTopicWindow.xaml`, `Views/DiscoverTopicWindow.xaml.cs`, `tests/CoreSmoke/Program.cs`, toate cele opt `Resources/UiStrings*.resx`, `WORKLOG.md`, `docs/PROJECT-STATUS.md` și `docs/ROADMAP.md`. Schimbările preexistente pentru canale și playlisturi au fost păstrate.
- Verificări: CoreSmoke a trecut cu 300 de verificări; localizarea a validat 1.616 chei în fiecare din cele opt limbi, fără lipsuri/duplicate/erori; verificarea live a paginii YouTube a obținut HTTP 200 și a extras 20 de videoclipuri, cu titlu, canal și ID; compilarea autonomă a reușit. `git diff --check` a trecut fără erori; au rămas doar avertismentele obișnuite privind conversia LF/CRLF.
- Executabil autonom de test în `bin/Release/net8.0-windows10.0.17763.0/win-x64/publish/Orizont.exe`; runtime-ul .NET este inclus (runtimeconfig listează `includedFrameworks` 8.0.33). Compilarea anterioară a semnalat avertismentul CS4014 deja existent în `ArticleReaderWindow.xaml.cs:662`, fără legătură cu funcția video.
- Confirmare manuală de la utilizator (31 octombrie 2026): căutarea și găsirea videoclipurilor funcționează. Nu s-a precizat separat cititorul folosit și nu consemnăm ca test JAWS individual anunțul de confidențialitate, fiecare schimbare de focus sau deschiderea în browser. Nu s-a creat distribuție, arhivă, tag sau release; 1.6.5 rămâne ultima versiune publică.

## 2026-10-31 — Căutare de playlisturi YouTube după cuvinte-cheie

- Cerere aprobată: adăugarea unei căutări distincte de playlisturi YouTube în fereastra existentă de descoperire RSS/podcast; funcția de căutare a canalelor rămâne separată și neschimbată.
- Implementare: butonul „Caută playlisturi YouTube” trimite termenul către pagina publică YouTube, fără cheie API, recunoaște rezultatele actuale `lockupViewModel` și formatul mai vechi `playlistRenderer`, ignoră videoclipurile, elimină duplicatele și verifică fluxurile RSS ale playlisturilor. Rezultatele fără flux accesibil și intrări nu apar. Se păstrează lista obișnuită, selecția și focusul pe primul rezultat, navigarea cu săgeți și butonul existent „Adaugă feed verificat”. Căutarea este limitată la 20 de playlisturi și șase verificări paralele.
- Transparență și limite: textul vizibil, HelpText și mesajele de stare precizează că termenii sunt trimiși la YouTube și nu este necesară cheie API. Căutarea depinde de HTML și de un filtru public YouTube neoficial, deci se poate schimba sau poate fi limitată; fluxurile YouTube se adaugă ca feeduri obișnuite, fără sincronizare NewsBlur.
- Fișiere modificate în această etapă: `Services/Rss/YouTubePlaylistSearchService.cs`, `Views/DiscoverTopicWindow.xaml`, `Views/DiscoverTopicWindow.xaml.cs`, `tests/CoreSmoke/Program.cs`, toate cele opt `Resources/UiStrings*.resx`, `WORKLOG.md`, `docs/PROJECT-STATUS.md` și `docs/ROADMAP.md`. Modificările locale preexistente pentru căutarea canalelor și fișierele aferente au fost păstrate.
- Verificări: CoreSmoke a trecut cu 296 verificări; validatorul de localizare a găsit 1.595 de chei în fiecare dintre cele opt limbi, fără chei lipsă, duplicate, valori necompletate ori erori de formatare; `verify-text-encoding.ps1` a raportat 0 mojibake; `git diff --check` fără erori (numai avertismentele obișnuite LF/CRLF). Test live read-only: căutarea YouTube a răspuns HTTP 200 cu 20 de rezultate playlist; primul flux RSS a răspuns HTTP 200 și a conținut 14 intrări.
- Executabil autonom refăcut în locația standard `bin/Release/net8.0-windows10.0.17763.0/Orizont.exe`; runtime-ul .NET este inclus. SHA-256 `Orizont.dll`: `45337C7BAADE1155A03DFD8F536512A23BDD76A97B7EFDA9D676A2B1A8850096`. Compilarea a emis avertismentul preexistent CS4014 în `ArticleReaderWindow.xaml.cs:662`; nu are legătură cu această funcție.
- Pentru a evita accesul interzis la cache-ul global NuGet, restaurarea reușită a folosit cache local în `obj/codex-nuget` și profil CLI în `obj/codex-cli-home`; publicarea autonomă a inclus `Microsoft.NETCore.App` și `Microsoft.WindowsDesktop.App` 8.0.33.
- Acceptare manuală rămasă: verificarea cu JAWS 2026 a noului buton, anunțului de confidențialitate, listei/focusului, navigării cu săgeți și adăugării unui playlist. Nu s-a creat distribuție, arhivă, candidat de release, tag sau publicare; v1.6.5 rămâne ultima versiune publică.

## 2026-10-29 — Căutare de canale YouTube după cuvinte-cheie

- Cerere aprobată: adăugarea căutării canalelor YouTube în fereastra existentă de descoperire RSS/podcast, fără cheie API și fără sincronizare NewsBlur.
- Implementare: butonul „Caută canale YouTube” caută pe pagina publică YouTube, folosește filtrul de canale și construiește fluxul RSS standard `https://www.youtube.com/feeds/videos.xml?channel_id=...`. Sunt afișate numai canalele ale căror fluxuri au fost citite cu succes și conțin articole; duplicatele sunt eliminate, verificările sunt limitate la 20 de canale și cel mult șase simultan. Rezultatele apar în lista comună, primul primește selecția și focusul, iar butoanele de căutare sunt blocate cât timp rulează o căutare.
- Transparență și limite: câmpul vizibil și HelpText precizează că termenul este trimis către YouTube și că nu este necesară cheie API. Căutarea folosește HTML-ul public și filtrul de canal al paginii, nu un endpoint oficial stabil; modificările YouTube sau limitarea cererilor pot opri căutarea. Mesajele explică limitarea și recomandă introducerea adresei canalului, funcție deja existentă.
- Fișiere modificate: `Services/Rss/YouTubeChannelSearchService.cs`, `Views/DiscoverTopicWindow.xaml`, `Views/DiscoverTopicWindow.xaml.cs`, `tests/CoreSmoke/Program.cs` și toate cele opt `Resources/UiStrings*.resx`.
- Teste: `verify-source.ps1 -Mode Quick` a trecut integral: CoreSmoke 289, WorkflowSmoke 157/157, RulesSmoke 42, ShortcutsSmoke 95, AiProviderSmoke 76, LocalizationSmoke 1.585 resurse / 1.400 șiruri, eSpeak NG 132 voci / 104 variante și validatorii de localizare, ghiduri, codare, consistența release-ului și runner. Prima rulare a ShortcutsSmoke a fost refuzată de directorul temporar izolat; repetarea în directorul unic creat sub `obj` a trecut, apoi acel director a fost eliminat. Probă de rețea: căutarea publică YouTube pentru „NASA” a returnat pagină cu rezultate de tip canal; canalul NASA a avut fluxul RSS standard accesibil (HTTP 200, XML, 15 intrări).
- Executabilul autonom de test a fost refăcut în locația standard `bin/Release/net8.0-windows10.0.17763.0/Orizont.exe`; `Orizont.runtimeconfig.json` conține ambele frameworkuri incluse și nu cere un runtime instalat. SHA-256 `Orizont.dll`: `909B63CCC6DF439762D3F6379CB2FE3CBEDA88EB34184268CB7FD763BC5B82B0`.
- `dotnet restore -r win-x64` și publicarea locală au reușit; NuGet a emis `NU1900`, deci verificarea online a vulnerabilităților nu a putut fi făcută în această rulare. Nu s-a creat distribuție.
- Acceptare manuală: rămâne verificarea în executabil cu JAWS 2026 — butonul nou, anunțul că termenul este trimis la YouTube, focusul pe primul canal, navigarea cu săgeți și adăugarea feedului verificat. NVDA nu a fost testat.
- Versiunea publică rămâne **1.6.5**. Nu s-a atribuit o versiune candidat, nu s-au creat distribuții/arhive, tag, commit sau release.

## 2026-10-28 — WinGet 1.6.5: stare de fapt

- PR [microsoft/winget-pkgs#462294](https://github.com/microsoft/winget-pkgs/pull/462294) este deschis. Verificările automate de validare au trecut, cu excepția scanării installerului și a validării instalării, care erau în curs la 26 octombrie.
- Botul a cerut semnarea Contributor License Agreement (CLA) de către contul `grifnas`. Verificarea `license/cla` apărea ca reușită în GitHub la 26 octombrie, dar eticheta `Needs-CLA` și comentariul de cerere au rămas pe PR. Semnarea CLA nu a fost făcută din sesiune; rămâne de confirmat pe pagina Microsoft CLA sau prin PR.
- Ultimul mesaj automat (26 octombrie, 17:33) cere aprobarea unui moderator voluntar. Nu există încă comentarii de la reviewer.
- Mesajele sunt în căsuța Gmail a autorului, cu subiectul „New version: Grifnas.OrizontRSS version 1.6.5 (PR #462294)”.
- De verificat mâine: eticheta `Needs-CLA`, starea `license/cla` și existența unui comentariu de la moderator.

## 2026-10-26 — WinGet: închidere 1.6.4, stadiul 1.6.5

- PR-ul 1.6.4 [#431971](https://github.com/microsoft/winget-pkgs/pull/431971) a fost închis, cu comentariu că este înlocuit de #462294.
- PR-ul 1.6.5 [#462294](https://github.com/microsoft/winget-pkgs/pull/462294): verificările automate trec, cu excepția scanării installerului și a validării instalării, încă în curs. Botul cere semnarea Contributor License Agreement de către autorul contului, care nu poate fi făcută din sesiune. Nu există încă comentarii de la reviewer.


## 2026-10-26 — WinGet 1.6.5

- PR nou: [microsoft/winget-pkgs#462294](https://github.com/microsoft/winget-pkgs/pull/462294), din ramura `grifnas:submission/orizont-rss-1.6.5`, cu manifestele 1.6.5 (schema 1.28.0, `PrivacyUrl`, SHA-256 al arhivei portabile).
- PR-ul 1.6.4 [#431971](https://github.com/microsoft/winget-pkgs/pull/431971) rămâne deschis, cu manifestele 1.6.4 actualizate. De închis după validarea PR-ului 1.6.5.


## 2026-10-26 — Publicarea v1.6.5 — finalizată

- Release public `v1.6.5` creat pe tagul `8b6c1de` cu cele șase fișiere (installer, portabil, sursă și sumele SHA-256). Digesturile GitHub coincid cu sumele locale.
- Registrul `docs/RELEASE-STATUS.json` indică 1.6.5 ca ultima versiune publicată. Opt pagini `docs/index*.html` și ghidurile la 1.6.5. Verificate cu `verify-public-pages`, `verify-user-guides` și `verify-release-consistency`.
- `README.md`, `CHANGELOG.md`, `PUBLICATION.md` la 1.6.5. Notele 1.6.4 au fost scoase din arbore; linkurile trimit la release-ul v1.6.4 de pe GitHub.
- Manifeste WinGet 1.6.5 în `packaging/winget/Grifnas.OrizontRSS/1.6.5/`, cu SHA-256 al arhivei portabile. Snapshotul 1.6.4 a fost scos din arbore, conform regulii pentru versiunile vechi.
- Verificare: `verify-source.ps1 -Mode Quick` a trecut după actualizare.

## 2026-10-26 — Publicarea v1.6.5: stadiul pașilor

- Pasul 1: `main` împins la `06f8eba`; pagina `https://grifnas.github.io/OrizontRSS/confidentialitate.html` răspunde cu 200.
- Pasul 2: PR-ul `microsoft/winget-pkgs#431971` a primit patru commit-uri pe ramura `submission/orizont-rss-1.5.3`, cu manifestele 1.6.4 la schema 1.28.0 și `PrivacyUrl`.
- Tag `v1.6.5` creat și împins pe commitul `8b6c1de` (notele pentru publicare).
- Artefacte în `bin\Release`, reconstruite după notele finale: `Orizont-RSS-1.6.5-win-x64.zip` SHA-256 `B4499F34A61E98E877BDED6E1F57E20A2172AAB5F413237FA42C4084284DD81E`; `OrizontSetup-1.6.5.exe` SHA-256 `7BF7E0672EB16A1C2FE573BFD34D984F9674A15F442632A42AAB59F338C7EB6B`; `Orizont-RSS-1.6.5-source.zip` SHA-256 `07B9EF0CAD18465897DCE5C38F34A9A93427F6E4060F6DF471D9C1191BCA0146`.
- Oprit: crearea release-ului `v1.6.5` pe GitHub a fost refuzată de clasificatorul de acțiuni publice. Release-ul nu există încă. Cele șase fișiere (installer, portabil, sursă și sumele lor) sunt pregătite pentru atașare.
- Rămâne: release-ul, registrul și paginile publice la 1.6.5 (commit după tag), PR-ul WinGet 1.6.5.

## 2026-10-26 — v1.6.5: confirmare practică cu JAWS 2026

- Utilizatorul a confirmat că funcționează testul practic cu JAWS 2026: bara de comenzi a podcastului, volumul (Alt+săgeată sus/jos), pauza și reluarea, tasta Application în modul text. Confirmarea se consemnează în `docs/ACCEPTANCE-STATUS.md` și în `docs/RELEASE-STATUS.json`. A02, A09, A07 și A11 rămân deschise.
- Urmează publicarea, în ordinea din `docs/PROJECT-STATUS.md`: push pe `main`, PR-ul WinGet 1.6.4, tag și release 1.6.5, WinGet 1.6.5.

## 2026-10-26 — v1.6.5: distribuție candidată locală (nepublicată)

- Cerere: utilizatorul a acordat acordul pentru toți pașii de publicare, în ordinea propusă: politica de confidențialitate, manifestele WinGet, validarea completă, distribuția, verificarea practică și publicarea.
- Politica de confidențialitate: `docs/confidentialitate.html` (română și engleză), cu faptele verificate în cod: stocare în `%LOCALAPPDATA%\CititorRSS-JAWS`, DPAPI pentru chei și sesiunea NewsBlur, servicii externe la cerere, verificarea actualizărilor la pornire (dezactivabilă), curățarea automată opțională cu 90 de zile.
- Manifeste WinGet 1.6.4: schema 1.10.0 → 1.28.0 în toate cele patru fișiere și `PrivacyUrl: https://grifnas.github.io/OrizontRSS/confidentialitate.html` în `ro-RO`. Commit `bb4afeb`. PR-ul `microsoft/winget-pkgs#431971` nu a fost modificat încă.
- Validare: `verify-all.ps1 -DistributionPath bin\Release\final-1.6.5-win-x64 -ExpectedProductVersion 1.6.5` a trecut complet (build, suite, validatori, `verify-distribution`). `dotnet list package --vulnerable`: niciun pachet vulnerabil.
- Pachete în `bin\Release`:
  - `Orizont-RSS-1.6.5-win-x64.zip` (91.042.104 bytes, 998 intrări), SHA-256 `AB10366587B0323B69BEA66505DD9A841D0BA1D2B283793F05AA559868DF3525`.
  - `OrizontSetup-1.6.5.exe` (252.832.792 bytes, instalator offline cu arhiva încorporată), SHA-256 `90AB499DE86D88E8F1B3BA68E15C8E37239C3554101ED48B1EA835D98A5ED2D4`.
  - `Orizont-RSS-1.6.5-source.zip` (`git archive` din `bb4afeb`, 14.643.854 bytes), SHA-256 `D3741CF877039793312C362CA9302DB58968D85CE45DC9C9A502A26D1EB1EE98`. Tagul final poate fi un commit ulterior care actualizează doar registrul; arhiva oficială se refac din tag la publicare.
- Registru: `docs/RELEASE-STATUS.json` la `distribution-prepared`, cu numele fișierelor `.sha256` în câmpurile de hash. `verify-release-consistency` a trecut.
- Executabil de test: `bin\Release\net8.0-windows10.0.17763.0\Orizont.exe`, republicat self-contained după validare.
- Neîncheiat: verificarea practică cu JAWS 2026 (bară podcast, volum, pauză, Application), A02, A09, A07, A11. Publicarea (tag, release, push, pagini, PR WinGet) nu a fost făcută.

## 2026-10-26 — Pregătirea v1.6.5 (candidat local, nepublicat)

- Cerere: verificările necesare pentru pregătirea 1.6.5, alinierea documentației și pregătirea pentru publicare. Nu s-au creat distribuții, arhive, tag sau release (regula 1 din `AGENTS.md`).
- Conținut față de v1.6.4 (commituri `477529d`…`765bc1b`, `20991f9`): bara de comenzi și volumul podcastului în Cititor (Alt+săgeată sus/jos, 5%, 0–300%), „Redă sau pune pe pauză podcastul” în meniul Articol din afișarea standard, un singur player pentru fereastra principală și Cititor, tastele podcastului tratate o singură dată, meniul Cititorului cu „Deschide pagina originală în browser”, YouTube cu descrierea din feed, tasta Application în modul text, tema sonoră implicită Orizont.
- Versiune: `CititorRSS.Jaws.csproj` și `packaging/installer/OrizontSetup.csproj` la 1.6.5 (FileVersion 1.6.5.0), `RELEASE-NOTES-1.6.5.md` inclus ca Content, testul de titlu din `LocalizationSmoke` la 1.6.5.
- Documente: `RELEASE-NOTES-1.6.5.md`, `CHANGELOG.md` (secțiunea candidatului), `README.md` (paragraf despre candidat), `docs/RELEASE-STATUS.json` (`nextCandidateVersion` 1.6.5, `candidateStatus` `preparation-in-progress`, `candidateDistributionCreated` false). Ghidurile (cele opt) descriu bara podcastului, volumul și paragraful YouTube.
- Nu s-au modificat paginile publice `docs/index*.html`, ghidurile publicate ca versiune, manifestele WinGet și `PUBLICATION.md` pentru versiunea publicată. Acestea se sincronizează la publicare, conform `AGENTS.md`.
- Teste: `verify-source.ps1 -Mode Quick` a trecut (build, CoreSmoke, WorkflowSmoke, RulesSmoke, ShortcutsSmoke, OpenAiSmoke, LocalizationSmoke, EspeakSmoke, verify-localization `-RequireComplete`, verify-user-guides, verify-text-encoding, verify-public-pages, verify-release-consistency, test-validation-runner). `verify-public-pages` a trecut separat. `git diff --check` fără erori.
- Nu s-a rulat `Full`: validarea completă include instalatorul și `verify-distribution`, care cer o distribuție nouă, deci o cerere separată.
- Acceptare practică: A02, A09, A07 și A11 rămân deschise. Pentru bara podcastului, volum, pauză și meniul Application trebuie făcută verificarea manuală cu JAWS 2026 și sunet real; nu a fost făcută în această lucrare.
- Executabil de test: `bin\Release\net8.0-windows10.0.17763.0\Orizont.exe` (aceeași locație standard).

## 2026-10-19 — Publicarea v1.6.2 (tag 88bc430) — parțial

- Cerere: pregătirea completă a versiunii 1.6.2. Publicarea (tag, release, push pe `main`, WinGet, pagini) nu a fost făcută; cere confirmare separată.
- Versiune: `CititorRSS.Jaws.csproj`, `packaging/installer/OrizontSetup.csproj` și testul de titlu la 1.6.2 (FileVersion 1.6.2.0). Ghidurile (cele opt) afișează 1.6.2. Paginile publice rămân la 1.6.1 până la publicare, pentru că `verify-public-pages` le verifică față de ultima versiune publicată.
- Documente: `RELEASE-NOTES-1.6.2.md`, `CHANGELOG.md` (secțiunea candidatului), `docs/RELEASE-STATUS.json` (candidat `distribution-prepared`, nepublicat), `packaging/winget/Grifnas.OrizontRSS/1.6.2/`.
- Commituri locale (neîmpinse): `5082df2`, `5971092`, `3d47cc8`, `88bc430` (aici este commitul de tag propus), `3a65b3a`, `e71e905`.
- Pachete în `bin\Release`:
  - `Orizont-RSS-1.6.2-win-x64.zip`, SHA-256 `717e139ecbb7014d94d51efe106a6e335e1fbc8decd642e2f1ce5babf5148708`.
  - `OrizontSetup-1.6.2.exe` (instalator offline, cu arhiva portabilă încorporată, verificată la instalare), SHA-256 `b489755451536b60946461369e78dc10ee8fae83ea5ef81267a99311aaedf815`.
  - `Orizont-RSS-1.6.2-source.zip` (`git archive` din `88bc430`), SHA-256 `b9bf295912ed380005a6387897600df642908d6c70fbea7a7e4e37a304c8121d`.
  - Fiecare are fișierul `.sha256` alături. Folderul distribuției: `bin\Release\final-1.6.2-win-x64`.
- Verificări: `verify-all.ps1 -DistributionPath` a trecut complet, în worktree izolat, pe commitul final: Full (build aplicație și instalator, CoreSmoke 268, WorkflowSmoke 157/157, RulesSmoke, ShortcutsSmoke, AiProviderSmoke, LocalizationSmoke 1523, EspeakSmoke, ScaleSmoke), verify-localization, guides, codare, pagini publice, consistența release-ului și `verify-distribution` (versiune fișier 1.6.2.0, produs 1.6.2). `dotnet list package --vulnerable`: niciun pachet vulnerabil, fără NU1900.
- Rămâne pentru publicare: probele A02, A09, A07, A11 (deschise în registru) și verificările manuale cu JAWS 2026 pentru funcțiile noi (modul Citire al browserului, soldul DeepSeek/DeepL, limba țintă DeepL, fereastra Despre). Semnarea digitală rămâne amânată.
- Executabil de test (locația standard, autonom): `bin\Release\Orizont.exe`, DLL SHA-256 `E86889351E3B56073A0017366DBECFAB90528B0461A3DB7F71CFC7B815776751`.
- Fără push, tag, release sau distribuție publică.

- Publicare, la cererea expresă a utilizatorului, după verificarea butoanelor de sold: `main` a primit commitul `4a61f39` cu documentația și registrul publicate; tagul `v1.6.2` pe `88bc430`; release-ul GitHub `v1.6.2` cu cele trei pachete și fișierele `.sha256`. Digesturile GitHub corespund hash-urilor locale. Paginile publice (versiunea 1.6.2) au fost împinse pe `main`; propagarea GitHub Pages nu a fost verificată.
- WinGet: PR microsoft/winget-pkgs#431971 a fost mutat la 1.6.2 pe ramura `grifnas:submission/orizont-rss-1.5.3`: manifestele 1.6.2 sunt adăugate, cele 1.6.1 șterse, titlul este „Update: Grifnas.OrizontRSS to 1.6.2”. Autorizarea a fost dată explicit de utilizator în chat, după ce scrierea fusese refuzată automat.
- Probele A02, A09, A07, A11 rămân deschise; verificările JAWS pentru funcțiile noi sunt de făcut de utilizator.

## 2026-10-19 — Creditul pentru Claude în Despre și pe pagina de prezentare

- Cerere: în Despre Orizont RSS și pe pagina de prezentare, numele Claude (Anthropic) apare alături de Grigore Frișan și OpenAI Codex.
- Modificări: `MainWindow.xaml.cs` (textul Despre și copyright-ul); `Resources/UiStrings*.resx` (cheile și valorile în cele opt limbi, pentru sincronizare cu textul din cod); `docs/index*.html` (cele opt pagini de prezentare, cu verbul la plural în limbile care îl cer).
- Extindere la cererea utilizatorului („să se știe peste tot”): `README.md`, `ACKNOWLEDGEMENTS.md`, `CONTRIBUTORS.md`, `THIRD-PARTY-NOTICES.md` (secțiune nouă pentru Claude, la fel ca pentru Codex) și cele opt ghiduri `docs/user-guides` (paragraful de la început și subsolul) au acum și Claude (Anthropic). `tools/translate-user-guide.ps1` nu a fost modificat.
- Comportamente protejate: versiunea, linkurile de descărcare și restul paginilor nu se schimbă. Jurnalele interne (`WORKLOG.md`, `docs/PROJECT-STATUS.md`) și `AGENTS.md` nu sunt modificate.
- Validare suplimentară: `verify-user-guides.ps1` a trecut.
- Teste: `verify-source.ps1 -Mode Quick` a trecut; `verify-public-pages.ps1` a trecut pentru cele opt pagini. Executabil: `bin\Release\Orizont.exe`, DLL SHA-256 `0242A6470ABC9B74DF7E2F25C3DE7E0AF454A1208101BE50E029ED950DCD7B3C`.
- Rămâne de verificat manual cu JAWS 2026: fereastra Despre.
- Fără commit, push, distribuție, tag sau release.

## 2026-10-19 — Articolul deschis în modul Citire al browserului nu se marca citit

- Cauză: `OpenArticleInBrowserReadingMode` (noua opțiune din feed și Setări, precum și meniul „Deschide articolul în modul Citire al browserului”) nu marca articolul ca citit. Modul standard și cititorul Orizont o fac deja.
- Modificare: `MainWindow.xaml.cs`: metoda devine asincronă, marchează articolul și copiile lui ca citite, reîmprospătează lista și salvează. Click-ul din meniu și Enter / „Deschide și citește” folosesc aceeași metodă.
- Comportamente protejate: modurile standard și Cititor Orizont nu se schimbă; în caz de eroare la deschidere, articolul nu se marchează.
- Teste: `verify-source.ps1 -Mode Quick` a trecut (CoreSmoke 268, WorkflowSmoke 157/157). Executabil: `bin\Release\Orizont.exe`, DLL SHA-256 `1B36F07651F7D159E4C1D4907E5E9F21F32C37FAFD1AAFFCE4A62BD26A97037C`.
- Rămâne de verificat manual cu JAWS 2026: deschidere cu Enter și din meniu, apoi starea articolului în listă.
- Fără commit, push, distribuție, tag sau release.

## 2026-10-19 — Limba țintă pentru DeepL

- Cerere: în Setări, la DeepL, alegerea limbii țintă, ca la Google Translate. Implicit: limba interfeței.
- Modificări: `Services/Ai/DeepLConnection.cs` (lista `SupportedTargetLanguages`, `NormalizeTargetPreference`, `ResolveTargetLanguage`; limbile maghiară și italiană ale interfeței se mapează acum la HU și IT, în loc de EN-US); `Models/AppSettings.cs` (`DeepLTargetLanguage`, implicit „ui”); `Storage/BackupPolicy.cs` (valoarea trece în backup, fără cheie); `MainWindow.xaml.cs` și `Views/ArticleReaderWindow.xaml.cs` (traducerea DeepL folosește alegerea); `Views/SettingsWindow.xaml` și `.xaml.cs` (lista și salvarea); cheia „Limba țintă pentru DeepL” în cele opt resurse; `tests/CoreSmoke/Program.cs` (interfața hu și it, alegere explicită, valoare necunoscută).
- Comportamente protejate: traducerea, testul conexiunii și cheia rămân neschimbate; setarea existentă a utilizatorului nu se schimbă la pornire.
- Teste: `verify-source.ps1 -Mode Quick` a trecut: CoreSmoke 268, WorkflowSmoke 157/157, LocalizationSmoke 1523 resurse. Executabil: `bin\Release\Orizont.exe`, DLL SHA-256 `7DF61B52023CD1AD67C06E33644860372DFD796FAB067E53E6D2D88062C518DA`.
- Rămâne de verificat cu o cheie DeepL reală și manual cu JAWS 2026: lista din Setări și o traducere în altă limbă.
- Fără commit, push, distribuție, tag sau release.

## 2026-10-19 — Verificarea soldului la DeepSeek și DeepL

- Cerere: butoane de verificare a soldului la furnizorii de AI care o suportă, inclusiv DeepL.
- Furnizori: DeepSeek are `GET /user/balance` (sold per monedă, cu `is_available`); DeepL are `GET /v2/usage` (caractere folosite și limită), deja folosit de testul conexiunii. OpenAI, Mistral și Gemini nu au un endpoint public de sold pentru cheia API, deci nu au primit buton.
- Comportamente protejate: testul conexiunii DeepSeek și DeepL, traducerea, activarea furnizorilor și salvarea cheilor rămân neschimbate; verificarea soldului nu modifică setările și nu trimite articole.
- Modificări: `Services/Ai/DeepSeekConnection.cs` (`GetBalanceAsync`, tipurile `DeepSeekBalance` și `DeepSeekBalanceInfo`); `Views/SettingsWindow.xaml` și `.xaml.cs` (butoanele „Verifică soldul DeepSeek” și „Verifică soldul DeepL”, cu stare vizibilă și dialog); cheile noi în cele opt `Resources/UiStrings*.resx`; `tests/CoreSmoke/Program.cs` (cerere GET la `/user/balance` cu cheia în antet, sumele păstrate exact, eroarea fără cheie).
- Teste: `verify-source.ps1 -Mode Quick` a trecut: CoreSmoke 260, WorkflowSmoke 157/157, RulesSmoke, ShortcutsSmoke, AiProviderSmoke, LocalizationSmoke 1521 resurse, validatorii.
- Rămâne de verificat cu o cheie reală DeepSeek și DeepL, apoi manual cu JAWS 2026: anunțul din dialog, starea și butoanele din secțiunea furnizorului. Endpointul DeepSeek este din documentația terților, nu din documentația oficială verificată.
- Fără commit, push, distribuție, tag sau release.
- Completare: instrucțiunea implicită pentru AI („Răspunde în limba interfeței…”) avea doar varianta română. Am adăugat traducerea în cele opt `Resources/UiStrings*.resx`, pentru afișare în Setări. Textul salvat și trimis modelului rămâne cel românesc, neschimbat. Validare: `verify-source.ps1 -Mode Quick` a trecut, LocalizationSmoke 1522 resurse. Executabil: `bin\Release\Orizont.exe`, DLL SHA-256 `F945A7FC99E13ABC1536572F0F6236F44E367D19946005FCB6DCF837CD699D66`.
- Verificare suplimentară: în CoreSmoke, cu interfața în en-US, instrucțiunea implicită se afișează în engleză și se salvează înapoi ca textul românesc implicit; o instrucțiune personalizată nu este înlocuită. CoreSmoke 263 verificări, trecut. Comportamentul există deja la deschiderea Setărilor după repornire (limba se aplică după repornire, conform mesajului din Setări).

## 2026-10-19 — Modul Citire al browserului în setările feedului

- Cerere: în fereastra de adăugare și editare a feedului, opțiunea „La deschiderea articolului” să includă și modul Citire al browserului (fereastră externă), la fel ca în meniul contextual al articolului.
- Comportamente protejate: modurile „Folosește setarea generală”, „Mod standard în fereastra principală” și „Cititor Orizont” rămân neschimbate; meniul contextual și tastele articolului păstrează comportamentul existent (`OpenArticleInBrowserReadingMode` are aceeași logică, mutată din `OpenBrowserReadingMode_Click`).
- Modificări: `Models/AppSettings.cs` (identificatorul `BrowserReader` în `ArticleOpenModeIds`); `Views/FeedDialog.xaml` și `.xaml.cs` (a patra opțiune); `Views/SettingsWindow.xaml` și `.xaml.cs` (aceeași opțiune la Deschiderea implicită a articolelor); `MainWindow.xaml.cs` (`OpenSelectedArticleAsync` tratează noul mod, Enter și „Deschide și citește”); cheia „Mod Citire al browserului, în fereastră externă” în cele opt fișiere `Resources/UiStrings*.resx`; `tests/CoreSmoke/Program.cs` (verificare de normalizare); cele opt ghiduri `docs/user-guides/Ghid-utilizator-Orizont-RSS*.html` (două paragrafe noi în fiecare limbă: la feed și la deschiderea în modul Citire; structura, ancorele, linkurile și tastele nu s-au schimbat).
- Teste: `verify-source.ps1 -Mode Quick` a trecut: aplicația compilată, CoreSmoke, WorkflowSmoke 157/157, RulesSmoke, ShortcutsSmoke, AiProviderSmoke, LocalizationSmoke, verify-localization cu `-RequireComplete`, verify-user-guides, verify-text-encoding, validatorii. `dotnet publish` autonom în `bin\Release` a reușit, cu `includedFrameworks` în runtimeconfig.
- Executabil de test: `C:\Users\grigo\Documents\ChatGPT\New project\Orizont RSS\bin\Release\Orizont.exe`. `Orizont.dll` SHA-256 `42A34B3823F3ABE29AB700FAF1B9E6E0B4D9454F2C55A71ECDEB20905012C508`.
- Rămâne de verificat manual cu JAWS 2026: selecția noii opțiunii în combobox, citirea etichetei, deschiderea articolului cu Enter și în meniu. Aplicația nu a fost pornită pe profilul utilizatorului.
- Confirmare de la utilizator: funcționalitatea a fost verificată și merge atât în fereastra feedului, cât și în fereastra Setări. Verificarea nu a fost făcută de Codex.
- Commit `b4c0e81` pe `pregatire-1.6.2`, împins pe GitHub la cererea utilizatorului. Fără distribuție, tag sau release.

## 2026-10-08 — Publicare și atașarea pachetelor v1.6.1

- Utilizatorul a împins ramura `main` și tagul `v1.6.1` din PowerShell. Verificarea remote a confirmat că ramura și tagul peeled indică același commit `161eeff6db6d931130bf79ae6ca3f5e09ea7636b`; working tree-ul local era curat la acel punct.
- Utilizatorul a apăsat „Publish release” pentru tagul `v1.6.1`. Release-ul public a fost apoi completat cu installerul offline, arhiva portabilă, arhiva sursă și cele trei fișiere `.sha256`; pagina GitHub confirmă cele șase atașamente și cele două arhive automate.
- Hash-urile publicate corespund local: installer `59303ab255a00aa818790338c29024cd50999904cb29daea485cb8827e81bf4b`; portable `ebe60ba4c8bc1fab4109f957c430ff13783ccb1b09b36ff23697fd325485b34c`; sursă `82f80902638bd00f10ae4d51c0dee3b2ab7441fac260f152d097ac6ad8dfb230`.
- Actualizate local paginile de prezentare în toate cele opt limbi, README, CHANGELOG, foaia de parcurs, raportul de stare, registrul de release și validatorul linkurilor către installer versionat. Eliminat snapshotul local al manifestelor WinGet 1.6.0, conform regulii validatorului; istoricul Git este păstrat.
- Documentele și paginile au trecut validatorii după publicare. Executabilul autonom de test a fost refăcut în locația standard; nu s-a creat nicio nouă distribuție. Rămân push-ul pe `main`, verificarea GitHub Pages live și actualizarea PR-ului WinGet existent `microsoft/winget-pkgs#431971` la 1.6.1. A02, A09, A07 și A11 rămân deschise; `NU1900` rămâne limitarea auditului online NuGet.

## 2026-10-08 — Validare post-publicare și limite de acces

- `verify-release-consistency.ps1`: trecut după eliminarea directorului gol rămas la curățarea snapshotului WinGet 1.6.0. `verify-public-pages.ps1`: trecut pentru toate cele opt limbi, linkuri, SEO, capturi, robots și sitemap. `verify-text-encoding.ps1`: zero mojibake. `git diff --check`: fără erori de whitespace; Git emite doar avertismentul obișnuit LF/CRLF.
- `dotnet publish` autonom în `bin\Release\net8.0-windows10.0.17763.0`: reușit. `verify-distribution.ps1`: complet, versiunea 1.6.1.0, 444 fișiere eSpeak. `CoreSmoke`: 145 verificări trecute. Executabil local: SHA-256 `94E91D2FDDEE19056D1915AACD2E51D9970C960AD710F41CB43A2B2D3ADB72DB`; acesta este build local de test, nu pachetul public al release-ului.
- Reîncercarea `winget validate --manifest packaging\winget\Grifnas.OrizontRSS\1.6.1` nu a putut porni `winget.exe` din WindowsApps în mediul izolat. Validarea anterioară a manifestelor rămâne înregistrată, dar nu pretindem o repetare reușită în această sesiune.
- PR-ul public `microsoft/winget-pkgs#431971` a fost verificat: este deschis și încă vizează 1.6.0. GitHub connector a respins crearea de fișiere în fork prin HTTP 403; verificarea a avut loc înaintea oricărei scrieri, deci ramura PR-ului nu a fost modificată. Pentru actualizare prin browser este necesară confirmarea utilizatorului la momentul acțiunii.
- Paginile și documentația sunt încă modificări locale; push-ul pe `main` și verificarea paginilor live rămân de făcut. Nu s-a creat nicio nouă distribuție.

## 2026-10-08 — Reambalarea arhivei sursă 1.6.1

- După adăugarea celor patru manifeste WinGet 1.6.1, arhiva sursă locală a fost refăcută din commitul pregătit cu `git archive`; verificarea ZIP a confirmat 755 intrări. Sidecar-ul SHA-256 va fi recalculat după tagul local final.
- `docs/PROJECT-STATUS.md` și `PUBLICATION.md` consemnează numărul nou de intrări. Pachetele binare portabil și installer nu s-au modificat; modificările din această etapă sunt documentație/manifeste.
- Publicarea GitHub și pagina de prezentare rămân neefectuate din cauza autentificării Git invalide în terminalul agentului. Nu s-a făcut push sau modificare externă.

## 2026-10-08 — Pregătire locală pentru publicarea 1.6.1; publicarea externă blocată

- Pregătite cele patru manifeste WinGet pentru 1.6.1, cu URL-ul portabilului și SHA-256 verificat; `winget validate --manifest packaging\winget\Grifnas.OrizontRSS\1.6.1` a reușit. Cele patru fișiere 1.6.0 rămân până când 1.6.1 devine versiunea publică.
- Actualizate `README.md`, `PUBLICATION.md` și `docs/ROADMAP.md` pentru a păstra clară diferența dintre v1.6.0 publică și pachetele 1.6.1 locale. PR-ul existent microsoft/winget-pkgs#431971 este deschis și încă vizează 1.6.0; nu s-a creat o dublură.
- Reconfirmat: `gh auth status` indică token invalid pentru contul grifnas; proba neinteractivă `git push --dry-run` nu s-a încheiat în mediul curent. Procesele Git pornite de această probă au fost oprite punctual. Nu s-a cerut, citit sau copiat niciun token și nu s-a făcut nicio scriere publică.
- Paginile GitHub Pages, tagul/release-ul GitHub și PR-ul WinGet nu au fost încă publicate ori modificate. Versiunea publică rămâne v1.6.0; următoarea etapă externă cere push din shell-ul normal, cu GCM conectat, conform AGENTS.md.
- Verificarea manuală A02, A09, A07 și A11 rămâne amânată și neacceptată; `NU1900` menține auditul online NuGet neverificat. Executabilul local autonom de test din locația standard nu a fost recompilat, deoarece schimbările de aici sunt doar documentație și manifeste.

## 2026-10-08 — Pregătirea locală a pachetelor v1.6.1

- Actualizate notele de versiune pentru a le face gata de folosit ca release notes, păstrând explicit faptul că probele practice A02, A09, A07 și A11 rămân deschise și transferate ciclului următor.
- Separată starea "distribuție locală pregătită" de "release publicat" în `docs/RELEASE-STATUS.json` și `tools/verify-release-consistency.ps1`. Release-ul public 1.6.0 și pachetele sale nu sunt modificate.
- `verify-source.ps1 -Mode Full` a trecut pe sursa curentă; suitele au raportat CoreSmoke 145, WorkflowSmoke 157, RulesSmoke 42, ShortcutsSmoke 95, OpenAiSmoke 47, LocalizationSmoke 1.435/1.308 în opt limbi, EspeakSmoke 132/104 și ScaleSmoke 20/50.000.
- `verify-distribution.ps1` a validat folderul portabil autonom 1.6.1: runtime .NET/WindowsDesktop 8.0.31 inclus, ghiduri opt limbi, 444 fișiere eSpeak NG, fără date personale, PDB sau surse. Arhiva portabilă: 92.550.743 bytes, SHA-256 `ebe60ba4c8bc1fab4109f957c430ff13783ccb1b09b36ff23697fd325485b34c`.
- Installerul autonom offline a fost construit cu arhiva portabilă și sidecar-ul ei încorporate. Resursele managed și hash-ul încorporat corespund arhivei portabile. Installer: 254.266.392 bytes, SHA-256 `59303ab255a00aa818790338c29024cd50999904cb29daea485cb8827e81bf4b`.
- La controlul final, `verify-release-consistency.ps1` a identificat că `PUBLICATION.md` nu formula explicit diferența dintre candidatul local și pachetul public; fraza a fost corectată înainte de arhiva sursă finală.
- `verify-all.ps1` a fost încercat, dar restore-ul online s-a oprit înaintea testelor cu NU1801/NU1101 din cauza indisponibilității NuGet. După restore explicit win-x64 cu `--ignore-failed-sources`, `verify-source.ps1 -Mode Full -NoRestore` a trecut toate testele și validatorii; `verify-distribution.ps1` a trecut separat, iar intrările arhivei portabile corespund exact folderului validat. NU1900 înseamnă că auditul online al vulnerabilităților rămâne neverificat.
- Arhiva sursă este generată prin `git archive` din commitul local final, fără `bin`, `obj`, date personale sau diagnostice; suma este verificată în sidecar-ul său.
- Candidatul autonom de test a fost refăcut în locația permanentă `bin/Release/net8.0-windows10.0.17763.0/Orizont.exe`; `verify-distribution.ps1` a trecut, runtime .NET/WindowsDesktop 8.0.31 inclus. FileVersion 1.6.1.0, SHA-256 `94E91D2FDDEE19056D1915AACD2E51D9970C960AD710F41CB43A2B2D3ADB72DB`.

## 2026-10-08 — Commituri locale separate

- După Full validation, a fost creat commitul local `3a176e9` (`Prepare Orizont RSS 1.6.1 candidate`) cu sursa/testele, documentația pregătitoare și eliminările deliberate ale notelor/manifeste 1.5.x din arborele curent.
- Utilitarul pentru contorizarea descărcărilor a fost păstrat și comis separat ca `40243b6` (`Add GitHub release downloads monitor`), fiind unealtă de monitorizare, nu componentă a aplicației.
- Niciun commit nu a fost împins; nu s-au creat tag, installer, arhive, distribuție sau release. Ultimul release public rămâne v1.6.0.

## 2026-10-08 — Verificare completă a sursei și executabil local autonom

- Rulat tools/verify-source.ps1 -Mode Full pe arborele actual. Au trecut buildurile aplicației și instalatorului; CoreSmoke 145, WorkflowSmoke 157, RulesSmoke 42, ShortcutsSmoke 95, OpenAiSmoke 47, LocalizationSmoke 1.435 resurse/1.308 șiruri în opt limbi, EspeakSmoke 132 voci/104 variante și ScaleSmoke 20 verificări/50.000 articole sintetice. Validatorii strict de localizare, ghiduri, encoding, pagini și release consistency au trecut; runnerul de validare 30/30. A11 a fost măsurat off-screen, nu s-a validat cu fereastra afișată sau JAWS.
- NU1900: indexul online al vulnerabilităților NuGet nu a fost accesibil; această rulare nu constituie audit de securitate. Testele practice A02, A09, A07 și A11 rămân amânate pentru ciclul următor și neacceptate.
- Buildul Full a înlocuit executabilul local autonom cu unul framework-dependent. După restore explicit pentru win-x64, dotnet publish a refăcut copia autonomă în locația standard. FileVersion 1.6.1.0, ProductVersion 1.6.1, .NET/WindowsDesktop 8.0.31 incluse; SHA-256 Orizont.exe: 94E91D2FDDEE19056D1915AACD2E51D9970C960AD710F41CB43A2B2D3ADB72DB. Nu s-a lansat aplicația și nu s-a creat distribuție.
- Directorul .verification a fost inspectat, confirmat gol și nefolosit, apoi eliminat; bin și obj au fost păstrate conform fluxului permanent de build. Nicio sursă, istoric, profil sau setare de utilizator nu a fost eliminată.
- După actualizarea deciziei de amânare, verify-release-consistency.ps1 și verify-text-encoding.ps1 au trecut; scanarea a raportat zero mojibake. git diff --check a trecut fără erori de whitespace; au rămas doar avertismentele LF/CRLF deja existente.

## 2026-10-08 — Domeniul 1.6.1 și transferul probelor amânate

- La alegerea utilizatorului, am trecut direct la definirea domeniului și am lăsat probele practice restante pentru ciclul versiunii următoare. Notițele 1.6.1 au fost organizate pe categorii funcționale, cu excluderile și limitele de acceptare/publicare explicite; rămân draft, nu note finale.
- Aliniate CHANGELOG.md, docs/PROJECT-STATUS.md și docs/ROADMAP.md. În docs/ACCEPTANCE-STATUS.md s-a consemnat că A02, A09, A07 și A11 sunt transferate în ciclul următor, dar rămân deschise/neverificate; totalul rămâne 8/12.
- Verificări documentare: verify-release-consistency.ps1 a trecut și confirmă v1.6.0 drept baseline public, cu candidatul 1.6.1 nepublicat; git diff --check a trecut fără erori de whitespace (Git a afișat avertismentele existente LF/CRLF). Nu s-au schimbat codul sau versiunile de build, nu s-a compilat, nu s-au creat pachete, installer, arhive ori release și nu s-au făcut commit/push.

## 2026-10-07 — Pregătirea candidatului local 1.6.1

- Versiunea publică rămâne v1.6.0. Versiunile proiectului aplicației și installerului au fost aliniate la 1.6.1; a fost adăugat `RELEASE-NOTES-1.6.1.md` ca inventar preliminar, cu limitele și verificările manuale rămase. Registrul `docs/RELEASE-STATUS.json`, `CHANGELOG.md`, `README.md`, `PUBLICATION.md`, `docs/PROJECT-STATUS.md` și `docs/ROADMAP.md` disting candidatul local de release-ul public.
- Validatorul `verify-release-consistency.ps1` verifică acum separat baseline-ul public și candidatul local; șirurile sale de control sunt ASCII pentru compatibilitate cu Windows PowerShell 5.1. Testul de localizare a fost actualizat pentru titlul local 1.6.1. `verify-distribution.ps1` cere notele versiunii validate și nu mai afișează mojibake; `verify-all.ps1` folosește candidatul din registrul de release, cu posibilitate de suprascriere explicită.
- `verify-source.ps1 -Mode Quick -NoRestore`: build 0 erori; CoreSmoke 145, WorkflowSmoke 157, RulesSmoke 42, ShortcutsSmoke 95, OpenAiSmoke 47, LocalizationSmoke 1.435 resurse/1.308 șiruri în 8 limbi, EspeakSmoke 132 voci/104 variante; validatorii locali au trecut. `verify-public-pages.ps1` a trecut pentru 8 pagini. Consistența de release a confirmat v1.6.0 ca public și 1.6.1 ca nepublicat. `git diff --check` fără erori de whitespace, cu avertismentele LF/CRLF existente.
- Publicarea incrementală fără a dezactiva calea RID a lăsat în rădăcina buildului un runtimeconfig framework-dependent mai nou decât cel autonom; acest rezultat nu a fost predat. Comanda standard a fost corectată cu `AppendRuntimeIdentifierToOutputPath=false`, `SelfContained=true` și `PublishSelfContained=true`. După această corecție, runtimeconfig indică `includedFrameworks`: .NET 8.0.31 și WindowsDesktop 8.0.31. Verificarea structurală locală: FileVersion 1.6.1.0, ProductVersion 1.6.1, 444 fișiere eSpeak; SHA-256 Orizont.exe `94E91D2FDDEE19056D1915AACD2E51D9970C960AD710F41CB43A2B2D3ADB72DB`, Orizont.dll `AEC62A9C2C2F2C19BFB87B2A54BDEC8896CB51D3B4DEAE594AB9F04F474576F3`.
- `NU1900` indică indisponibilitatea indexului online de vulnerabilități NuGet în mediul acestei rulări; nu a fost declarat audit de securitate. JAWS nu a fost rerulat în etapa de pregătire; punctele manuale rămân deschise conform registrului. Fără installer, arhivă, distribuție, release, commit sau push.
- Executabil local de test: `bin/Release/net8.0-windows10.0.17763.0/Orizont.exe`.

## 2026-10-06 — Tratarea tastei Application în Cititor Orizont

- Confirmare JAWS 2026: înainte de schimbare, în textul curățat, tasta Application anunța numele/instrucțiunile câmpului, dar nu deschidea meniul; `Shift+F10` deschidea meniul. După schimbare, utilizatorul a confirmat că și `Application` deschide meniul.
- Eliminată instrumentarea temporară de diagnostic. În modul Text, `Application` nu mai este interceptată de handler-ele preview ale aplicației, astfel încât WPF `ContextMenuService` să poată trata nativ meniul atașat câmpului. `Shift+F10` își păstrează deschiderea explicită, confirmată de utilizator; WebReader își păstrează tratarea existentă.
- `WorkflowSmoke` 157/157; compilarea autonomă locală a reușit în locația standard `bin\Release\net8.0-windows10.0.17763.0\Orizont.exe`, cu .NET/Windows Desktop 8.0.31 incluse. `git diff --check` fără erori de whitespace; rămân avertismentele LF/CRLF existente. `NU1900` semnalează indisponibilitatea indexului online de audit NuGet.
- Confirmare practică JAWS 2026: `Application` deschide acum meniul contextual în modul Text; `Shift+F10` fusese verificată ca funcțională înainte de schimbare. WebReader și traducerile rămân verificări separate. Nu s-a creat distribuție.

## 2026-10-04 — Meniuri contextuale coerente în rezultatele traducerilor

- Observația utilizatorului a clarificat că ambele traduceri sunt text read-only: DeepL în câmpul `ArticleText` din Cititor Orizont, Google într-o fereastră separată. Google nu avea meniu contextual atașat; în Cititor, tasta Application nu era tratată direct și robust de câmpul text, deși Shift+F10 deschidea meniul existent.
- Am adăugat în rezultatul Google un meniu contextual localizat cu copierea selecției, copierea articolului complet cu atribuirea și sursa, copierea adresei și distribuirea prin e-mail/WhatsApp. Butoanele existente au rămas. Copierea din noul meniu anunță rezultatul prin bara de stare comună. DeepL păstrează meniul existent, iar câmpul text și fereastra Google folosesc aceeași politică pentru Application/Shift+F10; instrucțiunea tastelor este disponibilă în toate cele opt limbi.
- `WorkflowSmoke`: 156/156; `LocalizationSmoke`: 1.435 resurse, 1.308 șiruri UI, opt limbi; verificarea codării: zero mojibake; `git diff --check`: fără erori de whitespace, numai avertismente LF/CRLF. Publicarea locală autonomă a reușit în locația standard `bin\Release\net8.0-windows10.0.17763.0\Orizont.exe`.
- Confirmarea manuală cu JAWS 2026 rămâne necesară: în textul tradus DeepL și Google, Application și Shift+F10 trebuie să deschidă meniul potrivit, JAWS să ajungă în el, iar copierea/distribuirea să rămână funcționale. Nu s-a creat distribuție publică; versiunea publică rămâne v1.6.0.

## 2026-10-04 — Uniformizarea barelor de stare și anunțului DeepL

- Cauza identificată în Cititor Orizont: mesajele DeepL și unele alte acțiuni actualizau direct `Status.Text`, fără `StatusAnnouncer`, în timp ce Google Translate și acțiunile principale foloseau notificarea live UI Automation.
- Toate mesajele dinamice din Cititor Orizont trec acum prin `SetStatus`, care actualizează textul și emite notificarea comună, fără să mute focusul de pe articol. Proprietățile `Polite`, `Focusable=False` și `IsTabStop=False` sunt aliniate între barele din fereastra principală, Cititor Orizont, rezultatul traducerii, răspunsul AI și autentificarea NewsBlur; itemurile NewsBlur au primit explicit aceleași protecții de focus.
- `WorkflowSmoke`: 153/153 verificări trecute, inclusiv contractul de accesibilitate al barelor Cititor/Google/AI și traseul comun de status DeepL. `git diff --check`: fără erori de whitespace; Git a afișat numai avertismentele existente de conversie LF/CRLF.
- Publicare locală autonomă reușită în locația permanentă `bin\Release\net8.0-windows10.0.17763.0\Orizont.exe`; buildul `dotnet publish` a reușit. JAWS 2026 nu a fost verificat în această sesiune și rămâne proba manuală pentru anunțurile de început/final ale traducerii DeepL și păstrarea focusului în articol. Nu s-a creat distribuție publică.

## 2026-10-03 — Utilitar local pentru contorizarea descărcărilor GitHub

- Creat `tools/check-github-downloads.ps1`, un raport PowerShell text, ușor de parcurs cu cititorul de ecran. Interoghează API-ul public GitHub fără token și include numai instalatoarele EXE și arhivele portabile `win-x64`; exclude arhivele-sursă și fișierele SHA-256. La rularea normală păstrează istoricul de comparație separat de datele aplicației, în `%LOCALAPPDATA%\OrizontRSS-DownloadMonitor\history.json`; `-NoSave` permite o verificare fără scriere.
- Test sintetic: 4 fișiere de aplicație din 2 release-uri, total 38, diferență simulată +4; sursa și hash-ul au fost excluse. Test live read-only: gruparea pe release a fost corectată după observarea diferențelor de enumerare JSON între versiunile PowerShell.
- Snapshotul inițial salvat la 3 octombrie 2026: v1.6.0 — 33 (ZIP portabil 16, instalator denumit 1.6.0: 0, `OrizontSetup.exe`: 17); v1.5.4 — 39 (ZIP 14, instalator 25); v1.5.3 — 24 (ZIP 19, instalator 5). Total cumulat: 96. Nu exista un istoric local anterior, deci aceste cifre sunt baza pentru comparațiile următoare, nu o diferență săptămânală confirmată.
- Interogarea API a funcționat în afara mediului izolat; în mediul izolat conexiunea TLS nu a funcționat. Scriptul nu dezactivează validarea certificatelor și păstrează istoricul existent dacă cererea/parcurgerea eșuează. Fără modificări ale aplicației, buildului, distribuțiilor sau release-urilor.

## 2026-10-01 — A03: probă practică a instanței unice cu JAWS 2026

- Scop: completarea probei rămase din audit, fără modificarea codului. JAWS 2026 era pornit. Prima lansare prin calea simplă a pornit copia instalată din LocalAppData; calea a fost identificată, actualizarea de pornire s-a încheiat (7 feeduri reușite, 0 articole noi), iar acea copie a fost închisă normal. Rezultatul A03 de mai jos aparține numai copiei autonome din locația permanentă, lansată explicit prin identificatorul `process:<calea locală>`.
- A doua lansare a aceleiași copii locale a afișat dialogul „Orizont RSS is already open. Only one instance is allowed”, cu buton OK; utilizatorul a confirmat anunțul prin JAWS. După dispariția dialogului a rămas un singur proces Orizont din calea locală, iar utilizatorul a confirmat că navigarea prin articole în prima fereastră funcționează normal. Prima instanță a fost închisă normal, procesul s-a terminat, apoi aceeași copie a repornit și a afișat listele de feeduri/articole. Aplicația a fost lăsată deschisă. La această ultimă repornire, sincronizarea automată autorizată a raportat 1 articol importat din NewsBlur și 2 stări trimise; nu s-au schimbat manual feeduri sau setări. Acești contori nu verifică singuri identitatea ori propagarea unei stări pentru A02. Nu s-a testat NVDA și nu s-a comparat întregul profil înainte/după.
- Actualizate numai `WORKLOG.md`, `docs/ACCEPTANCE-STATUS.md`, `docs/PROJECT-STATUS.md`, `docs/ROADMAP.md` și `docs/MANUAL-REGRESSION-CHECKLIST.md`. A03 este închis local; A02 rămâne P1 deschis. Nu a fost nevoie de compilare pentru documentare: executabilul existent din `bin/Release/net8.0-windows10.0.17763.0/Orizont.exe` rămâne cel de test, fără distribuție nouă.

## 2026-10-01 — Diagnosticarea erorii TLS din auditul NuGet

- Investigație fără schimbarea configurației Windows: în terminalul izolat, `curl.exe` a returnat `SEC_E_NO_CREDENTIALS` pentru `api.nuget.org`, `data.nuget.org`, GitHub și Microsoft. Aceeași cerere către `api.nuget.org` în afara izolării a primit HTTP 200, `ssl_verify_result=0`. Sursa NuGet activă este adresa oficială V3; ceasul local și UTC sunt coerente.
- În afara izolării, `dotnet restore CititorRSS.Jaws.csproj --force-evaluate -p:NuGetAudit=true` a trecut fără NU1900, iar `dotnet list CititorRSS.Jaws.csproj package --vulnerable --include-transitive` a raportat zero pachete cu vulnerabilități cunoscute din sursa curentă. Rezultatul este limitat la data verificării și la pachetele aplicației; nu transformă Full-ul anterior, rulat cu `NuGetAudit=false`, într-un audit.
- Actualizate `BUILDING.md`, `WORKLOG.md`, `docs/ACCEPTANCE-STATUS.md`, `docs/PROJECT-STATUS.md` și `docs/ROADMAP.md` cu cauza observată și fluxul sigur de rerulare. Nu s-au modificat codul, sursele NuGet, TLS/certificatele, datele personale sau distribuțiile. Restore-ul a regenerat numai metadate de build ignorate de Git; executabilul autonom și biblioteca au păstrat hashurile anterioare. Nu este necesară recompilarea pentru aceste note și nu există un executabil nou de test.

## 2026-10-01 — Full sigur într-un checkout separat

- La aprobarea utilizatorului, `tools/verify-source.ps1 -Mode Full` a fost rulat dintr-un worktree Git detașat de la commitul `a870078`, nu din locația copiei autonome de lucru. `NuGetAudit=false` a fost setat numai în procesul de verificare pentru blocajul TLS cunoscut; nu s-a făcut audit de vulnerabilități.
- Aplicația și proiectul instalatorului au compilat cu 0 avertismente și 0 erori. Au trecut CoreSmoke 127/127, WorkflowSmoke 148/148, RulesSmoke 42/42, ShortcutsSmoke 95/95, AiProviderSmoke 47/47, LocalizationSmoke 1.419 resurse/1.294 șiruri UI în opt limbi, eSpeak 132 voci/104 variante, ScaleSmoke 20/20 cu 50.000 de articole sintetice și 1.000 de rânduri WPF off-screen. Au trecut validatorii stricți de localizare, ghiduri, codare, pagini publice și runnerul simulat 28/28. Rezultat final: `SOURCE VALIDATION PASSED (Full)`; nicio distribuție creată.
- Executabilul principal `Orizont.exe` a păstrat SHA-256 `E4AE310314FB669677F394E3B271AE5EC9EC44CF5F61B0856B93CF7B52D3211C`, iar `Orizont.dll` hashul deja consemnat în `docs/ACCEPTANCE-STATUS.md`. Checkoutul de test nu avea modificări sau fișiere neignorate; a fost eliminat după verificarea că ținta este exact folderul temporar din spațiul proiectului. Profilul și conturile personale nu au fost accesate; nu s-a făcut verificare nouă cu JAWS.
- Consemnată în `BUILDING.md` metoda reproductibilă pentru viitoarele rulări Full care să nu suprascrie copia autonomă. Actualizate registrul de acceptare, statusul și foaia de parcurs; A12 rămâne deschis pentru probele practice și revizia lingvistică.
- Fișiere documentare atinse: `BUILDING.md`, `WORKLOG.md`, `docs/ACCEPTANCE-STATUS.md`, `docs/PROJECT-STATUS.md`, `docs/ROADMAP.md`. După aceste editări au trecut verificarea codării UTF-8 (zero mojibake) și `git diff --check` (fără erori de whitespace; numai avertismentele LF/CRLF existente). Nu era necesară recompilarea pentru editări de documentație: nu există executabil nou; linkul de test rămâne către copia autonomă existentă din locația standard.

## 2026-10-01 — Punctul 12/A12: registru de acceptare și ghiduri sincronizate

- Scop: separarea stării curente a celor 12 puncte de istoric, fără schimbarea funcționalității aplicației. Creat `docs/ACCEPTANCE-STATUS.md` cu dovada, limita și pasul rămas pentru fiecare punct; legat din `docs/PROJECT-STATUS.md` și `docs/ROADMAP.md`. Marcate explicit secțiunile istorice, corectată afirmația depășită că pornirea copiei autonome era încă neverificată și eliminate două prefixe `+##` greșite. Din lista curentă de idei a fost scoasă autoetichetarea deja implementată; intrările istorice au rămas.
- Cele opt ghiduri `docs/user-guides/Ghid-utilizator-Orizont-RSS*.html` descriu acum toți cei patru furnizori AI, traducerea Google/DeepL, modul Text/WebReader, salvarea TXT/RTF și excluderea cheilor/sesiunii NewsBlur din backup. Afirmațiile au fost comparate cu `Storage/BackupPolicy.cs` și starea consemnată a aplicației. Aceasta este corecție de conținut, nu revizie lingvistică umană a celor opt limbi.
- Inspecția `App.xaml.cs` a arătat că raportul tehnic scrie textul excepției. Nu putem garanta absența oricărei informații sensibile în raport; ghidurile recomandă verificarea lui înainte de partajare, iar limita este în registru. Codul raportării nu a fost schimbat în această etapă.
- Verificări: `verify-user-guides.ps1` trece pentru toate cele șapte traduceri (structură identică, zero marcatori); fiecare dintre cele opt ghiduri conține furnizorii AI și comenzile actualizate; `verify-text-encoding.ps1` raportează zero mojibake; `git diff --check` nu raportează erori, numai avertismentele LF/CRLF cunoscute. Nu s-a rulat Full: runnerul implicit recompilă în locația copiei autonome, iar aceasta trebuie păstrată. Nu s-au schimbat codul aplicației sau datele personale și nu s-a creat distribuție. Executabilul local existent rămâne `bin/Release/net8.0-windows10.0.17763.0/Orizont.exe`.

## 2026-10-01 — Testul WorkflowSmoke se închide corect

- Scop: diagnosticarea blocajului rămas la reluarea verificărilor. Singurul fișier de cod modificat este `tests/WorkflowSmoke/Program.cs`. Cele 148 de scenarii sintetice ajungeau la final, dar așteptarea prin `DispatcherFrame` putea lăsa procesul deschis fără raport.
- Înlocuită așteptarea testului cu o coadă de continuări pe același fir STA, cu limită de 45 de secunde și eroare explicită la depășirea ei. Nu s-au schimbat codul aplicației, scenariile sau datele personale.
- Verificare în artefacte izolate: compilare și rulare `WorkflowSmoke` 148/148, exit code 0; două relansări consecutive ale executabilului test au trecut 148/148, exit code 0. Testul nu a afișat ferestre și nu a accesat profilul, AI sau NewsBlur. Restul suitelor trecuseră la verificarea precedentă; verificarea completă nu a fost reluată astăzi.
- Eroarea de căutare a fișierului `CititorRSS.Jaws.csproj` din prima încercare cu artefacte externe aparține `LocalizationSmoke`, care caută rădăcina proiectului pornind din directorul propriului executabil; nu este eroare `WorkflowSmoke`. Ultimul a fost rerulat cu artefacte sub proiect.
- Executabilul standard Orizont RSS nu a fost recompilat; nu s-a creat distribuție, release, commit sau push. Folderul diagnostic izolat din `.verification` (495 fișiere, 54.453.202 bytes) a fost eliminat după verificări.

## 2026-09-30 — Verificări izolate după curățare

- Verificări automate trecute: CoreSmoke 127; RulesSmoke 42; ShortcutsSmoke 95; OpenAiSmoke 47; LocalizationSmoke 1.419 resurse și 1.294 șiruri UI; EspeakSmoke 132 voci/104 variante; ScaleSmoke 20 verificări pentru 50.000 de articole sintetice și layout WPF cu 1.000 de rânduri. Validatorii stricți au trecut: 1.419 chei pentru fiecare dintre cele șapte limbi localizate, ghiduri în șapte limbi, zero mojibake, opt pagini publice și 28 verificări simulate ale runnerului.
- Instalatorul a compilat în directorul temporar `.verification` cu 0 avertismente și 0 erori. Copia autonomă existentă a trecut `verify-distribution.ps1`: versiunea 1.6.0.0, .NET 8.0.31 inclus și 444 fișiere de date eSpeak. Verificatorul a identificat un singur fișier generat nepermis, `Orizont.pdb` (257.880 bytes); a fost eliminat numai acest simbol de depanare, apoi verificarea a trecut. Executabilul nu a fost recompilat sau modificat; la verificarea ulterioară avea SHA-256 `E4AE310314FB669677F394E3B271AE5EC9EC44CF5F61B0856B93CF7B52D3211C`.
- `WorkflowSmoke` nu a produs raport la reluarea din 30 septembrie cu artefacte în proiect și a fost oprit după ce a rămas deschis peste un minut. Prima încercare, cu artefacte în afara proiectului, eșuase separat în `LocalizationSmoke` la găsirea fișierului csproj; atribuirea inițială către `WorkflowSmoke` a fost greșită. Celelalte suite au fost executate pe rând cu callbackuri sintetice, fără apeluri la API-urile AI/NewsBlur sau acces la profilul utilizatorului. Restaurările au avut `NuGetAudit=false` din cauza limitei TLS documentate; nu constituie audit NuGet.
- Utilizatorul a clarificat că experimentul vizual a fost întrerupt de epuizarea temporară a tokenilor ChatGPT; acest lucru nu constituie o eroare confirmată a aplicației. Înaintea întreruperii, `Shift+F10` afișase în Cititor Orizont grupurile de acțiuni, iar meniurile de salvare TXT/RTF și AI/traducere erau vizibile. Ultimul snapshot nu mai găsea procesul Orizont, dar motivul nu a fost confirmat; nu a apărut raport nou în `%LocalAppData%\\CititorRSS-JAWS\\diagnostic` și nici eveniment relevant în jurnalul Application consultat. JAWS 2026 nu rula, deci anunțurile vocale nu au fost verificate. Acest fapt este separat de `WorkflowSmoke`, o probă automată distinctă oprită după ce a rămas fără raport.
- Testele au folosit `.verification` și nu au suprascris executabilul permanent. Artefactele temporare sunt eliminate după înregistrarea rezultatelor. Fără schimbări de cod, distribuție, release, commit sau push.

## 2026-09-30 — Pornirea reală după curățare și limita auditului NuGet

- Folosit computer-use pentru verificarea ferestrei reale. Prima lansare prin calea simplă a rezolvat copia instalată din LocalAppData/Programs; identitatea a fost verificată și această pornire nu a fost atribuită buildului de lucru. Închisă normal copia instalată; lansarea explicită prin identificatorul `process:<calea completă>` a pornit executabilul corect din `bin/Release/net8.0-windows10.0.17763.0`.
- Confirmat procesul 6092 în această sesiune: calea executabilului din proiect, Responding=True, hostfxr.dll/hostpolicy.dll/coreclr.dll încărcate din același folder. Fereastra Orizont RSS 1.6.0 afișează feeduri, articole și progres NewsBlur; nu a apărut dialog de runtime. Profilul existent și sincronizarea automată au fost folosite conform autorizării permanente.
- Observația UI Automation găsește lista Articole fără vechiul HelpText lung. Focusul observat este în căutare; Ctrl+2 nu a produs o schimbare confirmată în snapshot. Instrumentul a raportat repetat intervenția utilizatorului și a blocat comenzile ulterioare. Oprit testul interactiv pentru a evita interferența; meniurile, focusul, tastele și JAWS nu sunt declarate trecute. Aplicația de lucru a rămas deschisă.
- Verificare directă read-only a indexului NuGet: eșec TLS, cu HttpRequestException/AuthenticationException și Win32Exception «No credentials are available in the security package». Nu s-a dezactivat verificarea certificatelor; nu se declară auditul vulnerabilităților validat.
- Actualizate PROJECT-STATUS, ROADMAP și registrul de recuperare. Fără schimbări în cod, rebuild, distribuție sau push; executabilul autonom rămâne cel verificat la curățare.

## 2026-09-30 — Curățarea artefactelor și revenirea la locația permanentă

- La cererea explicită de curățare, inventariate directoarele generate din proiect. Păstrată locația proiectului; nu există necesitatea mutării surselor. Proiectele vecine și arhivele de release nu sunt reziduuri ale acestei intervenții și au rămas intacte.
- Eliminate 11.297 fișiere, total 1.502.296.369 bytes: `bin/Debug`, vechiul `bin/Release` mixt, `obj`, `packaging/installer/bin` și `obj`, respectiv `bin`/`obj` din cele opt proiecte de test. Fiecare țintă a fost rezolvată în interiorul proiectului și verificată pentru absența fișierelor urmărite de Git, a settings.json/feeds.json și a punctelor de redirecționare. Nu erau procese Orizont active.
- Mutată integral copia autonomă din `bin/OrizontRSS-Test-1.6.0` în `bin/Release/net8.0-windows10.0.17763.0`. Verificate toate cele 948 de fișiere prin SHA-256 înainte/după mutare: identice. Total păstrat 221.660.870 bytes; cifra anterioară de 259 fișiere număra numai nivelul superior.
- Fișierele generate șterse nu au fost trimise în Coș; se regenerează din surse prin restaurare/compilare. Sursele, resursele, testele, .git, checkpointul și profilul personal sunt intacte. Nicio recompilare sau pornire în această intervenție; codul binar păstrat este identic, iar validarea practică rămâne deschisă.
- Actualizate PROJECT-STATUS, ROADMAP, registrul de recuperare și BUILDING. Executabilul curent: `bin/Release/net8.0-windows10.0.17763.0/Orizont.exe`. Fără distribuție sau push.

## 2026-09-30 — Fixarea surselor într-un punct local de revenire

- La solicitarea utilizatorului privind repararea situației și păstrarea lucrărilor, verificat registrul Git: 102 intrări inițiale, inclusiv fișiere noi încă neurmărite; acestea reprezintă mai multe sesiuni. Codul A09, resursele A07 și testele A11 sunt prezente în proiect.
- Pregătit commit local al stării acumulate și eticheta `checkpoint-local-2026-09-30`; fără push. Inventarul fișierelor noi conține surse, teste, documentație și manifeste. Verificarea limitată pentru forme uzuale de chei nu a găsit potriviri; aceasta nu constituie audit complet de secrete. Artefactele bin/obj și profilul personal sunt excluse.
- Adăugat `docs/RECOVERY-2026-09-30.md`, actualizate PROJECT-STATUS și ROADMAP. Înregistrat hashul bibliotecii compilate Orizont.dll; hashul apphostului Orizont.exe nu identifică singur codul aplicației.
- Corectată interpretarea diagnosticului: dependența de .NET nu explică singură dialogul repetat când runtime-ul este instalat. Pornirea copiei autonome rămâne neconfirmată; nu au fost rulate din nou suitele pentru această intervenție exclusiv documentară și de versionare.
- Verificarea diferenței pregătite pentru commit a găsit două linii goale suplimentare la sfârșitul fișierelor noi `tests/ShortcutsSmoke/Program.cs` și `ShortcutsSmoke.csproj`. Sunt păstrate în checkpoint pentru fidelitatea stării; nu sunt erori de compilare. Aceste fișiere neurmărite anterior nu erau acoperite de verificarea simplă `git diff --check`.

## 2026-09-28 — Salvare TXT/RTF disponibilă în Cititor Orizont

- Adăugat submeniul „Salvează articolul” cu opțiunile TXT și RTF atât în meniul contextual (`Shift+F10`), cât și în meniul de sus „Cititor”. Comenzile funcționează în modurile Text și WebReader prin aceeași acțiune.
- Salvarea folosește folderul deja configurat în Setări → Setări aplicație, păstrează textul afișat și atribuirea traducerii, plus linkul către Orizont RSS și URL-ul sursei; succesul/eșecul este anunțat în bara de stare.
- Verificări: WorkflowSmoke 136/136 (meniuri, localizarea engleză, salvarea TXT/RTF din cititor și footer), CoreSmoke 127/127, LocalizationSmoke 1.390 resurse / 1.265 referințe UI; build Release 0 erori, avertisment NU1900 privind imposibilitatea accesării indexului de vulnerabilități NuGet.
- Confirmarea cu cititorul de ecran pentru găsirea comenzilor, anunțul căii și conținutul fișierelor rămâne necesară. Fără distribuție, release, commit sau push.
- Executabil local de test: `bin/Release/net8.0-windows10.0.17763.0/Orizont.exe`.

## 2026-09-28 — Punctul 8/A08: extinderea testelor pentru traducere, export și proveniență

- Utilizatorul a observat corect că punctul 7 este ultimul închis complet; punctul 8 era implementat, dar acceptarea manuală era numai parțială. ROADMAP și PROJECT-STATUS au fost clarificate ca să nu echivaleze „implementat” cu „închis”.
- `tests/WorkflowSmoke/Program.cs` verifică acum contextele de distribuire pentru fereastra principală și Cititor Orizont, textul complet partajat din fereastra Google Translate, documentele AI traduse cu furnizor/limbă și răspunsurile AI obișnuite fără etichetă de traducere falsă.
- Rezultate: WorkflowSmoke 131/131; CoreSmoke 127/127; build Release în folderul permanent 0 erori, avertisment NU1900 pentru indisponibilitatea indexului de vulnerabilități NuGet. Testele sunt sintetice: fără profil, rețea, clipboard sau lansarea aplicațiilor externe.
- Utilizatorul a confirmat practic că „Copiază articolul complet” din Cititor Orizont include linkul paginii aplicației și sursa articolului. Modul cititorului și cititorul de ecran folosit nu au fost precizate.
- Confirmarea practică rămâne parțială. Sunt încă necesare scenarii în modurile Text/WebReader, răspuns AI, export TXT/RTF și e-mail/WhatsApp, inclusiv situația textelor lungi; punctul 8 nu este închis. Următorul test manual propus: export TXT și verificarea subsolului în fișier.
- Executabilul local de test rămâne `bin/Release/net8.0-windows10.0.17763.0/Orizont.exe`. Fără distribuție, release, commit sau push.

## 2026-09-28 — Punctul A02: raport de pornire și acord pentru verificarea contului curent

- Utilizatorul a relatat că la fiecare pornire aude „Oglindire NewsBlur x din y”; deci în configurația actuală este activă oglindirea NewsBlur la pornire. La această pornire s-a auzit separat și „actualizare încheiată”; nu se confundă cu oglindirea NewsBlur.
- Utilizatorul a precizat că intervalul de sincronizare periodică este 30 de minute și a autorizat explicit testarea A02 pe contul NewsBlur curent, acceptând efectele sincronizării. Acordul general din 28 septembrie acoperă și confirmările din aplicație care sunt clar legate de test, fără reconfirmare; dacă țintele ori efectul ies din scenariu sau sunt ambigue, testul se oprește. Intervalul periodic rămâne neschimbat.
- Planul inițial izola o singură setare, dar utilizatorul a raportat că a debifat toate opțiunile care țin de NewsBlur. După repornire, utilizatorul a confirmat că feedurile nu se mai oglindesc: oprirea completă a NewsBlur la pornire este confirmată practic. Apoi, cu numai sincronizarea feedurilor/folderelor activă, utilizatorul a primit „Oglindire NewsBlur, 56 reușite, 2 cu eroare”; aceasta confirmă că oglindirea structurală pornește, iar cele două erori nu pot fi diagnosticate din contor singur. Cu numai sincronizarea articolelor/stărilor activă, utilizatorul confirmă sincronizarea articolelor, dar nu auzea informații despre stări. Inspecția codului a găsit două probleme de anunț: rezumatul inițial omitea contorii stărilor, iar actualizarea RSS ulterioară suprascria mesajul NewsBlur. Rezumatul bidirecțional localizat este acum păstrat și anunțat după terminarea fallback-ului RSS. Utilizatorul confirmă că soluția funcționează și că anunțul despre stări ajunge acum prin cititorul de ecran. Build Release în locația permanentă: 0 erori, avertisment NU1900 pentru indisponibilitatea indexului de vulnerabilități NuGet; CoreSmoke 127/127, WorkflowSmoke 125/125 și LocalizationSmoke 1.390 resurse / 1.265 șiruri în opt limbi au trecut. Verificarea codării a găsit zero mojibake. Rămâne verificarea unui transfer real de stare; confirmarea anunțului nu dovedește singură propagarea stării între Orizont și NewsBlur. Fără distribuție.
- Doar documentația actualizată (`docs/ROADMAP.md`, `docs/PROJECT-STATUS.md`, `docs/MANUAL-REGRESSION-CHECKLIST.md`, `WORKLOG.md`). La prima consemnare nu se modificaseră setările și nu se pornise manual o sincronizare; utilizatorul a schimbat ulterior setările în interfața aplicației. Computer-use nu expune fereastra nativă în acest mediu, așadar următoarea schimbare de bifă trebuie efectuată de utilizator în interfața accesibilă. Fără build/distribuție.

## 2026-09-28 — Autorizație generală pentru lucrările Orizont RSS

- Utilizatorul a autorizat să nu i se mai ceară acordul pentru fiecare acțiune obișnuită strict legată de aplicația Orizont RSS, inclusiv testele de sincronizare cu contul NewsBlur curent. Autorizația este consemnată în `AGENTS.md`.
- Acordul acoperă confirmările și efectele obișnuite ale testelor clar încadrate în scenariul Orizont RSS; nu se extinde la alte proiecte/sisteme sau operații cu ținte ori efecte ambigue. Fără distribuție/release fără cerere expresă.
- Nicio acțiune de sincronizare nouă sau modificare a setărilor nu a avut loc la această consemnare. Fără build/distribuție.

## 2026-09-28 — Confirmare practică A01: identitatea articolului

- După scenariul recomandat cu JAWS, utilizatorul a confirmat că selecția unui articol nou în timpul încărcării nu îi transferă conținutul/sursa/starea articolului anterior și că reîncărcarea Cititorului Orizont rămâne asociată articolului deschis inițial. A01 este închis local.
- Următorul punct practic este A02 — verificarea bifelor de sincronizare la pornire. Inițial s-a recomandat un profil de test; la 28 septembrie utilizatorul a autorizat explicit, pentru această sesiune, verificarea pe contul curent și a acceptat efectele sincronizării. Detaliile acordului și limitele sunt consemnate în intrarea A02 de mai sus.
- Doar documentație actualizată: `docs/ROADMAP.md`, `docs/PROJECT-STATUS.md`, `docs/MANUAL-REGRESSION-CHECKLIST.md` și `WORKLOG.md`. Fără modificări de cod, rebuild, teste automate, distribuție, release, commit sau push; executabilul local existent rămâne neschimbat.

## 27 septembrie 2026 — Confirmare JAWS pentru punctul 7

După testarea cerută a răspunsurilor AI pornite atât din fereastra principală, cât și din Cititor Orizont, utilizatorul a confirmat: „functioneaza.” Înregistrată acceptarea practică pentru ambele trasee, inclusiv F9 pentru pornire/pauză/continuare și Escape pentru oprire. Punctul 7 este închis local; confirmarea nu este extinsă la NVDA.

Nu s-a modificat codul și nu a fost necesară recompilarea; rămâne executabilul local de test produs anterior: `bin/Release/net8.0-windows10.0.17763.0/Orizont.exe`. Nu s-a creat distribuție.

## 27 septembrie 2026 — Punctul 7: vocea răspunsurilor AI din Cititor Orizont

Remediată cauza confirmată A06: răspunsul AI cerut din Cititor Orizont deschidea `AiResponseWindow` fără `SpeechService`, deci comenzile de citire vocală nu puteau folosi motorul/vocea configurate. Fereastra este creată acum cu instanța comună primită de Cititor Orizont. Serviciul vocal a devenit parametru obligatoriu, iar constructorul refuză explicit `null`; traseul din fereastra principală continuă să transmită aceeași instanță. F9 configurabil și Escape pentru oprire au rămas neschimbate.

`WorkflowSmoke` adaugă verificări pentru serviciul comun în traseul Cititor Orizont → răspuns AI și pentru respingerea serviciului absent. Teste: WorkflowSmoke **119/119**; Quick complet prin `tools/verify-source.ps1 -Mode Quick -NoRestore` a trecut — CoreSmoke 120/120, RulesSmoke 42, ShortcutsSmoke 95, AiProviderSmoke 47, LocalizationSmoke 1.389/1.266, eSpeak 132/104 și validatorii Quick. Compilarea aplicației Release: 0 erori; avertisment NU1900 pentru indexul online de vulnerabilități NuGet indisponibil. Nu s-au folosit chei API, profil personal, rețea sau ferestre vizibile în teste; nu s-a construit installer și nu s-a creat distribuție.

Executabil local de test: `bin/Release/net8.0-windows10.0.17763.0/Orizont.exe`. Rămâne testul practic cerut în checklist cu JAWS, în răspunsul AI pornit din lista principală și din Cititor Orizont; nu declarăm accesibilitatea confirmată doar din testele automate.

## 27 septembrie 2026 — Confirmare utilizator: actualizatorul funcționează

Utilizatorul a confirmat: „folosesc ultima versiune, deci functioneaza.” Înregistrată confirmarea funcționalității actualizatorului în versiunea curentă și închis local punctul 6 al foii de parcurs. Confirmarea nu este extinsă la instalarea reală a unui release: nu s-a descărcat și nu s-a lansat instalatorul.

## 27 septembrie 2026 — Punctul 6: actualizator cu integritate și salvare înainte de instalare

Corectat fluxul actualizărilor fără a crea distribuție și fără a descărca/instala un release real. `UpdateCheckerService` acceptă numai perechea de asseturi exactă instalator–`.sha256`, nu mai poate selecta sidecarul ca executabil și nu mai folosește pagina GitHub drept fallback de download. Verifică HTTP, limita de 512 MiB, lungimea completă, SHA-256 constant-time și antetul PE; checksumul este citit cu limită strictă de 8 KiB. Descărcarea validată este păstrată temporar și curățată la anulare/eșec/ieșirea procesului installer.

Dialogul de actualizare descarcă și verifică, dar nu pornește instalatorul. După confirmare, fereastra principală așteaptă sincronizările active, capturează sesiunea, salvează feedurile și setările și numai apoi lansează fișierul verificat. Dacă salvarea ori pornirea eșuează, aplicația rămâne deschisă, instalatorul nu este lansat în cazul eșecului salvării și fișierul temporar este eliberat. Verificarea manuală raportează distinct eroarea HTTP/rețea față de versiunea la zi; verificarea automată anunță eroarea în bara de stare.

Localizare nouă în toate cele opt limbi pentru eroarea verificării, eșecul salvării, eșecul pornirii, succesul pregătirii și anulare. CoreSmoke conține 13 verificări sintetice pentru ordinea asseturilor, lipsa instalatorului, HTTP 403/503, etichetă de versiune absentă, versiune la zi, hash/PE corecte, hash greșit, transfer incomplet, curățarea fișierelor și oprirea lansării la eșecul salvării. CoreSmoke **120/120**; WorkflowSmoke **117/117** (testele updaterului au fost ținute în CoreSmoke pentru a nu amesteca IO cu dispatcherul WPF); LocalizationSmoke **1.389 resurse / 1.266 șiruri**. `tools/verify-source.ps1 -Mode Full -NoRestore`: toate suitele și validatorii au trecut; aplicația și installerul au compilat fără erori. Avertismentul `NU1900` arată că indexul online NuGet nu a putut fi accesat, nu o eroare de build.

Executabil local de test: `bin/Release/net8.0-windows10.0.17763.0/Orizont.exe`. Rămâne verificarea manuală țintită cu JAWS/NVDA pentru anunțul rezultatului la zi/eroare și focusul dialogului. Nu s-a folosit profil personal, nu s-a accesat rețeaua în testele updaterului, nu s-a pornit un installer real și nu s-a făcut distribuție, commit sau push.

Controale finale după actualizarea documentelor: `verify-text-encoding.ps1` raportează zero mojibake; `git diff --check` iese cu cod 0 și fără erori de whitespace. Git afișează doar avertismentele existente că unele fișiere LF pot fi convertite în CRLF; normalizarea `.gitattributes` rămâne amânată separat, conform foii de parcurs.
## 27 septembrie 2026 — Punctul 4: o singură instanță și protecția profilului

La alegerea utilizatorului a fost implementată politica de o singură instanță. `Services/SingleInstanceGuard.cs` deține un mutex numit per sesiune Windows pe durata procesului. Controlul se face la începutul `App.OnStartup`, înainte de încărcarea limbii din FeedStore sau deschiderea MainWindow. La a doua lansare nu se deschide profilul: apare un MessageBox localizat după limba Windows, care spune că aplicația este deja deschisă și indică Alt+Tab pentru revenire. Închiderea normală eliberează mutexul; terminarea anormală îl abandonează, iar următorul proces îl poate prelua.

`WorkflowSmoke` verifică sintetic că prima instanță obține mutexul, un al doilea thread/proces concurent este refuzat și după eliberare o nouă instanță îl poate obține: **117/117** verificări totale. Mesajul a fost adăugat în toate cele opt resurse UI. Checklistul manual adaugă a doua lansare sub JAWS/NVDA, Enter, revenirea la prima instanță și pornirea după închidere. Nu a fost lansată aplicația peste profilul real; testul cu două procese reale și cititor de ecran este lăsat utilizatorului.

Fișiere: `App.xaml.cs`, `Services/SingleInstanceGuard.cs`, `Resources/UiStrings*.resx`, `tests/WorkflowSmoke/Program.cs`, `docs/MANUAL-REGRESSION-CHECKLIST.md`, `docs/ROADMAP.md`, `docs/PROJECT-STATUS.md`. Validarea Full a trecut: CoreSmoke 107, WorkflowSmoke 117, RulesSmoke 42, ShortcutsSmoke 95, AiProviderSmoke 47, LocalizationSmoke 1.383 resurse/1.260 șiruri, eSpeak 132 voci/104 variante, ScaleSmoke 12/50.000, validatorii de localizare/ghiduri/encodare/pagini și runnerul 28/28. Buildurile aplicației și proiectului installer au 0 erori; avertisment NU1900 semnalează inaccesibilitatea indexului online de vulnerabilități NuGet, nu un eșec de compilare. `git diff --check` nu a raportat erori de whitespace; avertismentele LF/CRLF sunt cele existente și nu au fost normalizate. Executabilul local standard: `bin/Release/net8.0-windows10.0.17763.0/Orizont.exe`. Nu s-a creat distribuție, nu s-a folosit profilul personal și nu s-a făcut commit/push. Verificarea reală cu două lansări și JAWS/NVDA rămâne deschisă.

Test manual parțial raportat de utilizator, 27 septembrie 2026: dialogul celei de-a doua porniri este anunțat în engleză când Windows este în engleză și prezintă butonul unic `OK`. După închiderea lui, prima fereastră a rămas deschisă cu articolele folderului selectat vizibile. Nu s-a confirmat încă o comandă de navigare/interacțiune după revenire, iar cititorul de ecran folosit nu a fost specificat.

## 27 septembrie 2026 — Punctul 5: backup fidel și reaplicarea preferințelor

Completată `Storage/BackupPolicy.cs` cu preferințele nesensibile omise: verificarea actualizărilor la pornire, alertele sonore și opțiunile lor, cele două sincronizări NewsBlur la pornire, modul Cititor Orizont și modul implicit de deschidere a articolului. `NewsBlurAutoSyncEnabled` era deja inclus. Cheile API și acreditările/sesiunea NewsBlur continuă să fie excluse.

După restaurare, `MainWindow.ApplyRestoredRuntimeSettings()` reaplică scurtăturile, indicațiile meniului, tema, motorul vocal și timerul de sincronizare periodică. `WorkflowSmoke` verifică proprietățile prin serializare JSON și deserializare sintetică, excluderea secretelor și reaplicarea setărilor runtime: **114/114**. Rularea finală `tools/verify-source.ps1 -Mode Full -NoRestore` a trecut după extinderea testului: CoreSmoke 107, WorkflowSmoke 114, RulesSmoke 42, ShortcutsSmoke 95, OpenAiSmoke 47, LocalizationSmoke 1.382 resurse/1.259 șiruri, eSpeak 132 voci/104 variante, ScaleSmoke 12/50.000, validatorii de localizare/ghiduri/encodare/pagini și orchestratorul 28/28. Buildurile aplicației și instalatorului: 0 erori; avertisment NU1900 deoarece indexul online de vulnerabilități NuGet nu a putut fi accesat.

Limite: nu s-a importat un backup real, nu s-a folosit profilul utilizatorului și nu s-a verificat manual dialogul de restaurare sau JAWS. Punctul 5 este verificat automat pentru date sintetice; verificarea manuală prin UI într-un profil de test rămâne recomandată. Executabil local recompilat: `bin/Release/net8.0-windows10.0.17763.0/Orizont.exe`. Fără distribuție, instalare, commit sau push.

La momentul intervenției pentru punctul 5, punctul 4 nu fusese încă modificat; a fost abordat separat în intrarea imediat următoare a jurnalului.

## 27 septembrie 2026 — Sesiunea 1: teste comune, identitatea articolului, pornire NewsBlur

Autorizare: utilizatorul a cerut începerea primei sesiuni, punctele 1–3. Comportamente protejate: actualizare manuală/periodică, logica NewsBlur de oglindire/dezabonare, scurtături, meniuri, voce, footer, profil și locația permanentă a compilării. Nu s-au remediat anticipat constatările A03–A09/A11–A12 în afara celor necesare acestei sesiuni.

Au fost separate operațiile externe ale comenzilor de articol prin `Services/Content/ArticleCommandPorts.cs` și `MainWindow.ArticleCommands.cs`, cu aceleași servicii reale în producție; `Properties/AssemblyInfo.cs` permite testului WorkflowSmoke acces intern. Evenimentele UI apelează metode Task testabile în MainWindow. Descărcarea, DeepL, Google și cititorul capturează articolul; callbackul de reîncărcare capturează adresa lui. O revizie de cerere/selecție împiedică afișarea rezultatelor vechi, inclusiv A–B–A, cereri inversate și după salvare. Rezultatele devenite nerelevante nu deschid ferestre și nu mută focusul. Mesajele și iconițele erorilor curente sunt păstrate.

`MainWindow.Startup.cs` conține orchestrarea de pornire testabilă: cele două bife NewsBlur sunt independente de opțiunea periodică; dacă sincronizarea articolelor NewsBlur este oprită, actualizarea generală de pornire, când este bifată, folosește RSS direct. Lista de feeduri se obține după eventuala oglindire. Închiderea între etape împiedică începerea următoarei operații, iar timerul periodic se configurează după etapele de pornire.

`tests/WorkflowSmoke` execută comenzile reale cu articole sintetice și callbackuri în locul rețelei, stocării și dialogurilor. Prima probă a infrastructurii a întâlnit limitarea DPAPI a mediului; testul folosește acum un callback sintetic și nu cere acces la chei sau profil. Cu logica inițială au fost reproduse 26 de eșecuri din 71 de verificări. După remediere: 71/71, apoi 86/86 după extinderea scenariilor. Cele 64 de combinații ale bifelor sunt incluse. Nu au fost arătate ferestre sau accesate date personale.

`tools/verify-source.ps1` este intrarea comună local/CI/verify-all. Include toate cele opt suite, validatorii și modurile Quick/Full; nu produce distribuții. `tools/test-validation-runner.ps1` verifică inventarul și oprirea imediată la erori prin procese simulate. Au fost actualizate `.github/workflows/ci.yml`, `tools/verify-all.ps1`, BUILDING și checklistul manual. Rularea Full cu dependențele deja restaurate a trecut: CoreSmoke 107, WorkflowSmoke 86, RulesSmoke 42, ShortcutsSmoke 95, AiProviderSmoke 47, LocalizationSmoke 1.382/1.259, eSpeak 132 voci/104 variante, ScaleSmoke 12/50.000 articole, localizare strictă, ghiduri, codare, pagini locale. Testul orchestratorului a fost extins ulterior și reverificat separat pentru inventarul tuturor proiectelor și legătura CI/verify-all. Compilări Release fără erori, avertismente NU1900; nu se declară audit NuGet reușit.

Progres consemnat în ROADMAP și PROJECT-STATUS: punctul 1 închis pentru infrastructură, punctele 2 și 3 implementate/verificate automat și în așteptarea verificării practice JAWS/pornire. Testul final al orchestratorului: 28/28. Executabil: `bin/Release/net8.0-windows10.0.17763.0/Orizont.exe`. Fără distribuție, instalare, commit, push sau experiment nou pe profilul utilizatorului. Verificarea CI pe GitHub nu a fost executată, doar configurația locală a fost actualizată.

## 27 septembrie 2026 — Parcurs de consolidare în 12 puncte

La cererea utilizatorului, constatările auditului au fost transformate într-o listă ordonată de lucrări în docs/ROADMAP.md, cu criterii de acceptare pentru fiecare punct, stări de progres și condiții de izolare/verificare manuală. docs/PROJECT-STATUS.md consemnează 0/12 închise, toate neîncepute, și următorul pas propus. Acest jurnal consemnează intervenția documentară. Raportul de audit rămâne neschimbat, ca bază a planului.

Nu s-a modificat codul, nu s-au executat teste funcționale noi și nu s-au folosit date personale. Verificarea acestei intervenții: diff --check pentru cele trei documente și controlul celor 12 puncte, al mapării unice A01–A12 și al stării neîncepute. Nu este necesară recompilarea pentru această modificare documentară; nu a fost creat un executabil nou, o distribuție sau o publicare.

## 27 septembrie 2026 — Audit sever, fără remedieri funcționale

La cererea utilizatorului, auditate codul, localizările, protecția datelor, sincronizarea, actualizarea, testele și documentele de lucru. Raport: `docs/AUDIT-2026-09-27.md`, cu 12 constatări prioritizate, dovezi, limite și propuneri. Probleme importante: identitatea articolului după operații asincrone, bife NewsBlur neconsultate la pornire, protecția insuficientă între instanțe, fluxul actualizării, preferințe omise din backup, serviciu vocal absent în răspunsul AI din cititor și texte care ocolesc localizarea. Nu sunt declarate reparate.

Rulate succesiv CoreSmoke 107, RulesSmoke 42, ShortcutsSmoke 95, ScaleSmoke 12/50.000 articole, AiProviderSmoke 47, LocalizationSmoke 1.382 resurse/1.259 referințe și eSpeakSmoke: toate trecute. Validator strict de localizare, ghiduri, codarea textelor inventariate și pagini publice locale: trecute. Probe sintetice în memorie au reprodus pierderea unor preferințe în backup și etichetele românești din exportul en-US. Instalatorul nu avea fișierul de dependențe pentru --no-restore; buildul cu restore a reușit, 0 erori și 2 NU1900. Auditul vulnerabilităților NuGet nu este validat. Git diff --check fără erori. Fără acces la profilul personal, teste live AI/NewsBlur, verificare JAWS nouă, instalare, distribuție, commit sau push. Modificate numai documentele; codul funcțional și schimbările preexistente sunt păstrate.

## 26 septembrie 2026 — Normalizarea Git amânată

La cererea utilizatorului, normalizarea completă a liniilor LF/CRLF prin `.gitattributes` rămâne o sarcină viitoare, fără termen fix. Va fi executată numai când arborele de lucru este curat, într-o intervenție separată, cu revizuirea diferențelor și retestare înainte de orice commit sau publicare.

## 26 septembrie 2026 — Curățare tehnică, test la scară și audit promoțional

Pentru etapa sigură din foaia de parcurs au fost finalizate verificări locale, fără acces la datele utilizatorului și fără publicare. A fost adăugat `.gitattributes` pentru normalizarea controlată a textelor și marcarea fișierelor binare. Renormalizarea în masă nu a fost executată: arborele de lucru conține modificări în curs, iar această operație va fi făcută ulterior într-un commit separat, curat și revizuit.

A fost adăugat `tests/ScaleSmoke`, un test sintetic fără rețea, care verifică 50.000 de articole în 100 de feeduri, ordonarea/navigarea, retenția, protejarea articolelor importante, eliminarea duplicatelor și serializarea. Rezultat: 12 verificări trecute, fără date personale. A fost adăugat și `tools/verify-public-pages.ps1`; auditul celor 8 pagini publice localizate, al linkurilor de descărcare, metadatelor SEO, capturilor, `robots.txt` și sitemap-ului a trecut. A fost corectată și formularea promoțională spaniolă care mai menționa alertele după cuvinte-cheie, funcție eliminată.

Validatorul strict de localizare acceptă acum denumirile standard localizate pentru modificatorii de tastatură (`Maj`, `Strg` și `Umschalt`), fără schimbarea textelor interfeței. Rezultatul final: toate cele 7 culturi × 1.320 de chei au trecut, fără chei lipsă, extra, mojibake sau erori de termeni. Build-ul Release și toate smoke testele relevante au trecut; testul eSpeak a trecut după restaurarea dependențelor. Nu s-a creat distribuție, nu s-a făcut push și nu s-au modificat profilul sau datele utilizatorului.

## 26 septembrie 2026 — Scurtături configurabile promovate în versiunea de lucru

La aprobarea utilizatorului, implementarea validată în copia Orizont RSS-experiment-scurtaturi a fost integrată în versiunea de lucru. Sunt disponibile 21 de comenzi configurabile prin Setări → Configurare scurtături și în meniul Setări; valorile se salvează în AppSettings și în copiile de siguranță, se normalizează la încărcare, iar meniurile și ajutorul afișează configurația curentă. Rutarea acoperă fereastra principală, lista articolelor, Cititor Orizont și conversația AI, fără hook global. Tastele standard de navigare rămân protejate.

Comenzile vocale redundante Ctrl+Alt+V, Ctrl+Alt+P și Ctrl+Alt+S nu mai sunt rutate sau afișate în interfața curentă; rămân F9 pentru citire/pauză/continuare, Shift+F9 pentru setările vocale și Escape pentru oprire. Calea stabilă pentru profilul utilizatorului, exporturi și WebView2 a fost păstrată; nu au fost copiate ExperimentData, bin/obj sau date personale. Verificări: build Release fără erori/avertismente; ShortcutsSmoke 95, CoreSmoke 103, RulesSmoke 42, LocalizationSmoke 1.320 resurse și 1.224 referințe. Validarea JAWS făcută în experiment trebuie repetată pe executabilul stabil înainte de orice distribuție. Nu s-a creat distribuție și nu s-a publicat nimic.

## 26 septembrie 2026 — Validare manuală JAWS în versiunea de lucru

Utilizatorul a verificat executabilul stabil cu JAWS și a confirmat funcționarea conform așteptărilor pentru configuratorul și persistența scurtăturilor, navigarea și comenzile din lista de articole, Cititor Orizont, citirea vocală, setările vocale, maximizarea și fereastra AI. Etapa de promovare este validată funcțional. Nu s-a creat distribuție și nu s-a publicat nimic.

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

Compilare Release finală: 0 erori, 0 avertismente. git diff --check: fără erori de spațiere; avertismentele LF/CRLF existente rămân separate de această intervenție.

Eliminată salvarea în două etape: după acceptarea editorului, adăugarea/editarea se scrie imediat în setări; ștergerea și activarea/dezactivarea se persistă la fel. Lista are numai Închide, iar Escape/X nu anulează modificările salvate. Confirmare prin dialog localizat în toate cele opt limbi. La eșec, lista și setările din memorie păstrează ultima stare salvată; se afișează eroarea. Închiderea și comenzile concurente sunt blocate pe durata scrierii. Aplicarea explicită la articole existente rămâne separată, iar anularea editorului nu salvează. Feedurile, stările articolelor, sincronizarea și datele personale nu au fost modificate de verificări.

Fișiere: Views/ArticleRulesWindow.xaml(.cs), MainWindow.xaml.cs, Resources/UiStrings*.resx, tests/RulesSmoke/Program.cs. RulesSmoke 37/37 (inclusiv salvare/reîncărcare într-un fișier temporar și eșec de scriere simulat); CoreSmoke 103/103; LocalizationSmoke 1.299 resurse și 1.210 referințe. Verificarea manuală cu JAWS rămâne de făcut: salvare o singură dată, Escape, redeschidere și repornire. Executabilul local rămâne bin/Release/net8.0-windows10.0.17763.0/Orizont.exe. Fără distribuție nouă sau publicare.

+## 26 septembrie 2026 — Rezultatele autoetichetării au devenit articole accesibile

Previzualizarea regulilor nu mai afișează un TextBox inert: articolele sunt rânduri selectabile, cu titlu și detalii sintetice. Enter/dublu-click deschide adresa articolului în browser; Shift+F10 oferă meniu contextual cu deschidere, copiere titlu și copiere adresă. Teste: build Release 0 erori/avertismente, RulesSmoke 32/32, CoreSmoke 103/103. Verificarea manuală JAWS rămâne necesară. Nu s-a creat distribuție.
+## 25 septembrie 2026 — Reguli automate promovate în versiunea de lucru

La cererea utilizatorului, implementarea verificată în copia experimentală a fost integrată în sursele principale. Versiunea de lucru păstrează datele și folderul de export existente; nu s-a copiat ExperimentData și nu s-au importat reguli de test. Formularul clarifică „Ce să caute” și „Ce să facă”; acțiunea poate fi etichetare, Mai târziu sau ambele. Configurația nouă rămâne dezactivată până la activarea de către utilizator. Teste: RulesSmoke 32/32, CoreSmoke 103/103, LocalizationSmoke 1.294 resurse și 1.207 referințe, build Release 0 erori/avertismente. Verificarea manuală JAWS și prima utilizare cu datele reale rămân necesare. Nu s-a creat distribuție. Executabil local de test: bin/Release/net8.0-windows10.0.17763.0/Orizont.exe.

## 25 septembrie 2026 — Numele accesibil al regulilor, corecție experimentală

După raportarea „Row/Rule/Cititor…” la citirea regulii, numai în copia experimentală: Row.ToString întoarce starea și numele, iar ListBoxItem are AutomationProperties.Name legat explicit la Display, păstrând stilul existent. Logica regulilor, datele și aplicația stabilă nu sunt schimbate. Fișiere: Views/ArticleRulesWindow.xaml(.cs), tests/RulesSmoke/Program.cs. Build Release: 0 erori/avertismente; CoreSmoke 103/103; RulesSmoke 32/32, inclusiv numele containerului și al peer-ului UI Automation. Testul inițial fără layout nu genera containerul; corectat să măsoare lista fără afișare. Procesul acelui test eșuat a fost oprit explicit pentru deblocarea recompilării; nicio instanță Orizont nu a fost oprită. Confirmarea efectivă JAWS este încă necesară. Executabil: ../Orizont RSS-experiment-autoetichetare/bin/Release/net8.0-windows10.0.17763.0/Orizont.exe. Fără distribuție.

## 25 septembrie 2026 — Reguli automate implementate numai experimental

Validare finală: build Release 0 erori / 0 avertismente; CoreSmoke 103/103, RulesSmoke 28/28, LocalizationSmoke trecut; validatorul complet de localizare fără lipsuri/coruperi, codare fără mojibake. Verificări whitespace cu git diff --check în proiectul stabil pentru documente și --no-index pentru sursele experimentale: fără erori, doar avertismente LF/CRLF. Comanda git diff simplă în copia fără .git nu era aplicabilă și a fost înlocuită cu --no-index. În timpul dezvoltării s-au corectat un atribut xml:space generat incorect de scriptul de localizare și importul System.IO lipsă în noul test; rezultatele finale de mai sus sunt după corectare. Executabilul stabil verificat păstrează data 24 septembrie.

În copia soră `Orizont RSS-experiment-autoetichetare`: Setări → Reguli automate; editor cu activare, nume, expresii oricare/toate, titlu/text disponibil, feeduri, etichete și Mai târziu. Reguli dezactivate inițial, acțiuni additive, previzualizare fără modificări și aplicare explicită confirmată la articole existente. Evidență persistentă per feed contra reaplicării la redescărcare, inclusă în comasarea duplicatelor. RSS și import NewsBlur integrate după filtrul de retenție; bazele sincronizării sunt păstrate, inclusiv la prima asociere RSS–NewsBlur. Configurația regulilor este locală și inclusă în backup, nu sincronizată prin NewsBlur. Maparea Saved Stories existentă rămâne valabilă; etichetele nesalvate pot fi amânate de sincronizarea existentă.

Fișiere experimentale: Models/ArticleRule.cs, Services/Content/ArticleRules.cs, trei ferestre ArticleRuleDialog/ArticleRulesWindow/ArticleRulesPreviewWindow, MainWindow, modelele/setările/backupul/DuplicateCleaner, resursele în opt limbi, CoreSmoke și noul RulesSmoke. Teste: CoreSmoke 103/103; RulesSmoke 28/28 pe date fictive, fără afișare sau cont real; LocalizationSmoke 1.291 chei și 1.204 referințe. JAWS și serverul NewsBlur real rămân NEVALIDATE. Instrucțiuni: docs/AUTOMATIC-RULES.md în experiment. Codul și executabilul stabil nu sunt modificate; fără distribuție sau publicare. Executabil experimental: `../Orizont RSS-experiment-autoetichetare/bin/Release/net8.0-windows10.0.17763.0/Orizont.exe`.


## 25 septembrie 2026 — Izolare aprobată pentru regulile automate

Verificări: compilarea copiei experimentale reușită (0 erori; NU1900 pentru serviciul de audit NuGet indisponibil); CoreSmoke 75/75 după restaurarea dependențelor testului, cu auditul NuGet dezactivat numai pentru acea comandă. Prima încercare --no-restore nu a rulat testele deoarece copia nu avea obj/project.assets.json. git diff --check pentru documentele principale: fără erori. Executabil experimental: `../Orizont RSS-experiment-autoetichetare/bin/Release/net8.0-windows10.0.17763.0/Orizont.exe`. Nu a fost lansat și nu reprezintă încă un test JAWS al funcției noi.

Creată copia soră `Orizont RSS-experiment-autoetichetare`, cu sursele curente fără bin/obj. Numai în experiment: feedurile, setările, diagnosticul, profilul WebReader, fișierele vocale temporare și exportul implicit folosesc `ExperimentData` lângă executabil. Nu au fost copiate datele personale și nu a fost conectat NewsBlur. Codul și executabilul stabil nu au fost modificate. Autoetichetarea și marcarea automată Mai târziu urmează să fie implementate și testate pe date fictive; nu sunt declarate funcționale. Nu s-a creat distribuție.

## 2026-09-24 — Confirmare utilizator pentru ghidul de scurtături

- După testarea solicitată a ghidului F1 cu căutare și navigare în rezultate, utilizatorul a confirmat: „funcționează”. Etapa este confirmată pentru utilizarea testată; nu implică verificarea separată a tuturor limbilor sau a NVDA.
- Actualizate jurnalul, starea proiectului, roadmapul și checklistul. Numai documentație; fără recompilare sau distribuție. Verificare: `git diff --check` pentru documentele modificate.

## 2026-09-24 — Ghid de scurtături cu căutare

- Extinsă fereastra HelpWindow existentă, accesibilă prin F1 și meniul Ajutor: câmp de căutare focalizat inițial, filtrare după tastă/descriere/categorie, termeni multipli, ignorarea diacriticelor și acceptarea spațiilor din combinațiile de taste. Cele 31 de intrări includ acum Ctrl+Shift+F8 și litere/cifre.
- Tab/Enter/Jos din căutare focalizează elementul concret al primului rezultat. Ctrl+F revine și selectează căutarea, Escape închide. Nicio instrucțiune lungă HelpText pe listă; numărul de rezultate folosește StatusAnnouncer, cu întârziere de 250 ms. Lista goală este omisă din ordinea Tab și are mesaj explicit.
- Protejate comenzile existente, meniul contextual al cititorului, datele și sincronizarea. Nu s-au schimbat scurtăturile globale și nu s-a introdus F2.
- Fișiere: Views/HelpWindow.xaml(.cs), Services/Content/ShortcutSearch.cs, tests/CoreSmoke/Program.cs, cele opt resurse și documentele de lucru/checklist. Cele șapte texte noi au fost traduse în toate limbile. Instrumentul temporar de inserare a resurselor a fost eliminat.
- Verificări: build Release 0 erori/0 avertismente; CoreSmoke 75/75, inclusiv patru verificări de căutare; LocalizationSmoke și validatorul complet trecute (1.257 chei, 1.170 referințe). Confirmarea practică JAWS/NVDA rămâne de făcut.
- Executabil: `bin/Release/net8.0-windows10.0.17763.0/Orizont.exe`. Fără distribuție sau publicare.

## 2026-09-24 — Retragerea predescărcării automate a articolelor integrale

- La cererea utilizatorului, eliminată propunerea Auto Full-Text din lista activă a roadmapului: multe articole nu vor fi citite, iar predescărcarea ar consuma timp și trafic inutil.
- Consemnată decizia și în PROJECT-STATUS.md. Alegerea existentă per feed a modului de deschidere și preluarea textului la cerere nu se modifică. Propunerea nu se reia fără cerere nouă.
- Modificate numai cele trei documente de lucru; fără cod, compilare sau distribuție. Verificare: `git diff --check` pentru documente.

## 2026-09-24 — Plan pentru furnizori AI multipli

- Consemnat la cererea utilizatorului planul pentru Gemini, OpenAI, Claude, Mistral și eventual DeepSeek, plus evaluarea ulterioară a serverelor compatibile și modelelor locale.
- Prevăzute combobox de furnizor, alegere persistentă a implicitului, cheie/model/instrucțiuni pe furnizor, legătură pentru obținerea cheii și test accesibil; selecție separată pentru conversații noi, fără transfer automat al istoricului.
- Stabilită evidența fiecărei reușite: data/modelul, funcții testate, verificări automate distincte de probe reale, limitări și confirmarea utilizatorului. Viabilitatea nu se deduce doar din compilare sau conectare.
- Fișiere modificate: docs/ROADMAP.md, docs/PROJECT-STATUS.md și WORKLOG.md. Intervenție exclusiv documentară, fără implementare, compilare, distribuție sau publicare. Verificare: `git diff --check` pentru cele trei documente.

## 2026-09-23 — Feedback după verificarea interfeței în engleză

- Utilizatorul a raportat: „engleza pare să fie în regulă”, după solicitarea verificării cu JAWS. Feedback favorabil pentru zonele verificate, nu certificare exhaustivă a tuturor mesajelor sau a celorlalte limbi.
- Consemnat în jurnal, starea proiectului și foaia de parcurs. Modificare exclusiv documentară, fără recompilare sau distribuție.

## 2026-09-23 — Repararea și completarea localizării în opt limbi

- Completate cele 255 de referințe lipsă în resursa română și în toate cele șapte resurse străine. Traducerile au fost redactate în această sesiune; încercarea instrumentului online existent a primit HTTP 429 și nu a produs traduceri aplicate. Nu au fost trimise date ale utilizatorului.
- Corectate textele românești rămase, inclusiv cele fără diacritice din erorile DeepL, denumirile Setări voci/AI, caracterele deteriorate și cele șase mesaje NewsBlur în engleză din resursa română. Eticheta accesibilă a instrucțiunilor DeepL are acum și valoare română. Eliminate opt chei istorice din fiecare resursă.
- Inventar final: 1.250 chei per limbă; 1.165 referințe C#/XAML detectate, toate acoperite. Validatorul complet: zero chei lipsă/suplimentare/duplicate, valori goale, erori de format/termeni/structură, texte românești identice detectate, marcatori interni și caractere deteriorate. Căutarea suplimentară a expresiilor românești uzuale în valorile străine nu a găsit rezultate.
- `LocalizationSmoke` verifică fiecare valoare compilată în fiecare limbă, inclusiv acum resursa neutră; au fost adăugate regresii explicite pentru erorile DeepL fără diacritice și mesajele NewsBlur românești. Test trecut. `CoreSmoke`: 71/71, inclusiv 1.200 articole, retenție, duplicate, backup și căutare. Build Release: 0 erori, 0 avertismente.
- Fișiere finale atinse: cele opt `Resources/UiStrings*.resx`, `tests/LocalizationSmoke/Program.cs`, `tools/sync-localization-keys.ps1` (exclude testele și packaging la inventarierea C#), cele trei documente de lucru. Instrumentul și tabelul temporar de aplicare a traducerilor au fost eliminate după aplicare.
- Comportamente protejate: comenzi, focalizare, navigare, citire vocală, sincronizare, feeduri și date locale. Nu s-a modificat logica aplicației. Nu s-a creat distribuție și nu s-a publicat pe GitHub.
- Rezultatul este validat automat, nu confirmat manual cu JAWS/NVDA sau de vorbitori nativi pentru fiecare limbă. Verificare manuală țintită rămasă: meniurile Setări/AI, traducere, cititor și mesajele NewsBlur în română și o limbă străină.
- Executabil local: `bin/Release/net8.0-windows10.0.17763.0/Orizont.exe`.
- Verificări finale: codare text și `git diff --check` trecute. Spațiile goale rămase după eliminarea cheilor obsolete au fost curățate cu verificare XML că valorile nu se schimbă. Cache-ul Python creat pentru această operație a fost eliminat.

## 2026-09-23 — Audit de localizare, fără modificarea resurselor

- `verify-localization.ps1 -RequireComplete` și `dotnet run --project tests/LocalizationSmoke/LocalizationSmoke.csproj --configuration Release --no-restore` au eșuat, cod 1.
- Inventar: 1.003 chei în fiecare dintre cele opt resurse; 1.165 referințe C#/XAML detectate, dintre care 255 lipsesc din toate resursele. Inventarul istoric 1.181/1.100 nu descrie sursa actuală.
- Zero duplicate, diferențe de inventar între limbi, valori goale în limbile străine, erori de substituenți, termeni protejați sau structură a filtrelor.
- Texte identice cu româna detectate prin diacritice: en/es/fr/de câte 31, pt 27, hu 1, it 0. Metoda nu detectează toate textele netraduse fără diacritice și nu validează sensul traducerilor.
- Caractere deteriorate în toate resursele; 8 chei obsolete în fiecare. PowerShell numără separat chei și valori deteriorate, C# numără intrări, de aceea totalurile diferă.
- Testul confirmă fallbackul `Setări voci` în toate limbile străine și neconcordanțe ale etichetelor AI în es/fr/de/hu/it. Exemple de chei lipsă: `Traducere Google Translate`, `Traducerea Google Translate a fost anulată.`, `Textul complet a fost adus din NewsBlur.`.
- Localizarea nu este validată pentru o nouă distribuție. Urmează corectarea resurselor și retestarea. Nu s-a efectuat revizie lingvistică integrală sau test manual JAWS/NVDA. Testul a compilat dependențele Release în locația standard; nu s-a creat distribuție.

## 2026-09-22 — Confirmare manuală după curățarea compilărilor

- Utilizatorul a confirmat că folderele temporare au dispărut și că Orizont RSS pornește și funcționează din locația permanentă `bin/Release/net8.0-windows10.0.17763.0/`.
- Regula permanentă a locației unice de compilare a fost adăugată în `AGENTS.md`.
- Regula a fost clarificată: experimentele riscante, aprobate explicit, pot folosi temporar un folder izolat de test, care se elimină după validare sau abandon.
- A fost adăugată obligația de a avertiza utilizatorul înaintea unui experiment riscant și de a explica funcțiile posibil afectate înainte de izolarea compilării.

## 2026-09-22 — Eliminarea folderelor temporare de test rămase

- După mutarea compilării validate în `bin/Release/net8.0-windows10.0.17763.0/`, au fost șterse exact folderele temporare `bin/Release/keyword-alert-test` și `bin/Release/keyword-alert-removed-test`.
- Compilarea permanentă și folderele standard `Debug`/`Release` au fost păstrate. Nu au fost atinse surse, documentație sau datele utilizatorului.

## 2026-09-22 — Stabilirea locației permanente pentru compilarea de test

- Ultima compilare validată (`river-removed-test`) a fost copiată în locația standard `bin/Release/net8.0-windows10.0.17763.0/`.
- Copia a fost verificată prin SHA-256 (`E4AE310314FB669677F394E3B271AE5EC9EC44CF5F61B0856B93CF7B52D3211C`), apoi folderul temporar `bin/Release/river-removed-test` a fost eliminat.
- De acum, linkurile locale de test vor indica executabilul din locația standard; nu s-a creat distribuție.

## 2026-09-22 — Eliminarea vizualizării redundante River of News

- La cererea utilizatorului, a fost eliminată intrarea virtuală `River of News` din lista de foldere și din logica de filtrare. Ea afișa aceeași listă globală de articole necitite ca `Ctrl+Shift+U`.
- A fost păstrată `Ctrl+Shift+U` ca singura comandă pentru afișarea tuturor articolelor necitite. Stările vechi `RiverOfNews` din setări sunt tratate implicit ca vizualizare normală, fără pierderea feedurilor sau articolelor.
- Au fost eliminate ramurile de cod, mesajele și verificarea de localizare aferente; nu s-a creat distribuție.

## 2026-09-22 — Retragerea completă a alertelor după cuvinte-cheie pentru articole

- La cererea utilizatorului, a fost eliminată funcția de urmărire a cuvintelor-cheie în articole: setarea `KeywordAlerts`, comanda de căutare a arhivei, potrivirea automată în fluxurile RSS/NewsBlur, lista de rezultate și fereastra dedicată.
- Au fost eliminate fișierele `Services/Content/KeywordArticleMatcher.cs` și `Views/KeywordArticleAlertWindow.xaml(.cs)`. Căutarea locală obișnuită a articolelor și căutarea feedurilor după subiect rămân intacte.
- Au fost curățate verificările de localizare și documentația activă; notele istorice despre versiunea 1.6.0 au fost păstrate ca istoric de release, nu ca funcționalitate curentă.
- Setările vechi salvate cu cheia `KeywordAlerts` sunt ignorate; la următoarea salvare a setărilor, cheia nu mai este emisă.
- Nu s-a creat distribuție. Buildul de test a trecut cu 0 erori, CoreSmoke a trecut 71/71, iar verificarea codării text și `git diff --check` au trecut fără erori. Executabilul de test este `bin/Release/keyword-alert-removed-test/Orizont.exe`.

## 2026-09-22 — Restaurarea alertelor automate după cuvinte-cheie

- Auditul a arătat că motorul `KeywordArticleMatcher` și comanda de căutare în arhivă existau, dar fluxul de actualizare nu mai apela potrivirea automată pentru articolele noi. Curățarea folderelor de build nu a șters codul; funcția era neconectată în starea sursei.
- A fost refăcută legătura pentru actualizările RSS și importurile NewsBlur: se verifică numai articolele nou primite, se păstrează limita de trei rezultate, iar dialogul accesibil este focalizat și permite deschiderea articolului sau adăugarea în Mai târziu.
- Deschiderea din alertă respectă acum preferința per feed pentru modul standard/Cititor Orizont. Căutarea manuală a arhivei rămâne disponibilă separat.
- Build Release a trecut cu 0 erori; `NU1900` rămâne avertisment neblocant la accesarea indexului de vulnerabilități NuGet. CoreSmoke: 71/71. Nu s-a creat distribuție; verificarea manuală cu JAWS/NVDA este necesară.
- După raportarea că dialogul nu apărea, fluxul a fost consolidat: potrivirile RSS și NewsBlur sunt acum adunate într-o singură listă pe durata întregii actualizări și dialogul se deschide o singură dată la final. Executabilul principal era blocat de instanța Orizont deja pornită, astfel că verificarea codului nou se face în `bin/Release/keyword-alert-test/Orizont.exe` după închiderea instanței curente.

## 2026-09-22 — Curățarea artefactelor de build

- La cererea utilizatorului au fost eliminate numai folderele regenerate automat `bin`/`obj` din proiect, installer și proiectele de test. Sursa, documentația, resursele, manifestele, istoricul Git și datele aplicației nu au fost atinse.
- Pentru executabilul de test s-a refăcut restaurarea și buildul Release; după verificare au fost eliminate din nou `obj` și artefactele CoreSmoke. A rămas doar `bin/Release` principal cu executabilul actual.
- CoreSmoke: 71/71. Restaurarea a afișat avertismentul neblocant `NU1900` deoarece indexul de vulnerabilități NuGet nu a putut fi accesat; buildul a fost finalizat cu 0 erori. Nu s-a creat distribuție.

## 2026-09-22 — Marcarea automată ca citit la deschiderea în Cititor Orizont

- Corectat fluxul de deschidere per feed: când un articol este deschis în Cititor Orizont, articolul și copiile sale duplicate sunt marcate ca citite, la fel ca în modul standard.
- Lista de articole este reîmprospătată imediat, iar starea este salvată înainte de afișarea ferestrei Cititorului Orizont. Dacă extragerea conținutului eșuează fără fallback valid, articolul nu este marcat prematur.
- Build Release: 0 avertismente/0 erori. CoreSmoke: 71/71. Nu s-a creat distribuție; verificarea manuală JAWS/NVDA rămâne necesară.
- Confirmare manuală utilizator cu JAWS: preferința per feed pentru modul de deschidere și marcarea automată ca citit funcționează conform așteptărilor.

## 2026-09-22 — Preferință per feed pentru deschiderea articolelor

- La aprobarea utilizatorului, fiecare feed poate alege unde se deschid articolele la Enter sau la comanda „Deschide și citește”: setarea generală, modul standard din fereastra principală sau Cititor Orizont.
- Setarea generală este disponibilă în `Setări > Cititor Orizont`; preferința feedului este disponibilă la adăugarea și editarea feedului și se păstrează în datele locale și în backup. Comenzile explicite către Cititor Orizont, browserul extern și modul Citire al browserului rămân neschimbate.
- În vizualizările agregate este identificat feedul sursă al articolului; dacă nu există o asociere sigură, se folosește setarea generală. Preferința este locală și nu este sincronizată ca metadată NewsBlur.
- Build Release: 0 avertismente/0 erori. CoreSmoke: 71/71. Nu s-a creat distribuție; verificarea manuală JAWS/NVDA rămâne necesară.

## 2026-09-21 — Înlocuirea scurtăturii F8 cu Ctrl+Shift+F8

- La aprobarea utilizatorului, comutarea între Text și WebReader a fost mutată de la `F8` la `Ctrl+Shift+F8`, pentru a reduce interferențele cu JAWS și cu WebView2.
- Actualizate comanda din meniul Cititor, mesajele de ajutor, setările și textele publice în toate cele opt limbi.
- Meniul Cititor rămâne alternativă cu mouse-ul și Enter. Build Release: 0 erori/0 avertismente; CoreSmoke: 71/71. Validatorul LocalizationSmoke păstrează eșecurile istorice ale proiectului, dar resursele noii combinații există în toate cele opt limbi. Verificarea manuală JAWS/NVDA este necesară; nu se creează distribuție în această etapă.
- Confirmare manuală utilizator: `Ctrl+Shift+F8` funcționează pentru comutarea între cele două moduri de citire.

## 2026-09-21 — Retragerea corecțiilor experimentale pentru meniul contextual/F8

- La cererea utilizatorului au fost retrase din cod toate intervențiile experimentale de astăzi pentru meniul contextual și F8 din `ArticleReaderWindow` (mesaje WebView2, capturi suplimentare de taste, repoziționare și forțarea focusului).
- A fost păstrată implementarea stabilă existentă înaintea acestor experimente și funcția de export TXT/RTF, confirmată anterior ca funcțională.
- Nu s-a creat distribuție. Se păstrează istoricul intervențiilor de mai jos pentru trasabilitate; problema meniului contextual/F8 rămâne neînchisă și nu este declarată rezolvată.

## 2026-09-21 — Consolidarea focalizării meniului contextual

- Meniul contextual al Cititorului Orizont este acum focus scope explicit, cu navigare ciclică și focus sincron pe primul `MenuItem`; aceasta corectează situația în care JAWS anunța doar „Comenzi cititor”.
- Verificări: compilare Release cu 0 erori și 0 avertismente; CoreSmoke 71/71. Nu s-a creat distribuție.

## 2026-09-21 — Focusul meniului contextual pentru JAWS/NVDA

- Retestarea utilizatorului a arătat că meniul se deschidea, dar JAWS anunța doar numele „Comenzi cititor”, deoarece focusul rămânea în WebView2.
- La deschiderea meniului, focusul este mutat explicit pe primul element activ; navigarea cu săgețile poate ajunge acum la AI, traducere, copiere și distribuire.
- Verificări: compilare Release cu 0 erori și 0 avertismente; CoreSmoke 71/71. Nu s-a creat distribuție.

## 2026-09-21 — Corecție suplimentară pentru WebReader: F8 și poziționarea meniului

- Prima corecție a meniului contextual nu a fost suficientă pentru controlul nativ WebView2: meniul putea să nu fie vizibil, iar `F8` nu ajungea la fereastra WPF.
- Meniul este acum poziționat stabil față de fereastra Cititorului Orizont, iar modul WebReader trimite comenzile `Shift+F10`/`Apps` și `F8` către aplicație prin mesaje controlate WebView2. Modul Text are aceleași taste tratate direct la controlul de text.
- Verificări: compilare Release cu 0 erori și 0 avertismente; CoreSmoke 71/71; `git diff --check` fără erori reale. Este necesară retestarea manuală cu JAWS/NVDA a ambelor moduri. Nu s-a creat distribuție.

## 2026-09-21 — Restaurarea meniului contextual în Cititorul Orizont

- Corectată dispariția meniului contextual în cele două moduri de vizualizare ale ferestrei `ArticleReaderWindow` (Text și WebReader).
- Modul Text acceptă explicit `Shift+F10` și tasta `Apps` prin `PreviewKeyDown`. Modul WebReader transmite aceleași comenzi prin mesaj WebView2, iar clicul dreapta continuă să folosească evenimentul contextual personalizat.
- Sunt din nou disponibile meniurile pentru AI, traducere Google Translate/DeepL, citire vocală, copiere și distribuire.
- Verificări: compilare Release cu 0 erori și 0 avertismente; CoreSmoke 71/71; `git diff --check` fără erori reale. Verificarea manuală JAWS/NVDA rămâne necesară. Nu s-a creat distribuție.

## 2026-09-21 — Exportul articolelor ca TXT/RTF

- Implementat `Ctrl+Shift+S` pentru articolul curent; formatul implicit poate fi TXT sau RTF.
- Folder implicit: `Documente\Orizont RSS\Articole`; utilizatorul poate introduce o altă cale în `Setări aplicație → Export articole`. Se păstrează un singur folder de export, iar duplicatele primesc sufix numeric.
- Meniu contextual în lista articolelor și în conținutul articolului: `Salvează ca TXT` și `Salvează ca RTF`. Setările sunt incluse în backup.
- Verificări: compilare Release cu 0 erori și 0 avertismente; CoreSmoke 71/71. Nu s-a creat distribuție.

## 2026-09-20 — Reducerea repetiției JAWS la navigarea articolelor

- Cauză: lista `Articles` expunea un `AutomationProperties.HelpText` lung, iar JAWS îl repeta împreună cu fiecare rând la navigarea cu săgețile.
- Corecție: instrucțiunile au fost eliminate de pe lista de articole; fiecare rând păstrează anunțul direct al stării (`Necitit/Citit`, Favorite, Mai târziu), titlului și poziției.
- Verificări: compilare Release cu 0 erori și 0 avertismente; CoreSmoke 67/67. Nu s-a creat distribuție.

## 2026-09-20 — Corecție regresii după restaurarea River of News

- Cauză identificată: handlerul de navigare alfabetică al listei de articole intercepta tastele `R`, `F` și `L`, împiedicând comenzile rapide pentru citit/necitit, favorite și Mai târziu.
- Corecție: type-ahead-ul articolelor lasă aceste trei taste să ajungă la comenzile de stare.
- Selectorul de foldere nu avea type-ahead; a fost adăugat suport pentru litere și cifre, cu ciclizare și focalizare stabilă, inclusiv pentru intrările virtuale.
- Verificări: compilare Release cu 0 erori și 0 avertismente; CoreSmoke 67/67. Nu s-a creat distribuție.

## 2026-09-20 — Restaurarea vizualizării River of News în lista de foldere

- Cauză: lista `FolderFilter` reconstruia numai „Toate folderele” și folderele reale; opțiunea virtuală River of News nu mai era adăugată, deși documentația o declara implementată.
- Modificări: a fost introdusă cheia stabilă `RiverOfNewsKey`, cu etichete localizate în toate cele opt limbi. Selectarea afișează articolele necitite din toate feedurile, deduplicate și ordonate cronologic, păstrând separat „Citește acum”.
- Protecții: vizualizarea virtuală nu poate fi ștearsă, numărul de foldere raportat exclude cele două intrări virtuale, iar ultima vizualizare River of News se păstrează la închiderea și redeschiderea aplicației.
- Nu s-a creat nicio distribuție; este necesară verificarea manuală cu JAWS/NVDA după compilare.

## 2026-09-20 — Curățare Git planificată pentru o etapă ulterioară

- Cerință consemnată: standardizarea sfârșiturilor de linie printr-un fișier `.gitattributes`, pentru eliminarea avertismentelor LF/CRLF și păstrarea unor diferențe Git curate.
- Etapa rămâne planificată, fără termen stabilit și fără modificări executate acum.

## 2026-09-20 — Verificarea descărcărilor GitHub pentru Orizont RSS 1.6.0

- Verificare prin API GitHub Releases:
  - `Orizont-RSS-1.6.0-win-x64.zip`: **12** descărcări (față de 6 la verificarea anterioară).
  - `OrizontSetup.exe`: **11** descărcări (față de 7 la verificarea anterioară).
  - Celelalte fișiere/hash-uri SHA-256: 0 descărcări.
  - **Total descărcări versiunea 1.6.0**: **23** descărcări (+10 descărcări noi).
  - Total cumulat pe toate versiunile (`v1.5.3`, `v1.5.4`, `v1.6.0`): **87** descărcări.

## 2026-09-20 — Crearea textelor de promovare în română, engleză și spaniolă

- Scop: generarea și salvarea a trei texte complete de promovare a aplicației Orizont RSS 1.6.0, adaptate pentru comunități de accesibilitate, forumuri tehnice, Reddit, Mastodon, rețele sociale și liste de discuții.
- Fișiere create:
  - `docs/PROMOTIONAL-TEXTS.md`: conține textele structurate în limba română (RO), engleză (EN) și spaniolă (ES), incluzând punctele forte (mod dual de citire F8, accesibilitate nativă JAWS/NVDA, traducere automată integrată Google Translate/DeepL, eSpeak NG + SAPI, confidențialitate locală, 8 limbi), linkurile oficiale către site-ul web, release-urile GitHub și comanda WinGet.
- Verificări:
  - `tools/verify-text-encoding.ps1`: 0 mojibake pe toate fișierele.
  - `git diff --check`: 0 erori.
- Nu s-a creat o distribuție nouă (conform regulilor active).

## 2026-09-20 — Confirmare sincronizare documentație și stare WinGet 1.6.0

- Verificare efectuată și confirmată de utilizator: documentația activă (`PROJECT-STATUS.md`, `ROADMAP.md`) este complet sincronizată cu versiunea 1.6.0, referințele la 1.5.3/1.5.4 sunt exclusiv istorice.
- Testele automate (`CoreSmoke` 67/67, `verify-text-encoding.ps1` 0 mojibake, `git diff --check` fără erori) sunt validate.
- Manifestele WinGet 1.6.0 sunt prezente și validate; PR-ul oficial `#431971` este în așteptarea aprobării moderatorului comunitar Microsoft.
- S-a stabilit următorul pas operațional: după aprobarea și combinarea PR-ului se vor rula comenzile CLI de verificare (`winget search OrizontRSS`, `winget install Grifnas.OrizontRSS`, `winget uninstall Grifnas.OrizontRSS`).
- Nu se generează nicio distribuție nouă în această etapă.

## 2026-09-20 — Actualizarea și trimiterea manifestelor WinGet 1.6.0 în PR #431971

- Context: la decizia utilizatorului (Opțiunea B), s-a realizat actualizarea directă a PR-ului oficial deschis pe `microsoft/winget-pkgs#431971` de la versiunea 1.5.4 la 1.6.0.
- Operațiuni efectuate:
  - Au fost generate și validate local toate cele 4 fișiere manifest pentru versiunea 1.6.0 în `packaging/winget/Grifnas.OrizontRSS/1.6.0/`: `Grifnas.OrizontRSS.yaml`, `Grifnas.OrizontRSS.installer.yaml` (URL `v1.6.0`, hash SHA-256 `980737F0B0A28F32267F5C28018DF5CA60C05E04788C632ABE1D3EF9D0059030`, alias portabil `orizont-rss`), `Grifnas.OrizontRSS.locale.ro-RO.yaml` și `Grifnas.OrizontRSS.locale.en-US.yaml`.
  - `winget validate`: validare trecută cu succes (`Manifest validation succeeded`).
  - În depozitul de lucru `.tmp-winget-pkgs-submit` (ramura `submission/orizont-rss-1.5.3`), s-a actualizat sparse-checkout-ul, s-au înlocuit manifestele 1.5.4 cu 1.6.0 și s-a realizat commitul `819cc8f04` (*Update Grifnas.OrizontRSS to 1.6.0*).
  - Commitul a fost împins cu succes pe `origin submission/orizont-rss-1.5.3`.
  - Titlul și descrierea PR-ului oficial `microsoft/winget-pkgs#431971` au fost actualizate prin GitHub CLI (`Update: Grifnas.OrizontRSS to 1.6.0`). Verificarea `license/cla` a trecut imediat pe verde.
  - Documentația din `docs/PROJECT-STATUS.md` și `docs/ROADMAP.md` a fost sincronizată.
- Fișiere atinse: `packaging/winget/Grifnas.OrizontRSS/1.6.0/*`, `docs/PROJECT-STATUS.md`, `docs/ROADMAP.md`, `WORKLOG.md`.

## 2026-09-20 — Verificarea linkului de instalare din pagina publică

- Butonul de instalare folosește `https://github.com/grifnas/OrizontRSS/releases/latest/download/OrizontSetup.exe`.
- Prin urmare, în prezent descarcă asset-ul `OrizontSetup.exe` din release-ul public `v1.6.0`, nu `OrizontSetup-1.6.0.exe`.

## 2026-09-20 — Verificarea publicării GitHub pentru v1.6.0

- Release-ul `v1.6.0` există și este publicat, nu draft și nu prerelease: [Orizont RSS 1.6.0](https://github.com/grifnas/OrizontRSS/releases/tag/v1.6.0).
- Publicat la 19 septembrie 2026, 10:31 UTC; sunt atașate 8 fișiere.
- Contor actual: portabil `6`, `OrizontSetup.exe` `7`, celelalte fișiere `0`; total release `13` descărcări.
- Observație: release-ul conține două executabile de instalare (`OrizontSetup-1.6.0.exe` și `OrizontSetup.exe`), aspect de clarificat la următoarea curățare publică.

## 2026-09-20 — Reverificarea descărcărilor publice GitHub

- Valorile API au rămas neschimbate față de reperul din 19 septembrie: `v1.5.3` = `24`, `v1.5.4` = `40`, total cumulat = `64` descărcări ale fișierelor atașate.

## 2026-09-20 — Verificarea și restaurarea completă a footerului de partajare (e-mail și WhatsApp)

- Context: la solicitarea utilizatorului, s-a verificat integritatea mecanismului de generare a footerului de atribuire la partajare („Conținut preluat prin Orizont RSS... Traducere automată... Sursa articolului...”).
- Constatări în urma verificării:
  - În `ArticleReaderWindow` (Cititorul Orizont) și `ArticleTranslationWindow`: footerul complet era perfect funcțional și prezent atât pentru e-mail, cât și pentru WhatsApp.
  - În `MainWindow` (partajarea directă din panoul de conținut al ferestrei principale): apelul `ArticleSharing.BuildShareText` folosea o supraîncărcare redusă fără etichetele de atribuire și sursă, omițând footerul, iar starea traducerii DeepL nu era urmărită.
- Remediere:
  - `MainWindow.xaml.cs`:
    - Adăugat câmpul `_translationProvider`, resetat la selecția altui articol și setat la `"DeepL"` după traducerea cu succes în panoul principal.
    - Actualizat `ShareByEmail_Click` și `ShareByWhatsApp_Click` pentru a genera footerul complet prin `ArticleSharing.BuildFooter` cu menționarea preluării prin Orizont RSS, linkul către pagina oficială, nota de traducere și sursa originală a articolului.
    - Asigurat apelul `ArticleSharing.LimitForUri` cu parametrul `footer`, protejând integritatea footerului chiar și în cazul trunchierii corpul articolului.
  - `Services/Content/ArticleSharing.cs`:
    - Adăugat rând liber suplimentar (linie goală separatoare) între sfârșitul conținutului articolului și începutul footerului în `BuildShareText` și `LimitForUri`.
    - Normalizat caracterele de sfârșit de linie în `CreateWhatsApp` (LF curat `%0A%0A%0A` pentru prevenirea comasării în WhatsApp Web/Desktop) și `CreateMailto` (CRLF standard).
  - `tests/CoreSmoke/Program.cs`: adăugate 5 aserțiuni automate noi pentru testarea directă a metodelor `ArticleSharing.BuildFooter`, `ArticleSharing.BuildShareText` și `ArticleSharing.LimitForUri`.
- Verificări:
  - `CoreSmoke`: toate cele 67 de teste trecute cu succes.
  - `tools/verify-text-encoding.ps1`: 0 mojibake.
  - `dotnet build -c Release`: 0 erori, 0 avertismente.
  - `git diff --check`: 0 erori.
  - Confirmare utilizator: utilizatorul a testat partajarea și a confirmat că funcționează conform cerințelor, cu separare clară de rânduri libere în WhatsApp.
- Fișiere atinse: `MainWindow.xaml.cs`, `Services/Content/ArticleSharing.cs`, `tests/CoreSmoke/Program.cs`, `WORKLOG.md`.
- Executabil local de test: `file:///c:/Users/grigo/Documents/ChatGPT/New%20project/Orizont%20RSS/bin/Release/net8.0-windows10.0.17763.0/Orizont.exe`.

## 2026-09-20 — Strategie și acțiuni de promovare Orizont RSS

- Scop: definirea și consemnarea strategiei de promovare și distribuție a aplicației Orizont RSS, stabilirea canalelor țintă și adăugarea regulii active de reamintire periodică a acestor propuneri către utilizator.
- Documentație actualizată:
  - `AGENTS.md`: adăugată Regula 18 în regulile active, pentru reamintirea periodică a propunerilor de promovare.
  - `docs/PROJECT-STATUS.md`: adăugată secțiunea dedicată „Strategie și propuneri de promovare Orizont RSS”, detaliind atuurile unice (UVP), canalele de accesibilitate/nevăzători (România și internațional), distribuția tehnică (Winget, AlternativeTo, Softpedia), comunitățile RSS/Open Source, mecanismul organic integrat în aplicație (bucla virală prin footerul de partajare e-mail/WhatsApp cu link către pagina oficială și menționarea traducerii/sursei) și pașii imediați recomandați.
  - `docs/ROADMAP.md`: actualizată etapa 6 cu acțiunile concrete din strategia de promovare.
- Fișiere atinse: `AGENTS.md`, `docs/PROJECT-STATUS.md`, `docs/ROADMAP.md`, `WORKLOG.md`.

## 2026-09-19 — Vizualizare WebReader (WebView2) în Cititorul Orizont și restructurarea ferestrei Setări

- Scop:
  1. Integrarea modului de vizualizare „WebReader” (redare HTML curată/articol prin WebView2) ca alternativă la modul text existent în Cititorul Orizont (`ArticleReaderWindow`), cu comutare rapidă prin tasta `F8` și configurarea modului preferat implicit în Setări.
  2. Păstrarea integrală a tuturor funcțiilor din meniul contextual în ambele moduri de vizualizare (Copiere, Selectare totală, Traducere Google / DeepL etc.).
  3. Restructurarea ferestrei `Setări` (`SettingsWindow`) într-o interfață modernă și accesibilă împărțită pe 7 categorii selectabile prin listă (General, Feeduri și actualizare, Cititor Orizont, Date și stocare, NewsBlur, Voce și sinteză, Inteligență artificială).
- Modificări efectuate:
  - `CititorRSS.Jaws.csproj`: adăugat pachetul NuGet `Microsoft.Web.WebView2`.
  - `Models/AppSettings.cs`: adăugată proprietatea `ReaderMode` ("Text" vs "WebView") și clasa `ReaderModeIds`.
  - `Views/ArticleReaderWindow.xaml` și `xaml.cs`:
    - Adăugat controlul `WebView2` alături de `TextBox`, cu încărcare securizată a conținutului HTML lizibil (sau generat din text simplu dacă feedul conține doar text), cu stil tipografic adaptat, curat și fără scripturi externe.
    - Implementat `F8` (`ToggleReaderMode`) pentru comutarea fluidă la cald între vizualizarea Text și WebReader, cu anunț vocal și UIA live region.
    - Meniul contextual păstrat și adaptat pentru ambele moduri, inclusiv opțiunile de traducere integrală a textului din fereastră (Google Translate / DeepL).
  - `Views/SettingsWindow.xaml` și `xaml.cs`:
    - Fereastra a fost reproiectată pe două coloane: în stânga o listă accesibilă de categorii (`CategoryList`), în dreapta un panou derulabil care afișează categoria selectată.
    - Categoriile implementate: General, Feeduri și actualizare, Cititor Orizont (cu alegerea modului implicit: Text sau WebReader), Date și stocare (cu opțiunea și butonul de curățare imediată a articolelor expirate), NewsBlur, Voce și sinteză, Inteligență artificială.
    - Navigare complet accesibilă cu tastatura și cititoarele de ecran JAWS/NVDA (`Alt+C` pentru categorii, `Tab` pentru controalele din categorie).
  - `MainWindow.xaml.cs`: actualizat apelul `OpenSettingsAsync` pentru a gestiona corect schimbarea limbii sau cererea de curățare indiferent de categoria deschisă inițial.
  - `Resources/UiStrings*.resx`: adăugate și traduse 29 de chei noi de resurse în toate cele 8 limbi ale aplicației (română, engleză, germană, spaniolă, franceză, maghiară, italiană, portugheză).
- Verificări:
  - `tools/verify-text-encoding.ps1`: 0 mojibake în toate fișierele de resurse și documentație.
  - `CoreSmoke`: 62 de teste trecute cu succes.
  - Compilare `dotnet build -c Release`: 0 erori, 0 avertismente.
  - Respectat `AGENTS.md`: nu s-a creat distribuție sau arhivă, doar executabilul local de test.
  - Confirmare utilizator: utilizatorul a testat și a confirmat că implementarea este conform așteptărilor sale.
- Fișiere atinse:
  - `CititorRSS.Jaws.csproj`
  - `MainWindow.xaml.cs`
  - `Models/AppSettings.cs`
  - `Views/ArticleReaderWindow.xaml`, `Views/ArticleReaderWindow.xaml.cs`
  - `Views/SettingsWindow.xaml`, `Views/SettingsWindow.xaml.cs`
  - `Resources/UiStrings*.resx` (8 fișiere)
  - `WORKLOG.md`
  - `docs/PROJECT-STATUS.md`
- Executabil local de test: `file:///c:/Users/grigo/Documents/ChatGPT/New%20project/Orizont%20RSS/bin/Release/net8.0-windows10.0.17763.0/Orizont.exe`.

## 2026-09-19 — Corectarea kitului de instalare OrizontSetup (includere biblioteci native WPF)

- Problemă: la lansarea `OrizontSetup.exe` descărcat de pe GitHub, procesul se termina brusc cu `System.DllNotFoundException` în `SetWindowLongPtrWndProc` din cauza absenței bibliotecilor native WPF (`PresentationNative_cor3.dll`, `wpfgfx_cor3.dll`, `vcruntime140_cor3.dll` etc.) din interiorul executabilului unic.
- Cauză: configurarea `PublishSingleFile` nu includea directiva `IncludeNativeLibrariesForSelfExtract=true`, determinând .NET SDK să lase DLL-urile native în folderul de publicare în loc să le împacheteze în `.exe`.
- Remediere:
  - `packaging/installer/OrizontSetup.csproj`: adăugat direct în `<PropertyGroup>` directivele permanente `<PublishSingleFile>true</PublishSingleFile>`, `<SelfContained>true</SelfContained>`, `<RuntimeIdentifier>win-x64</RuntimeIdentifier>`, `<IncludeNativeLibrariesForSelfExtract>true</IncludeNativeLibrariesForSelfExtract>`, `<DebugType>none</DebugType>` și `<DebugSymbols>false</DebugSymbols>`.
  - Reconstruit kitul autonom complet: `bin/Release/OrizontSetup-1.6.0.exe` și `bin/Release/OrizontSetup.exe` (250,82 MB), cu noua sumă SHA-256 `b558c41063676d7e3607c9241f1883f545953db8af3e5c0ca01fd67091ecf7da`.
  - Actualizat release-ul public `v1.6.0` pe GitHub prin `gh release upload --clobber` pentru kitul instalabil și sumele SHA-256.
  - Testare completă: descărcat de pe GitHub într-un director gol și rulat; procesul s-a deschis imediat fără erori în logurile Windows sau .NET.
  - Confirmare utilizator: utilizatorul a confirmat descărcarea și deschiderea cu succes a noului kit de instalare.
- Fișiere atinse: `packaging/installer/OrizontSetup.csproj`, `WORKLOG.md`, `docs/PROJECT-STATUS.md`.
- Executabil local de test: `file:///c:/Users/grigo/Documents/ChatGPT/New%20project/Orizont%20RSS/bin/Release/net8.0-windows10.0.17763.0/Orizont.exe`.

## 2026-09-19 — Publicarea oficială Orizont RSS 1.6.0 pe GitHub și GitHub Pages

- Scop: publicarea versiunii 1.6.0 pe GitHub, trimiterea codului și a tagului oficial, crearea Release-ului public GitHub cu toate fișierele de distribuție și actualizarea paginii statice GitHub Pages.
- Acțiuni efectuate:
  - Commit realizat pe ramura `main` (`ffee4d4`): include actualizarea automată din GitHub Releases, descoperirea de feeduri pe teme cu catalog local, reorganizarea meniului Căutare în 3 submeniuri, ordinea de citire optimizată a articolelor pentru JAWS/NVDA, structurarea modulară a codului (`Views/`, `Models/`, `Services/`, `Storage/`, `Common/`), mutarea ghidurilor de utilizare în `docs/user-guides/` și actualizarea tuturor celor 8 pagini GitHub Pages.
  - Tag oficial creat și trimis: `v1.6.0`.
  - GitHub Release creat pentru tagul `v1.6.0` (`https://github.com/grifnas/OrizontRSS/releases/tag/v1.6.0`):
    - `OrizontSetup-1.6.0.exe` (231,37 MB) și `OrizontSetup-1.6.0.exe.sha256`.
    - `OrizontSetup.exe` (231,37 MB) și `OrizontSetup.exe.sha256` (pentru linkul permanent de descărcare directă din GitHub Pages).
    - `Orizont-RSS-1.6.0-win-x64.zip` (84,98 MB) și `Orizont-RSS-1.6.0-win-x64.zip.sha256`.
    - `Orizont-RSS-1.6.0-source.zip` (12,57 MB) și `Orizont-RSS-1.6.0-source.zip.sha256`.
  - Pagina GitHub Pages verificată live: versiunea 1.6.0 este publicată și activă pe toate cele 8 limbi, cu linkurile directe funcționale către noile kituri.
- Fișiere atinse: `docs/index*.html`, `WORKLOG.md`, `docs/PROJECT-STATUS.md`.
- Executabil local de test: `file:///c:/Users/grigo/Documents/ChatGPT/New%20project/Orizont%20RSS/bin/Release/net8.0-windows10.0.17763.0/Orizont.exe`.

## 2026-09-19 — Construirea și verificarea distribuției complete Orizont RSS 1.6.0

- Scop: construirea pachetelor de distribuție 1.6.0 (arhivă portabilă, installer offline și arhivă sursă) la cererea expresă a utilizatorului, incluzând toate funcționalitățile noi (actualizare automată de pe GitHub, ghiduri în docs/user-guides, reorganizare meniu Căutare, ordinea de citire a articolelor).
- Pachete și sume SHA-256:
  - Arhivă portabilă: `bin/Release/Orizont-RSS-1.6.0-win-x64.zip` (84,98 MB), SHA-256 `980737f0b0a28f32267f5c28018df5ca60c05e04788c632abe1d3ef9d0059030`.
  - Installer offline autonom: `bin/Release/OrizontSetup-1.6.0.exe` (231,37 MB), SHA-256 `f0f95ef55926e82f20ce8f5a9b3ec5f2c7f07254b8d94b2df185a576ea546ee9`.
  - Arhivă sursă: `bin/Release/Orizont-RSS-1.6.0-source.zip` (12,57 MB), SHA-256 `40dd07a0d4b254ddda85a37b96d36976ae3cb7e60f1c0c700b8779f5575714d6`.
  - Fișiere de hash SHA-256 generate și verificate pentru fiecare pachet.
- Verificări de conformitate:
  - `verify-distribution.ps1`: trecut cu succes, directorul `final-1.6.0-win-x64` conține toate dependințele, 444 fișiere de date eSpeak NG, toate ghidurile din `docs\user-guides\`, fără fișiere PDB, setări sau date locale. Versiune fișier `1.6.0.0`, versiune produs `1.6.0`.
  - `verify-user-guides.ps1`: trecut 100% pentru toate cele 8 limbi.
  - `verify-text-encoding.ps1`: trecut cu 0 erori de codare (0 mojibake).
  - `EspeakSmoke`: trecut cu succes (132 voci, 104 variante).
  - `CoreSmoke`: trecut cu succes (62 verificări).
  - `git diff --check`: trecut cu 0 erori.
- Fișiere atinse: `RELEASE-NOTES-1.6.0.md`, `WORKLOG.md`, `docs/PROJECT-STATUS.md`.
- Executabil local de test: `file:///c:/Users/grigo/Documents/ChatGPT/New%20project/Orizont%20RSS/bin/Release/net8.0-windows10.0.17763.0/Orizont.exe`.

## 2026-09-19 — Verificarea descărcărilor publice GitHub

- Sursă: endpointurile publice GitHub pentru release-urile `v1.5.3` și `v1.5.4`.
- `v1.5.3`: portabil `19`, installer `5`; total fișiere atașate numărate `24`.
- `v1.5.4`: sursă `0`, checksum sursă `0`, portabil `14`, checksum portabil `1`, installer `25`, checksum installer `0`; total `40`.
- Total cumulat al fișierelor atașate: `64` descărcări. Arhivele automate „Source code” nu sunt incluse în contorul asset-urilor API.
- Acesta este reperul numeric pentru următoarea verificare săptămânală.

## 2026-09-19 — Corectarea ordinii de citire a articolelor pentru JAWS/NVDA

- Scop: restabilirea ordinii exacte de citire a articolelor la navigarea prin lista `Articles`: `Status` (Citit/Necitit, Favorit, De citit mai târziu), `Titlu`, `Poziție` (x din y) și abia apoi datele generale (Etichete, Sursă, Dată).
- Modificări:
  - `Models/Models.cs`: structurat proprietatea `Article.DisplayName` astfel încât să asambleze strict secvența: Status (`Citit`/`Necitit`, `Favorit`, `De citit mai târziu`), Titlu, Poziție (`x din y`), urmate de Etichete, Sursă și Data publicării.
  - `MainWindow.xaml.cs`: eliminat apelul redundant `Say(F("{0}{1}", prefix, ArticlePanelStatus()))` din `Articles_SelectionChanged` și navigarea pe inițiale. Acesta declanșa la fiecare apăsare de săgeată un anunț al rezumatului panoului, întrerupând citirea nativă a elementului de către JAWS.
- Fișiere atinse: `Models/Models.cs`, `MainWindow.xaml.cs`, `WORKLOG.md`, `docs/PROJECT-STATUS.md`.
- Verificări: compilare Release reușită cu 0 avertismente și 0 erori; `CoreSmoke` trecut cu 62 verificări; `git diff --check` trecut cu 0 erori.
- Executabil local de test: `file:///c:/Users/grigo/Documents/ChatGPT/New%20project/Orizont%20RSS/bin/Release/net8.0-windows10.0.17763.0/Orizont.exe`.

## 2026-09-19 — Reorganizarea meniului Căutare în submeniuri logice

- Scop: gruparea celor 8 opțiuni din meniul `Căutare` al ferestrei principale în 3 submeniuri tematice accesibile pentru cititoarele de ecran (JAWS/NVDA).
- Modificări:
  - `MainWindow.xaml`: reorganizat meniul `_Căutare` în submeniurile `Căutare și filtrare articole`, `Descoperire feeduri noi` și `Vizualizări rapide`. Toate comenzile rapide de tastatură (`Ctrl+F`, `F3`, `Ctrl+Shift+F`, `Ctrl+4`, `Ctrl+Shift+U`) rămân gestionate la nivelul ferestrei și pe deplin funcționale.
  - `Resources/UiStrings.resx` și cele 7 fișiere de localizare (`de-DE`, `en-US`, `es-ES`, `fr-FR`, `hu-HU`, `it-IT`, `pt-BR`): adăugat cheile și traducerile corespunzătoare celor 3 noi submeniuri.
- Fișiere atinse: `MainWindow.xaml`, `Resources/UiStrings.resx`, `Resources/UiStrings.en-US.resx`, `Resources/UiStrings.de-DE.resx`, `Resources/UiStrings.es-ES.resx`, `Resources/UiStrings.fr-FR.resx`, `Resources/UiStrings.hu-HU.resx`, `Resources/UiStrings.it-IT.resx`, `Resources/UiStrings.pt-BR.resx`, `WORKLOG.md`, `docs/PROJECT-STATUS.md`.
- Verificări: compilare Release reușită cu 0 avertismente și 0 erori; `CoreSmoke` trecut cu 62 verificări; `git diff --check` trecut cu 0 erori.
- Executabil local de test: `file:///c:/Users/grigo/Documents/ChatGPT/New%20project/Orizont%20RSS/bin/Release/net8.0-windows10.0.17763.0/Orizont.exe`.

## 2026-09-19 — Corectarea căilor de pictograme (Icon) pentru ferestrele mutatate în Views/

- Scop: rezolvarea definitivă a excepției `XamlParseException` / `IOException` (`Cannot locate resource 'views/assets/orizontrss.ico'`) apărute la deschiderea ferestrelor din `Views/` (Setări, Ajutor, Autentificare NewsBlur, Istoric stare).
- Modificări:
  - `Views/SettingsWindow.xaml`, `Views/HelpWindow.xaml`, `Views/NewsBlurAuthWindow.xaml`, `Views/StatusHistoryWindow.xaml`, `Views/UpdateAvailableWindow.xaml`: schimbat referința relativă `Icon="Assets/OrizontRSS.ico"` în referință absolută la rădăcina asamblării `Icon="/Assets/OrizontRSS.ico"`.
- Fișiere atinse: `Views/SettingsWindow.xaml`, `Views/HelpWindow.xaml`, `Views/NewsBlurAuthWindow.xaml`, `Views/StatusHistoryWindow.xaml`, `Views/UpdateAvailableWindow.xaml`, `WORKLOG.md`.
- Verificări: compilare Release reușită cu 0 erori; `CoreSmoke` trecut cu 62 verificări; `git diff --check` trecut cu 0 erori.
- Executabil local de test: `file:///c:/Users/grigo/Documents/ChatGPT/New%20project/Orizont%20RSS/bin/Release/net8.0-windows10.0.17763.0/Orizont.exe`.

## 2026-09-19 — Corectarea erorii de deschidere a ferestrei Setări (SettingsWindow)

- Scop: remedierea excepției la deschiderea ferestrei Setări cauzată de dublarea accidentală a liniilor de inițializare a limbilor interfeței în constructorul `SettingsWindow.xaml.cs`.
- Modificări:
  - `Views/SettingsWindow.xaml.cs`: eliminat liniile de inițializare duplicat din constructor, restabilind popularea unică a listei de limbi `UiLanguage`.
- Fișiere atinse: `Views/SettingsWindow.xaml.cs`, `WORKLOG.md`.
- Verificări: compilare Release reușită cu 0 erori; `CoreSmoke` trecut cu 62 verificări; `git diff --check` trecut cu 0 erori.
- Executabil local de test: `file:///c:/Users/grigo/Documents/ChatGPT/New%20project/Orizont%20RSS/bin/Release/net8.0-windows10.0.17763.0/Orizont.exe`.

## 2026-09-19 — Implementarea sistemului de verificare și actualizare automată de pe GitHub Releases (Opțiunea A)

- Scop: adăugarea posibilității de verificare automată și la cerere a versiunilor noi lansate pe GitHub Releases (`api.github.com/repos/grifnas/OrizontRSS/releases/latest`), oferind utilizatorilor de cititoare de ecran (JAWS/NVDA) o fereastră accesibilă de notificare, afișarea notelor de lansare, descărcarea în fundal și lansarea securizată a instalatorului `OrizontSetup.exe`.
- Modificări:
  - `Models/AppUpdateInfo.cs`: creat modelul de date pentru versiunile remote din GitHub API.
  - `Services/Update/UpdateCheckerService.cs`: creat serviciul asincron de interogare GitHub API, comparare de versiuni semantice și descărcare cu raportare progres a instalatorului în `%TEMP%`.
  - `Views/UpdateAvailableWindow.xaml` & `.xaml.cs`: creat fereastra accesibilă WPF de notificare versiune nouă, cu afișarea versiunii curente/noi, note de lansare, bară de progres descărcare și butoanele „Descărcă și instalează”, „Deschide pe GitHub” și „Ignoră”.
  - `Models/AppSettings.cs`, `Views/SettingsWindow.xaml` & `.xaml.cs`: adăugat bifa `CheckAppUpdatesAtStartup` în Setări aplicație.
  - `MainWindow.xaml` & `.xaml.cs`: adăugat comanda „Verifică actualizări aplicație...” în meniul Ajutor și verificare automată la pornire în `MainWindow_Loaded`.
- Fișiere atinse: `Models/AppUpdateInfo.cs`, `Services/Update/UpdateCheckerService.cs`, `Views/UpdateAvailableWindow.xaml`, `Views/UpdateAvailableWindow.xaml.cs`, `Models/AppSettings.cs`, `Views/SettingsWindow.xaml`, `Views/SettingsWindow.xaml.cs`, `MainWindow.xaml`, `MainWindow.xaml.cs`, `WORKLOG.md`, `docs/PROJECT-STATUS.md`.
- Verificări: compilare Release reușită cu 0 erori; `CoreSmoke` trecut cu 62 verificări; `git diff --check` trecut cu 0 erori.
- Executabil local de test: `file:///c:/Users/grigo/Documents/ChatGPT/New%20project/Orizont%20RSS/bin/Release/net8.0-windows10.0.17763.0/Orizont.exe`.

## 2026-09-19 — Actualizarea foii de parcurs (ROADMAP.md) cu propunerile de funcționalități viitoare

- Scop: consemnarea propunerilor de funcționalități viitoare (Daily Digest, Auto Full-Text per feed, Ghid rapid de comenzi de tastatură, Arhivare locală comprimată) în foaia de parcurs oficială a proiectului (`docs/ROADMAP.md`).
- Modificări:
  - `docs/ROADMAP.md`: completat secțiunea „Idei pentru etape ulterioare” cu detalierea regulilor pentru Daily Digest, preluarea automată a textului complet per feed, dialogul accesibil de scurtături și arhivarea performantă.
- Fișiere atinse: `docs/ROADMAP.md`, `WORKLOG.md`.
- Verificări: `git diff --check` trecut cu 0 erori.

## 2026-09-18 — Mutarea fișierelor HTML ale ghidului utilizatorului în directorul dedicat docs/user-guides/

- Scop: curățarea rădăcinii proiectului prin mutarea celor 8 fișiere HTML ale ghidurilor de utilizare (`Ghid-utilizator-Orizont-RSS*.html`) într-un director dedicat `docs/user-guides/`, păstrând totodată copierea lor automată în folderul final de lucru la compilare.
- Modificări:
  - Mutat fișierele HTML din rădăcină în `docs/user-guides/`.
  - `CititorRSS.Jaws.csproj`: actualizat elementele `<Content>` cu `Link="docs\user-guides\%(FileName)%(Extension)"` pentru ca fișierele să fie plasate în subdirectorul `docs/user-guides/` și în folderul final de compilare al aplicației.
  - `Localization/UserGuideLocator.cs`: actualizat metoda `Find()` pentru a căuta fișierele atât în `docs/user-guides/`, cât și în folderul bazei executabilului.
  - `tools/verify-user-guides.ps1`, `tools/translate-user-guide.ps1`, `tools/verify-text-encoding.ps1`: actualizat căile de verificare către `docs/user-guides/`.
- Fișiere atinse: `docs/user-guides/*`, `CititorRSS.Jaws.csproj`, `Localization/UserGuideLocator.cs`, `tools/verify-user-guides.ps1`, `tools/translate-user-guide.ps1`, `tools/verify-text-encoding.ps1`, `WORKLOG.md`, `docs/PROJECT-STATUS.md`.
- Verificări: compilare Release reușită cu 0 erori; `CoreSmoke` trecut cu 62 verificări; `verify-user-guides.ps1` trecut cu 100% (7 limbi + sursă); `verify-text-encoding.ps1` trecut cu 0 erori; `git diff --check` trecut cu 0 erori.
- Executabil local de test: `file:///c:/Users/grigo/Documents/ChatGPT/New%20project/Orizont%20RSS/bin/Release/net8.0-windows10.0.17763.0/Orizont.exe`.

## 2026-09-18 — Eliminarea repetării titlului la mutarea focusului pe articole și anunțarea contextului sintetizat în bara de stare

- Scop: eliminarea citirii redundante a titlului articolului prin `Say(...)` la selecție/focus pe articole (întrucât cititorul de ecran JAWS/NVDA citește deja nativ titlul prin UIA) și furnizarea în bara de stare a contextului sintetic (folder curent, feed, număr de articole necitite/citite și indicatori de stare precum Favorit, De citit mai târziu, Text complet disponibil).
- Modificări:
  - `MainWindow.xaml.cs`:
    - În `Articles_SelectionChanged`, `ListBox_PreviewKeyDown_EdgeEarcon`, `Reader_KeyDown` (Escape înapoi la articole) și `FocusArticles`, s-a eliminat introducerea titlului articolului în mesajul anunțat de `Say(...)`, înlocuindu-se cu fanioanele de stare (`Favorit`, `De citit mai târziu`, `Text complet disponibil`) și sumarul panoului `ArticlePanelStatus()`.
    - În `ArticlePanelStatus()`, s-a adăugat furnizarea contextului de folder și feed curent când nu se află în vizualizare agregată pe foldere.
- Fișiere atinse: `MainWindow.xaml.cs`, `WORKLOG.md` și `docs/PROJECT-STATUS.md`.
- Verificări: compilare Release reușită cu 0 erori; `CoreSmoke` trecut cu 62 verificări; `git diff --check` trecut cu 0 erori.
- Executabil local de test: `file:///c:/Users/grigo/Documents/ChatGPT/New%20project/Orizont%20RSS/bin/Release/net8.0-windows10.0.17763.0/Orizont.exe`.

## 2026-09-18 — Păstrarea și întoarcerea la ultima poziție a focusului între panouri la Escape

- Scop: asigurarea întoarcerii exacte a focusului pe ultimul element selectat din lista de proveniență atunci când utilizatorul navighează între panouri (Feeduri, Articole, Conținut articol) și apasă tasta Escape.
- Modificări:
  - `MainWindow.xaml.cs`: adăugat tratarea tastei `Escape` în `Articles_KeyDown`, apelând `FocusFeeds()` pentru a muta focusul direct pe ultimul feed selectat în lista `Feeds`. Navigarea din cititor (`Reader`) înapoi la articole (`Articles`) păstra deja articolul citit.
- Fișiere atinse: `MainWindow.xaml.cs`, `WORKLOG.md` și `docs/PROJECT-STATUS.md`.
- Verificări: compilare Release reușită cu 0 erori; `CoreSmoke` trecut cu 62 verificări; `git diff --check` trecut cu 0 erori.
- Executabil local de test: `bin/Release/net8.0-windows10.0.17763.0/Orizont.exe`.

## 2026-09-18 — Optimizarea vitezei de sincronizare cu NewsBlur

- Scop: creșterea substanțială a vitezei de sincronizare și actualizare a articolelor din NewsBlur prin ajustarea parametrilor de paginare (`maxPages = 5` la actualizări de rutină) și eliminarea cererilor inutile de pagini istorice.
- Modificări:
  - `Services/NewsBlur/NewsBlurConnection.cs`: optimizat valoarea implicită `maxPages` la `5` în `GetStoriesAsync`.
- Fișiere atinse: `Services/NewsBlur/NewsBlurConnection.cs`, `WORKLOG.md` și `docs/PROJECT-STATUS.md`.
- Verificări: compilare Release reușită cu 0 erori; `CoreSmoke` trecut cu 62 verificări; `git diff --check` trecut cu 0 erori.
- Executabil local de test: `bin/Release/net8.0-windows10.0.17763.0/Orizont.exe`.

## 2026-09-18 — Implementarea Modelului D: Descoperirea feedurilor RSS pe categorii și căutare live web

- Scop: extinderea căutării pe subiecte cu un catalog local verificat structurat pe categorii (știri, tehnologie, știință, economie, cultură, sport - dimensiune sub 100 KB) combinat cu opțiunea de căutare live pe internet pentru feeduri noi.
- Modificări:
  - `Resources/FeedCatalog.json`: creat catalogul local structurat de feeduri.
  - `Models/FeedCatalogModel.cs`: creat clasele de date C# `CatalogFeedItem`, `CatalogCategory` și `CatalogRoot`.
  - `Services/Rss/TopicFeedSearchService.cs`: creat serviciul de filtrare locală (cu diacritice) și interogare live API.
  - `Views/DiscoverTopicWindow.xaml` & `.xaml.cs`: adăugat selectorul de categorii, căutarea în catalog și butonul de căutare live pe internet, cu validare și anunțuri accesibile.
- Fișiere atinse: `Resources/FeedCatalog.json`, `Models/FeedCatalogModel.cs`, `Services/Rss/TopicFeedSearchService.cs`, `Views/DiscoverTopicWindow.xaml`, `Views/DiscoverTopicWindow.xaml.cs`, `CititorRSS.Jaws.csproj`, `tests/CoreSmoke/Program.cs`, `WORKLOG.md` și `docs/PROJECT-STATUS.md`.
- Verificări: compilare Release reușită cu 0 erori; `CoreSmoke` trecut cu 62 verificări; `git diff --check` trecut cu 0 erori.
- Executabil local de test: `bin/Release/net8.0-windows10.0.17763.0/Orizont.exe`.

## 2026-09-18 — Omiterea câmpului Căutare articole la navigarea cu Tab

- Scop: omiterea câmpului de căutare articole (`ArticleSearch`) din bucla de navigare secvențială cu tasta Tab, menținându-l vizibil în interfață și accesibil prin comenzile rapide `Ctrl+F` și `F3`.
- Modificări:
  - `MainWindow.xaml`: adăugat `IsTabStop="False"` pe `ArticleSearch`.
- Fișiere atinse: `MainWindow.xaml`, `WORKLOG.md` și `docs/PROJECT-STATUS.md`.
- Verificări: compilare Release reușită cu 0 erori; `CoreSmoke` trecut cu 0 erori; `git diff --check` trecut cu 0 erori.
- Executabil local de test: `bin/Release/net8.0-windows10.0.17763.0/Orizont.exe`.

## 2026-09-18 — Adăugarea regulii 17 privind intervenția punctuală fără scanare generală necerută

- Scop: consemnarea explicită în `AGENTS.md` a regulii cerute de utilizator ca orice solicitare să fie rezolvată punctual, fără scanarea inutilă a întregului proiect. Scanarea completă se va efectua doar la cererea expresă a utilizatorului sau cu avertizare prealabilă când se impune.
- Modificări:
  - `AGENTS.md`: adăugată Regula 17 în secțiunea `Reguli active`.
- Fișiere atinse: `AGENTS.md`, `WORKLOG.md`, `docs/PROJECT-STATUS.md`.
- Verificări: `git diff --check` trecut cu 0 erori.
- Executabil local de test (neactivat - modificare de configurare/reguli): `bin/Release/net8.0-windows10.0.17763.0/Orizont.exe`.

## 2026-09-18 — Adăugarea poziției articolului [x din y] după status și titlu în lista de articole

- Scop: includerea explicită a poziției articolului (`x din y`) în secvența de citire JAWS/NVDA din lista de articole (`Articles`), plasată imediat după status (Citit/Necitit, Favorit, Mai târziu) și titlu, înainte de folder, sursă/feed, etichete și dată.
- Modificări:
  - `Models/Models.cs`:
    - Adăugat pe clasa `Article` proprietățile helper `DisplayIndex`, `DisplayTotal`, `PositionSummary` (`"{0} din {1}"`) și `StatusTitlePosition`.
    - Actualizat `Article.DisplayName` pentru a concatena poziția `PositionSummary` direct după titlu (`Title`), asigurând secvența exactă: status, titlu, poziție `x din y`, etichete, sursă/folder, dată.
  - `MainWindow.xaml.cs`:
    - În `RefreshArticleList()`: populat `DisplayIndex` (1-indexed) și `DisplayTotal` pentru fiecare articol din lista ordonată.
    - În `Articles_SelectionChanged`, `ListBox_PreviewKeyDown_EdgeEarcon` și navigările de focus/revenire: utilizat `StatusTitlePosition` pentru anunțurile din bara de stare.
- Comportamente protejate: formatul șirurilor de localizare a fost păstrat în armonie cu toate cele 8 fișiere `.resx` (1.191 chei sincronizate). Filtrele de articole, marcarea citit/necitit/favorit/mai târziu și cititorul de conținut rămân neschimbate.
- Fișiere atinse: `Models/Models.cs`, `MainWindow.xaml.cs`, `docs/PROJECT-STATUS.md` și `WORKLOG.md`.
- Verificări: compilare Release reușită cu 0 erori; `CoreSmoke` trecut cu 128 verificări; `LocalizationSmoke` trecut cu 1.191 resurse în 8 limbi; `verify-localization.ps1 -RequireComplete` trecut cu 0 erori; `verify-user-guides.ps1` și `verify-text-encoding.ps1` trecute; `git diff --check` trecut cu 0 erori.
- Executabil local de test (framework-dependent; necesită .NET 8 Desktop Runtime): `bin/Release/net8.0-windows10.0.17763.0/Orizont.exe`.

## 2026-09-17 — Compilare locală Orizont RSS 1.6.0: portabil și installer offline

- Cerință: creare locală, fără publicare, a unui installer și a unei versiuni ZIP portabile pentru 1.6.
- Versiune: proiectul principal și installerul au fost aliniate la `1.6.0`; ghidurile HTML incluse au fost actualizate în toate cele opt limbi. Nu au fost modificate paginile GitHub Pages, WinGet sau Release-ul public 1.5.4.
- Arhiva portabilă: `bin/Release/Orizont-RSS-1.6.0-win-x64.zip`, autonomă Windows x64, aproximativ 92 MB, hash SHA-256 `bc4e0313350b25f26d7acc301721da81d10c845040a399a8f91ab8aea61c3b08`. Directorul de distribuție a fost validat cu 444 fișiere eSpeak NG și fără `settings.json`, `feeds.json`, surse sau simboluri de depanare.
- Installer offline: `bin/Release/OrizontSetup-1.6.0.exe`, autonom, aproximativ 242 MB, cu arhiva portabilă și hash-ul incluse în resurse; hash SHA-256 `ff761660fe06d4910cb7c81c03d1d30a038aeaa41456f6e3ce229f7248d605a8`.
- Note de versiune: creat `RELEASE-NOTES-1.6.0.md`; verificatorul distribuției și `BUILDING.md` au fost actualizate pentru 1.6.0.
- Verificări: build/publish aplicație cu versiunea de fișier `1.6.0.0`; verificator distribuție trecut; CoreSmoke 128 verificări; LocalizationSmoke 1.191 resurse și 1.101 șiruri UI; `verify-localization.ps1 -RequireComplete`, `verify-user-guides.ps1` și `verify-text-encoding.ps1` trecute. NU1900 rămâne avertismentul de mediu la indexul de audit NuGet. O rulare paralelă a smoke-testurilor a generat temporar o blocare de fișier intermediar; rerularea secvențială a trecut.
- Verificare manuală necesară: rulează separat installerul 1.6.0, verifică alegerea limbii, instalarea, pornirea și dezinstalarea; apoi testează cu JAWS/NVDA funcțiile 1.6 și sincronizarea NewsBlur. Nu s-au executat instalări sau dezinstalări automat pentru a nu modifica sistemul utilizatorului.
- Decizie: distribuția este locală și nu a fost publicată, încărcată pe GitHub sau trimisă în WinGet.
- Linkuri locale: `bin/Release/Orizont-RSS-1.6.0-win-x64.zip` și `bin/Release/OrizontSetup-1.6.0.exe`.

## 2026-09-17 — Reordonarea citirii articolelor în JAWS: status, titlu, informații generale

- Scop: optimizarea ordinii de citire pentru utilizatorii de cititoare de ecran (JAWS/NVDA) în lista de articole (`Articles`), răspunzând cerinței ca statusul de citire (citit/necitit, favorit, de citit mai târziu) să fie anunțat primul, urmat de titlul articolului, iar informațiile de context (sursă/folder, data publicării, poziția în listă) să fie anunțate la final.
- Modificări:
  - `Models/Models.cs`:
    - Reordonat argumentele în `Article.DisplayName` (formatul de localizare existent `"{0}. {1}{2}{3}{4}. {5}{6}."`) astfel încât `{0}` este statusul principal (`Citit`/`Necitit`), `{1}` `Favorit. `, `{2}` `De citit mai târziu. `, `{3}` titlul articolului, `{4}` etichetele (dacă există), `{5}` sursa/folderul și `{6}` data publicării.
    - Adăugat proprietatea helper `StatusSummary` și proprietatea `FolderName` pe `Article`.
  - `MainWindow.xaml`:
    - În `ListBox.ItemTemplate` pentru `Articles`, `VisualState` a fost mutat deasupra `Title` și `VisualDetails`, asigurând că și navigarea pe elementele vizuale interne respectă aceeași secvență (status, titlu, detalii).
  - `MainWindow.xaml.cs`:
    - În `RefreshArticleList()`: completat asocierea `article.FolderName = feed.Folder;`.
    - În `Articles_SelectionChanged`, `ListBox_PreviewKeyDown_EdgeEarcon` și navigările aferente: actualizat anunțurile din bara de stare pentru a include `StatusSummary` înaintea titlului articolului (`{StatusSummary}. {Title}`), eliminând citirea titlului și folderului înaintea stării de lectură.
- Comportamente protejate: formatul șirurilor de localizare a fost păstrat în deplină armonie cu toate cele 8 fișiere `.resx` (1.191 chei sincronizate). Filtrele de articole, marcarea citit/necitit/favorit/mai târziu și cititorul de conținut rămân neschimbate.
- Fișiere atinse: `Models/Models.cs`, `MainWindow.xaml`, `MainWindow.xaml.cs`, `docs/PROJECT-STATUS.md` și `WORKLOG.md`.
- Verificări: compilare Release reușită cu 0 erori; `CoreSmoke` trecut cu 128 de verificări; `LocalizationSmoke` trecut cu 1.191 resurse și 1.101 șiruri UI; `verify-localization.ps1 -RequireComplete` trecut cu 0 erori în toate cele 8 limbi; `verify-user-guides.ps1` și `verify-text-encoding.ps1` trecute; `git diff --check` trecut cu 0 erori.
- Decizie: fără distribuție nouă, pachete sau modificări ale datelor utilizatorului.
- Executabil local de test (framework-dependent; necesită .NET 8 Desktop Runtime): `bin/Release/net8.0-windows10.0.17763.0/Orizont.exe`.

## 2026-09-17 — Reorganizarea modulară a fișierelor proiectului (Etapa 1)

- Scop: structurarea bazei de cod prin gruparea fizică a fișierelor C# și XAML din directorul rădăcină în subdirectoare modulare dedicate (Views, Models, Services, Storage, Common) și alinierea integrității resurselor de localizare.
- Reorganizare fișiere:
  - `Views/`: toate cele 18 ferestre și dialoguri secundare (.xaml și .xaml.cs). `App.xaml` și `MainWindow.xaml` rămân în rădăcină conform standardului WPF și compatibilității cu verificatorii automați.
  - `Models/`: entitățile de date (`Models.cs`, `AppSettings.cs`, `DiscoveredFeed.cs`, `BackupDocument.cs`, `AppVersionInfo.cs`).
  - `Services/`: organizat pe subdirectoare tematice: `Services/Rss/`, `Services/NewsBlur/`, `Services/Speech/`, `Services/Ai/`, `Services/Content/`.
  - `Storage/`: persistență, DPAPI și backup (`FeedStore.cs`, `SecretProtector.cs`, `BackupPolicy.cs`).
  - `Common/`: utilitare transversale și accesibilitate (`ColorThemeManager.cs`, `StatusAnnouncer.cs`).
- Comportamente protejate: namespace-ul `CititorRSS.Jaws` a fost păstrat identic în toate fișierele mutate, garantând zero riscuri de referințe sparte sau erori XAML. Datele utilizatorului, setările, comenzile de tastatură și canalele UIA JAWS/NVDA rămân neschimbate.
- Aliniere localizare: restaurat în `Resources/UiStrings.resx` cheia de dezabonare NewsBlur prezentă în celelalte 7 limbi (`Dezabonările au fost trimise, dar confirmarea dispariției din NewsBlur nu a reușit; cererile rămân în coadă. Detalii: {0}`), aducând inventarul complet la exact 1.191 de chei sincronizate în toate cele 8 limbi.
- Fișiere atinse: 69 de fișiere mutate în noile subdirectoare, `Resources/UiStrings.resx`, `docs/ROADMAP.md` și `WORKLOG.md`.
- Verificări: compilare Release reușită cu 0 erori (proiect principal și installer `OrizontSetup.csproj`); `CoreSmoke` trecut cu 128 verificări; `LocalizationSmoke` trecut cu 1.191 resurse și 1.101 șiruri UI; `EspeakSmoke` trecut cu succes; `verify-localization.ps1 -RequireComplete` trecut cu 0 erori; `verify-user-guides.ps1` și `verify-text-encoding.ps1` trecute; `git diff --check` trecut cu 0 erori.
- Decizie: fără distribuție, commit/push sau modificări ale datelor utilizatorului.
- Executabil local de test (framework-dependent; necesită .NET 8 Desktop Runtime): `bin/Release/net8.0-windows10.0.17763.0/Orizont.exe`.

## 2026-09-16 — Optimizări de accesibilitate UIA, focalizare de rând și robustizare RSS/Atom

- Scop: modernizarea canalului de anunțuri UIA pentru JAWS/NVDA/Narrator, focalizarea directă a elementului de listă selectat și sporirea robusteții la parsarea fluxurilor RSS/Atom.
- Accesibilitate UIA: `StatusAnnouncer.cs` emite acum `RaiseNotificationEvent` (`ActionCompleted`, `ImportantMostRecent`) cu fallback pe `LiveRegionChanged`, garantând citirea instantanee a mesajelor din bara de stare pe Windows 10/11 fără smulgerea focusului.
- Focalizare pe rând: `FocusFeeds()` și `FocusArticles()` din `MainWindow.xaml.cs` forțează explicit focusul pe containerul `ListBoxItem` selectat, asigurând citirea imediată a numelui și a stării feedului/articolului activ de către cititoarele de ecran la tastarea comenzilor rapide (`Ctrl+1`, `Ctrl+2`, `F6`).
- Robustizare RSS/Atom: `RssReader.cs` folosește `XmlReaderSettings` tolerant la caractere de control, prioritizează linkurile Atom cu `rel="alternate"` și parsează datele calendaristice RFC 822 / RFC 1123 recunoscând abrevierile de fus orar militare și civile (`GMT`, `UTC`, `EST`, `EDT`, `CET`, `CEST`, `EET`, etc.).
- Fișiere atinse: `StatusAnnouncer.cs`, `MainWindow.xaml.cs`, `RssReader.cs` și `WORKLOG.md`.
- Verificări: compilare Release cu 0 erori și 0 avertismente de cod (avertismentul NU1900 este de mediu pentru indexul de audit NuGet); CoreSmoke a trecut cu 128 de verificări pe 1.200 de articole; LocalizationSmoke a trecut pentru 1.191 de resurse și 1.101 șiruri UI în toate cele 8 limbi; `verify-localization.ps1 -RequireComplete` a trecut cu 0 erori; `EspeakSmoke` a trecut cu succes; `git diff --check` a trecut fără erori de formatare.
- Decizie: fără distribuție, commit/push sau modificări ale datelor utilizatorului.
- Executabil local de test (framework-dependent; necesită .NET 8 Desktop Runtime): `bin/Release/net8.0-windows10.0.17763.0/Orizont.exe`.

## 2026-09-16 — Asocierea sigură a dezabonărilor NewsBlur cu URL-uri canonice

- Simptom: după ștergerea mai multor feeduri locale, unele dispăreau, iar altele reveneau la sincronizarea următoare.
- Constatare: lista locală conținea variante fără `NewsBlurFeedId` pentru surse deja existente remote; URL-urile diferă prin aliasul `www` sau printr-o adresă publică FeedBurner/canonică. Compararea strictă a adreselor le trata drept abonamente diferite, astfel încât feedul remote putea fi importat din nou.
- Corecție: `NewsBlurFeedSnapshotPolicy` compară acum conservator aliasurile `www` și poate asocia o cerere de dezabonare cu un singur nume remote normalizat atunci când URL-ul public diferă. Cererile de ștergere și confirmarea dispariției folosesc aceeași potrivire; feedurile remote astfel identificate nu mai sunt reimportate.
- Protecție: căile diferite nu sunt unite automat decât printr-o potrivire unică și verificabilă; nu se fac modificări remote fără comanda explicită de sincronizare.
- Verificări: build Release reușit cu 0 erori; CoreSmoke 128 verificări; LocalizationSmoke 1.191 resurse și 1.108 șiruri UI; `verify-localization.ps1 -RequireComplete` fără probleme; `git diff --check` fără erori (doar avertismente informative LF→CRLF). NU1900 rămâne avertismentul de mediu pentru indexul de audit NuGet.
- Verificare manuală necesară: reșterge feedurile care au revenit, rulează sincronizarea și confirmă că dispar din Orizont și NewsBlur; o adresă cu cale realmente diferită, fără nume unic, trebuie să rămână neasociată și să nu fie ștearsă automat.
- Decizie: fără distribuție, commit/push sau ștergere automată a feedurilor deja revenite; utilizatorul decide explicit ce reșterge.
- Executabil local de test (framework-dependent; necesită .NET 8 Desktop Runtime): `bin/Release/net8.0-windows10.0.17763.0/Orizont.exe`.

## 2026-09-15 — Consolidarea documentației și a verificării de regresie

- Scop: executarea celor două puncte sigure și a celui pregătit din autocritica proiectului: alinierea documentației, curățarea controlată a fișierelor temporare și pregătirea unei liste fixe de regresie manuală.
- Documentație actualizată: `docs/PROJECT-STATUS.md` indică data reală de 15 septembrie 2026, inventarul verificat de 1.181 de chei și 1.100 de referințe UI și diferențiază cele șase assets pregătite manual de cele două arhive automate ale sursei afișate de GitHub. `docs/ROADMAP.md` conține aceleași valori și trimite la checklistul manual.
- Checklist nou: `docs/MANUAL-REGRESSION-CHECKLIST.md` grupează scenariile A–E pentru pornire/focus, feeduri/articole, meniuri/cititor, setări/localizare/contrast și actualizare/NewsBlur. Include criterii de acceptare și formular de consemnare pentru JAWS 2026 și NVDA.
- Curățare controlată: eliminat `patch.py`, script mecanic temporar folosit pentru modificări istorice deja integrate. Nu au fost șterse directoarele `bin`/`obj` sau alte artefacte necesare executabilului local; nu au fost atinse date, setări, feeduri, istoricul ori NewsBlur.
- Defect documentar corectat: antetul gol duplicat din partea superioară a jurnalului a fost eliminat, iar titlul jurnalului a devenit explicit; intrările istorice propriu-zise au fost păstrate.
- Verificări: `git diff --check` a trecut fără erori (au rămas doar avertismente informative despre conversia LF→CRLF); buildul și executabilul de test nu se aplică deoarece codul aplicației nu a fost modificat. Verificarea manuală JAWS/NVDA rămâne o etapă separată, executată pe baza noului checklist.
- Decizie: fără distribuție, commit/push, publicare GitHub, modificări NewsBlur sau ștergere de date ale utilizatorului.

## 2026-09-15 — Confirmarea manuală JAWS a checklistului de regresie

- Utilizatorul a executat cu JAWS 2026 lista manuală de regresie și confirmă funcționarea conform așteptărilor pentru pornire, focus/F6, maximizare/restaurare, listele de feeduri și articole, cititorul articolului, stările goale, căutarea `Ctrl+F`/`F3`/`Escape`, meniurile contextuale, stările articolelor, vocea, actualizarea și bara de stare.
- Singurul punct neconfirmat este partea vizuală a temelor de contrast din setări, pentru care este necesară o persoană văzătoare. NVDA nu a fost retestat în această rundă.
- Nu au fost modificate codul, datele utilizatorului, NewsBlur, GitHub sau distribuțiile. Nu se creează executabil nou pentru o confirmare manuală fără modificări de cod.

## 2026-09-15 — Atribuire transparentă la partajarea articolelor

- Cerință: mesajele trimise prin e-mail sau WhatsApp să precizeze că textul a fost preluat prin Orizont RSS, să ofere pagina de prezentare și să păstreze URL-ul sursei originale; traducerile să indice DeepL sau Google Translate când este cazul.
- Implementare: `ArticleSharing` construiește un footer unic cu linkul public `https://grifnas.github.io/OrizontRSS/`, eticheta sursei și nota opțională a serviciului de traducere. Partajarea din fereastra principală și din `ArticleReaderWindow` folosește footerul; pentru DeepL nota apare numai după traducerea efectivă și se resetează la încărcarea altui articol/original.
- Google Translate: `ArticleTranslationWindow` primește titlul și sursa articolului, afișează butoane accesibile de e-mail și WhatsApp și partajează textul tradus cu nota Google Translate. Originalul rămâne intact.
- Localizare: au fost adăugate și traduse în toate cele opt resurse cheile pentru atribuirea Orizont RSS, sursa articolului și nota traducerii automate.
- Teste: build Release reușit cu 0 erori; CoreSmoke a trecut cu 100 de verificări, inclusiv footerul original, cel tradus și păstrarea footerului la limitarea mesajelor; LocalizationSmoke a trecut cu 1.184 resurse și 1.103 șiruri UI în toate cele opt limbi; validatorul complet al localizării a trecut; pornirea executabilului a afișat `Orizont RSS 1.5.4`, cu fereastră și proces responsive; `git diff --check` a trecut fără erori. NU1900 rămâne avertisment de mediu pentru indexul de audit NuGet.
- Verificare manuală rămasă: JAWS/NVDA trebuie să confirme citirea footerului, ordinea butoanelor din fereastra traducerii și deschiderea efectivă a emailului/WhatsApp; nu s-au trimis mesaje reale în timpul testelor automate.
- Decizie: fără distribuție, publicare, commit/push sau modificări ale datelor locale/NewsBlur.
- Executabil local de test (framework-dependent; necesită .NET 8 Desktop Runtime): `bin/Release/net8.0-windows10.0.17763.0/Orizont.exe`.

## 2026-09-16 — Dezabonare NewsBlur păstrată până la confirmarea dispariției

- Simptom: după una sau două sincronizări, feeduri puse în coada de dezabonare reapăreau local.
- Cauză: aplicația elimina cererea din coadă imediat după răspunsul HTTP de la `delete_feed`, deși NewsBlur putea încă să returneze feedul în snapshotul următor.
- Corecție: după cererile de dezabonare reușite, aplicația verifică o singură dată OPML și feed-index. Cererea este scoasă din coadă numai dacă feedul lipsește din ambele; altfel rămâne persistentă pentru următoarea sincronizare și feedul nu este reimportat între timp.
- Verificări: build Release reușit cu 0 erori; CoreSmoke 124 verificări; LocalizationSmoke 1.191 resurse și 1.106 șiruri UI; `verify-localization.ps1 -RequireComplete` fără probleme; `git diff --check` fără erori. NU1900 rămâne avertismentul de acces la indexul de audit NuGet.
- Verificare manuală necesară: cu feedurile deja din coadă, rulează sincronizarea și confirmă că, dacă NewsBlur încă le raportează, ele rămân în coadă și nu reapar ca feeduri locale; după dispariția remote, coada trebuie închisă.
- Executabil local de test (framework-dependent; necesită .NET 8 Desktop Runtime): `bin/Release/net8.0-windows10.0.17763.0/Orizont.exe`.

## 2026-09-16 — Corecție pentru ștergerea locală a feedurilor fără ID NewsBlur

- Simptom: feedurile șterse local, dar neasociate încă prin `NewsBlurFeedId`, reveneau după sincronizare deoarece NewsBlur le raporta ca abonamente remote.
- Cauză: `Delete_Click` punea anterior în coada de dezabonare numai feedurile cu ID NewsBlur; feedurile fără ID erau astfel importate din nou ca `remoteOnly`.
- Corecție: după inițializarea contului NewsBlur, ștergerea locală pune în coadă și feedurile fără ID, folosind adresa verificabilă. La următoarea sincronizare, NewsBlur le dezabonează dacă există remote; dacă nu există, cererea este închisă fără efect. Mesajele de confirmare și informare au fost localizate în toate cele opt limbi.
- Comportamente protejate: profilurile noi rămân în import unidirecțional, feedurile demonstrative nu sunt afectate, iar ștergerea locală necesită în continuare confirmare explicită.
- Verificări: build Release reușit cu 0 erori; CoreSmoke 124 verificări; LocalizationSmoke 1.189 resurse și 1.106 șiruri UI; `verify-localization.ps1 -RequireComplete` fără probleme; `git diff --check` fără erori. NU1900 rămâne avertismentul de acces la indexul de audit NuGet.
- Verificare manuală necesară: șterge un feed fără `NewsBlurFeedId`, pornește sincronizarea și confirmă că nu revine în listă; verifică și că feedul este eliminat din NewsBlur la următoarea oglindire.
- Executabil local de test (framework-dependent; necesită .NET 8 Desktop Runtime): `bin/Release/net8.0-windows10.0.17763.0/Orizont.exe`.

## 2026-09-16 — Confirmare controlată după adăugarea feedurilor în NewsBlur

- Scop: eliminarea ambiguității mesajului „Feeduri trimise”, care nu confirma anterior apariția abonamentului în NewsBlur.
- Modificări: după fiecare lot de adăugări locale reușite, aplicația așteaptă scurt și citește o singură dată feed-indexul NewsBlur; asociază `NewsBlurFeedId` doar pentru adresele reapărute și anunță separat feedurile încă neconfirmate. Nu retransmite feedurile și nu modifică feedurile locale, setările sau datele remote în afara cererilor de adăugare deja inițiate de sincronizarea utilizatorului.
- Fișiere atinse: `MainWindow.xaml.cs`, cele opt `Resources/UiStrings*.resx`, `docs/PROJECT-STATUS.md` și `WORKLOG.md`.
- Verificări: build Release reușit cu 0 erori; CoreSmoke 124 verificări; LocalizationSmoke 1.187 resurse și 1.106 șiruri UI; `verify-localization.ps1 -RequireComplete` fără probleme; `git diff --check` fără erori. NU1900 rămâne avertismentul de acces la indexul de audit NuGet.
- Verificare manuală necesară: cu o sesiune NewsBlur reală, utilizatorul trebuie să confirme că bara de stare raportează feedurile confirmate/neconfirmate și că o rulare ulterioară nu retransmite feedurile deja asociate.
- Executabil local de test (framework-dependent; necesită .NET 8 Desktop Runtime): `bin/Release/net8.0-windows10.0.17763.0/Orizont.exe`.

## 2026-09-16 — Confirmare manuală pentru navigarea alfabetică Feeduri și Articole

- Utilizatorul a confirmat că saltul după prima literă funcționează în ambele liste, iar focalizarea se mută corect pe elementul găsit.
- Ordinea cronologică a articolelor și navigarea cu săgeți rămân conforme așteptărilor. Nu au fost necesare modificări suplimentare.

## 2026-09-16 — Confirmare manuală a focalizării alfabetice

- Utilizatorul a verificat cu cititorul de ecran că apăsarea unei litere selectează și focalizează feedul corect, iar navigarea ulterioară cu săgețile continuă de la acel feed.
- Funcția de salt alfabetic este confirmată ca funcțională; nu au fost necesare modificări suplimentare, builduri sau distribuții.

## 2026-09-16 — Navigare după inițială și în lista Articole

- Cerință: aceeași comandă de salt după prima literă să fie disponibilă și pentru articole.
- Modificări: `FeedListNavigation` oferă acum căutare circulară și după titlul articolelor; `MainWindow` mută explicit selecția și focalizarea pe rândul găsit în lista Articole, păstrând ordinea cronologică existentă. Textul de ajutor al listei Articole a fost completat în toate cele opt limbi.
- Verificări: build Release fără erori; CoreSmoke 124 verificări; LocalizationSmoke 1.184 resurse în toate limbile; validatorul localizării fără probleme; `git diff --check` fără erori. NU1900 rămâne avertismentul de acces la indexul de audit NuGet.
- Verificare manuală necesară: JAWS/NVDA trebuie să confirme saltul, focalizarea și continuarea cu săgeți în lista Articole.
- Executabil local de test (framework-dependent; necesită .NET 8 Desktop Runtime): `bin/Release/net8.0-windows10.0.17763.0/Orizont.exe`.

## 2026-09-16 — Corecție focalizare după saltul alfabetic

- Simptom raportat: bara de stare anunța feedul găsit după literă, dar focalizarea JAWS rămânea pe rândul anterior.
- Corecție: după schimbarea selecției, `MainWindow` actualizează layout-ul, obține containerul `ListBoxItem` corespunzător și mută explicit focalizarea WPF și tastatura pe acel rând.
- Verificări: build Release reușit cu 0 erori; CoreSmoke 122 verificări; LocalizationSmoke 1.184 resurse în toate cele opt limbi; `verify-localization.ps1 -RequireComplete` fără probleme; `git diff --check` fără erori. NU1900 rămâne avertismentul de acces la indexul de audit NuGet.
- Verificare manuală necesară: JAWS/NVDA trebuie să confirme că după apăsarea literei săgețile continuă de la feedul găsit, nu de la feedul inițial.
- Executabil local de test (framework-dependent; necesită .NET 8 Desktop Runtime): `bin/Release/net8.0-windows10.0.17763.0/Orizont.exe`.

## 2026-09-15 — Sursă lizibilă pentru traducerile DeepL și Google Translate

- Cerință: ambele servicii de traducere să primească, pe cât posibil, textul curățat al articolului, nu conținutul RSS brut cu reclame, meniuri și HTML.
- Implementare: adăugat `ArticleTranslationSource`, care preferă `FullContent` existent, încearcă o singură reîncărcare prin extractorul lizibil al `RssReader`, apoi revine la textul RSS normalizat dacă pagina nu poate fi accesată. Fluxurile DeepL și Google Translate din fereastra principală și din cititorul Orizont folosesc aceeași rezolvare.
- Comportamente protejate: traducerea nu modifică originalul salvat; fallbackul local rămâne disponibil; atribuirea serviciului din footer continuă să reflecte textul efectiv distribuit.
- Teste: build Release reușit cu 0 erori; CoreSmoke a trecut cu 102 verificări, inclusiv preferința textului extras și fallbackul; LocalizationSmoke și validatorul tuturor celor opt limbi au trecut; pornirea executabilului a afișat `Orizont RSS 1.5.4` și procesul a fost responsive; `git diff --check` a trecut fără erori. NU1900 rămâne avertisment de mediu pentru indexul de audit NuGet.
- Verificare manuală rămasă: compararea rezultatului tradus înainte/după reîncărcarea textului, cu JAWS/NVDA, și confirmarea că reclamele/meniurile nu mai apar când pagina oferă un articol lizibil.
- Decizie: fără distribuție, publicare, commit/push sau modificări NewsBlur.
- Executabil local de test (framework-dependent; necesită .NET 8 Desktop Runtime): `bin/Release/net8.0-windows10.0.17763.0/Orizont.exe`.

## 2026-09-15 — Mesaj vizibil pentru panoul Conținut articol

- Simptom raportat: când panoul „Conținut articol” era gol, mesajul „Nu este selectat niciun articol”/„Conținutul articolului selectat nu este afișat” nu era vizibil.
- Corecție: `ReaderEmptyState` primește `Panel.ZIndex="10"`, astfel încât mesajul să rămână vizibil deasupra TextBox-ului read-only, inclusiv pe teme sau șabloane WPF care desenează fundalul controlului.
- Comportamente protejate: mesajul este în continuare afișat numai când textul cititorului este gol, dispare când există conținut, păstrează numele UI Automation și nu modifică citirea, focalizarea, meniul contextual sau navigarea cu săgeți.
- Verificări: build Release reușit cu 0 erori; CoreSmoke a trecut cu 94 verificări; LocalizationSmoke a trecut cu 1.173 resurse și 1.092 șiruri UI; testul verifică explicit nivelul vizual al mesajului. NU1900 rămâne avertismentul de acces la indexul de audit NuGet.
- Verificare manuală necesară: confirmarea vizuală și anunțarea mesajului cu JAWS/NVDA în panoul gol, precum și dispariția lui după selectarea unui articol.
- Decizie: fără distribuție, publicare sau modificări ale feedurilor, setărilor, istoricului ori NewsBlur.
- Executabil local de test (framework-dependent; necesită .NET 8 Desktop Runtime): `bin/Release/net8.0-windows10.0.17763.0/Orizont.exe`.
- Confirmare ulterioară: utilizatorul a verificat că mesajul este anunțat în bara de stare. Afișarea vizuală direct în fereastra „Conținut articol” rămâne neconfirmată și este lăsată pentru o eventuală îmbunătățire de layout.
- Clarificare utilizator: bara de stare este considerată bună și funcțională; afișarea în fereastra propriu-zisă nu este încă la nivelul dorit, dar poate fi îmbunătățită ulterior.

## 2026-09-14 — Revizie concentrată a etichetelor și mesajelor din setări

- Raport utilizator: în interfața spaniolă, în meniul Setări apare o formulare percepută ca „Configuración/Configuration”; a cerut verificarea și a altor limbi/niveluri.
- Verificare: etichetele de meniu și fereastră sunt localizate consecvent („Configuración”, „Configuración de la aplicación”, „Configuración de voz”, „Configuración de inteligencia artificial”). Șirul bilingv exact „Configuración/Configuration” nu există în resursa spaniolă sau în XAML-ul meniului. Utilizatorul a confirmat ulterior că forma engleză „Configuration” nu mai apare; simptomul raportat este închis.
- Corecții: mesajele de configurare Gemini din spaniolă, germană, franceză, maghiară, italiană, portugheză și engleză indică acum meniul printr-o cale clară și folosesc denumirea care corespunde etichetei setărilor. Mesajul DeepL în franceză a fost uniformizat, iar mesajele de eroare Gemini/DeepL în engleză au fost clarificate.
- Protecții de regresie: `LocalizationSmoke` verifică acum etichetele Setări aplicație, Setări voci și Setări Inteligență artificială, atât pentru meniul principal, cât și pentru titlul ferestrei, în toate cele șapte limbi secundare.
- Domeniu: numai șiruri localizate, teste și documentație; nu s-a schimbat logica aplicației, focusul, feedurile, preferințele, istoricul ori sincronizarea NewsBlur.
- Verificări: `verify-localization.ps1 -RequireComplete` a trecut pentru 1.173 chei în fiecare limbă; build Release reușit cu 0 erori; CoreSmoke a trecut cu 94 verificări; LocalizationSmoke a trecut cu 1.173 resurse și 1.092 șiruri UI; JAWS/NVDA nu au fost rulate manual. NU1900 indică indisponibilitatea indexului de audit NuGet, nu o eroare de compilare.
- Decizie: build local de test; fără distribuție, publicare sau commit/push. Nu a fost nevoie de diagnostic suplimentar după confirmarea utilizatorului.
- Confirmare ulterioară: utilizatorul a verificat interfața și raportează că „Configuration” nu mai apare. Confirmarea se limitează la acest simptom.
- Executabil local de test (framework-dependent; necesită .NET 8 Desktop Runtime): `bin/Release/net8.0-windows10.0.17763.0/Orizont.exe`.

## 2026-09-13 — Actualizarea stării CLA pentru PR-ul WinGet

- Verificare GitHub în timp real: utilizatorul a semnat CLA; botul a eliminat eticheta `Needs-CLA`. Etichetele curente includ `Azure-Pipeline-Passed` și `Validation-Completed`; auto-merge este activ, iar PR-ul #431971 așteaptă aprobarea unui moderator Microsoft.
- Corecție documentară: `docs/ROADMAP.md` nu mai prezintă semnarea CLA drept acțiune restantă. `docs/PROJECT-STATUS.md` conținea deja starea corectă.
- Fișiere atinse: `docs/ROADMAP.md` și `WORKLOG.md`.
- Verificare: comparată cu PR-ul și evenimentele publice GitHub la 13 septembrie 2026; intervenția este doar documentară, deci buildul și executabilul de test nu se aplică. Nu s-a modificat GitHub.

## 2026-09-13 — Corecție pentru anunțul tehnic din rezultatele cuvintelor-cheie

- Completare după rulare: build Release reușit cu 0 erori și avertismentul de mediu NU1900 pentru indexul de audit NuGet inaccesibil; CoreSmoke a trecut cu 82 de verificări pe 1.200 de articole; `git diff --check` a trecut, cu avertismente informative LF→CRLF. XAML-ul cu numele UI Automation explicit compilează.
- Executabil local de test (framework-dependent): `bin/Release/net8.0-windows10.0.17763.0/Orizont.exe`. Confirmarea anunțului cu JAWS/NVDA rămâne manuală.

- Simptom raportat cu JAWS: înaintea titlului articolului era anunțat textul tehnic „Keyword alert item”. Modificarea anterioară verificase proprietatea `AccessibleText`, nu numele efectiv expus de elementul WPF prin UI Automation.
- Corecție: fiecare `ListBoxItem` primește explicit `AutomationProperties.Name` legat la textul curat; obiectul record returnează același text simplu prin `ToString()`, eliminând fallbackul generat care include tipul și proprietățile obiectului.
- Comportamente protejate: rândul păstrează titlul și cuvântul-cheie, fără numele feedului; selecția, focusul, navigarea, deschiderea, „Mai târziu” și Escape nu se schimbă.
- Fișiere atinse: `KeywordArticleAlertWindow.xaml`, `KeywordArticleAlertWindow.xaml.cs`, `tests/CoreSmoke/Program.cs`, `docs/PROJECT-STATUS.md` și `WORKLOG.md`.
- Verificări: CoreSmoke verifică eliminarea tipului și proprietăților tehnice din `ToString()`; build/teste și rezultatul se completează după rulare. Anunțul UI Automation necesită confirmare manuală JAWS/NVDA.
- Fără distribuție/publicare și fără accesarea feedurilor, setărilor sau datelor NewsBlur.

## 2026-09-13 — Curățarea textului ascuns din potrivirile cuvintelor-cheie

- Simptom: utilizatorul a raportat potriviri ale căutării locale care nu păreau să conțină termenul. Alerta automată nu s-a deschis deoarece articolele noi nu aveau potriviri; aceasta rămâne comportamentul corect, separat de scanarea arhivei.
- Cauză identificată în cod: importul RSS elimina etichetele HTML, dar putea păstra textul scripturilor/stilurilor; matcherul căuta în textul brut, astfel încât un termen ascuns putea declanșa potrivirea.
- Modificare: adăugat `ArticleTextNormalizer`, folosit atât la importul RSS cât și înaintea potrivirii automate/manuale. Elimină blocurile script/style/noscript/svg/template/head, comentariile și etichetele/atributele HTML; decodifică entitățile HTML. Potrivirea normalizează și diacriticele românești, astfel încât `nevazator` să poată corespunde cu `nevăzător`.
- Comportamente protejate: căutarea în titlu și textul lizibil al articolului, prioritatea termenilor configurați, maximum trei rezultate, lista accesibilă, focusul, deschiderea, „Mai târziu” și delimitarea alertelor automate la articolele noi. Nu s-a accesat și nu s-a modificat arhiva locală sau NewsBlur.
- Fișiere atinse: `ArticleTextNormalizer.cs`, `KeywordArticleMatcher.cs`, `RssReader.cs`, testele `CoreSmoke`, `docs/PROJECT-STATUS.md`, `docs/ROADMAP.md` și `WORKLOG.md`.
- Verificări: build Release reușit cu 0 erori; a apărut avertismentul de mediu NU1900 deoarece indexul de audit NuGet nu a putut fi accesat. CoreSmoke a trecut cu 81 de verificări pe 1.200 de articole; `git diff --check` a trecut, cu avertismente informative Git LF→CRLF.
- Verificare manuală rămasă: repetarea căutării arhivei și verificarea cu JAWS a rezultatelor; articolele RSS existente pot necesita o actualizare a feedului pentru a înlocui conținutul stocat de parserul vechi.
- Decizie: modificare locală; fără distribuție, publicare, actualizare RSS/NewsBlur sau modificări ale datelor existente.
- Executabil local de test: `bin/Release/net8.0-windows10.0.17763.0/Orizont.exe`.

## 2026-09-13 — Simplificarea anunțului rezultatelor cuvintelor-cheie

- Cerință: utilizatorul a confirmat că fereastra apare normal și a cerut eliminarea datelor tehnice din rândurile rezultatelor, păstrând cuvântul-cheie care a produs potrivirea.
- Modificare: rândurile din listă anunță acum titlul articolului și cuvântul-cheie; numele feedului și alte metadate tehnice nu sunt afișate. Comportamentele de focalizare, deschidere, „Mai târziu”, Escape și revenire la focus rămân neschimbate. Cheia de localizare a fost actualizată în toate cele opt limbi.
- Fișiere atinse: `KeywordArticleAlertWindow.xaml.cs`, `Resources/UiStrings*.resx`, testele `CoreSmoke`, `docs/PROJECT-STATUS.md`, `docs/ROADMAP.md` și `WORKLOG.md`.
- Verificări: build Release reușit cu 0 erori; a apărut avertismentul de mediu NU1900 deoarece indexul de audit NuGet nu a putut fi accesat. CoreSmoke a trecut cu 79 de verificări pe 1.200 de articole; LocalizationSmoke a trecut cu 1.160 de resurse și 1.070 de șiruri UI pentru română și cele șapte limbi secundare; `verify-localization.ps1 -RequireComplete` a raportat zero chei lipsă/în plus, duplicate, șiruri goale, erori de formatare/termeni/structură sau texte românești netraduse. `git diff --check` a trecut, cu avertismente Git informative LF→CRLF.
- Verificare manuală rămasă: JAWS 2026/NVDA trebuie să confirme că lista citește titlul și cuvântul-cheie fără numele feedului.
- Decizie: modificare locală; fără distribuție, publicare sau modificări ale datelor locale/NewsBlur.
- Executabil local de test: `bin/Release/net8.0-windows10.0.17763.0/Orizont.exe`. Confirmarea anunțului cu JAWS/NVDA rămâne manuală.

## 2026-09-13 — Căutare manuală a cuvintelor-cheie în arhiva locală

- Simptom: utilizatorul avea cuvintele-cheie configurate corect, dar nu apărea niciun dialog. Cauza identificată: dialogul automat se declanșează doar pentru articole nou descărcate, nu scanează articolele deja stocate.
- Comportamente protejate: alertele automate după actualizare continuă să verifice doar articole noi; maximum trei rezultate; titlu, feed și cuvânt-cheie anunțate; dialogul comun păstrează deschiderea articolului, „Mai târziu”, Escape și revenirea focusului. Căutarea manuală este locală și nu modifică articolele sau NewsBlur până când utilizatorul alege explicit o acțiune.
- Modificare: adăugată în meniul Căutare comanda „Caută în articolele existente după cuvinte-cheie”. Caută în articolele păstrate local, sortează descrescător după data publicării și afișează cel mult trei rezultate în dialogul accesibil. Dacă nu sunt configurate cuvinte sau nu există potriviri, mesajul este anunțat prin bara de stare. Instrucțiunile din setări și dialog disting alertele automate de scanarea arhivei.
- Fișiere atinse: `KeywordArticleMatcher.cs`, `KeywordArticleAlertWindow.xaml.cs`, `MainWindow.xaml`, `MainWindow.xaml.cs`, `SettingsWindow.xaml`, `Resources/UiStrings*.resx`, testele `CoreSmoke`, `docs/PROJECT-STATUS.md`, `docs/ROADMAP.md` și `WORKLOG.md`.
- Verificări: build Release reușit cu 0 avertismente și 0 erori; CoreSmoke a trecut cu 78 de verificări pe 1.200 de articole; LocalizationSmoke a trecut cu 1.160 de resurse și 1.070 de șiruri UI pentru română și cele șapte limbi secundare; `verify-localization.ps1 -RequireComplete` a raportat zero chei lipsă/în plus, duplicate, șiruri goale, erori de formatare/termeni/structură ori texte românești netraduse. `git diff --check` a trecut; Git afișează doar avertismente informative LF→CRLF. Rulările `dotnet run` ale testelor au afișat avertismentul de mediu NU1900 deoarece indexul de audit NuGet nu a putut fi accesat; testele au trecut.
- Verificare manuală rămasă: utilizatorul verifică în JAWS 2026/NVDA accesarea comenzii din meniul Căutare, anunțarea rezultatelor/lipsei lor, navigarea cu săgeți, Enter, Tab, „Mai târziu” și Escape.
- Decizie: modificare locală; fără distribuție, publicare, actualizare RSS/NewsBlur sau schimbări în datele existente.
- Executabil local de test: `bin/Release/net8.0-windows10.0.17763.0/Orizont.exe`; nu a fost pornit pe profilul utilizatorului. Testarea manuală cu JAWS/NVDA rămâne necesară.

## 2026-09-13 — Fereastră accesibilă pentru rezultatele cuvintelor-cheie

- Cerință confirmată: alertele să nu se limiteze la sunet/Toast Windows; articolele potrivite trebuie prezentate într-o fereastră distinctă, focalizată și utilizabilă cu cititorul de ecran.
- Comportamente protejate: potrivirea fără diferențierea majusculelor în titlu și conținut, prioritatea cuvintelor configurate, limita de trei rezultate, alertele sonore existente, fluxurile RSS/NewsBlur și stările articolelor. Nu se modifică datele remote.
- Modificare: potrivirile NewsBlur și RSS se adună pe durata întregii actualizări și se prezintă într-o singură fereastră WPF Orizont. Focusul inițial este pe listă; fiecare rând include titlul, feedul și cuvântul-cheie. Enter/deschiderea accesează cititorul Orizont, acțiunea „Adaugă la Mai târziu” salvează local și anunță rezultatul prin regiune live, iar Escape închide fereastra. La închidere, focalizarea anterioară este restaurată. Textele noi sunt traduse în toate cele opt limbi; pachetul NuGet pentru Toast Windows nefolosit a fost eliminat.
- Fișiere atinse: `KeywordArticleMatcher.cs`, `KeywordArticleAlertWindow.xaml`, `KeywordArticleAlertWindow.xaml.cs`, `MainWindow.xaml.cs`, `CititorRSS.Jaws.csproj`, `SettingsWindow.xaml`, `Resources/UiStrings*.resx`, testele `CoreSmoke` și `LocalizationSmoke`, `docs/PROJECT-STATUS.md`, `docs/ROADMAP.md` și `WORKLOG.md`.
- Verificări: build Release reușit cu 0 avertismente și 0 erori; CoreSmoke 75 verificări; LocalizationSmoke 1.154 resurse/limbă pentru ro-RO și cele șapte culturi secundare; validatorul complet fără chei lipsă/duplicate, erori de formatare sau texte românești netraduse; `git diff --check` fără erori (doar avertismente informative de normalizare LF→CRLF).
- Verificare manuală rămasă: focalizarea și anunțurile cu JAWS 2026/NVDA, acțiunile butoanelor și revenirea cu Escape. Aplicația nu a fost lansată pe profilul utilizatorului, pentru a evita o posibilă sincronizare NewsBlur automată.
- Decizie: modificare locală; fără distribuție, publicare, schimbări în feeduri, istoric sau contul NewsBlur.
- Executabil local de test: `bin/Release/net8.0-windows10.0.17763.0/Orizont.exe`; necesită .NET 8 Desktop Runtime.

## 2026-09-13 — Închidere sigură în timpul sincronizării NewsBlur

- Context: utilizatorul a raportat o eroare neașteptată la închiderea aplicației. Nu a fost disponibil un raport tehnic cu stack trace, deci cauza exactă nu este confirmată.
- Revizuirea codului a găsit o cale de cursă: sincronizarea manuală a articolelor/stărilor nu era așteptată de handlerul de închidere, astfel încât salvarea/închiderea putea concura cu actualizările sale locale.
- Corecție: închiderea anulează sincronizarea manuală, așteaptă finalizarea oricărei sincronizări de stare și abia apoi persistă feedurile/setările; continuările de pornire și sincronizare automată nu încep operații noi după inițierea închiderii.
- Fișiere atinse: `MainWindow.xaml.cs`, `docs/PROJECT-STATUS.md`, `docs/ROADMAP.md` și `WORKLOG.md`.
- Verificări: build Release reușit cu 0 avertismente și 0 erori; CoreSmoke a trecut cu 68 verificări și 1.200 de articole; LocalizationSmoke a trecut cu 1.139 de resurse și 1.060 de referințe UI; validatorul a raportat zero lipsuri, duplicate, erori de formatare sau texte românești netraduse. `git diff --check` a trecut după eliminarea unui spațiu final dintr-o înregistrare mai veche a jurnalului.
- Verificare manuală rămasă: închiderea aplicației în timp ce sincronizarea manuală a articolelor/stărilor rulează; JAWS trebuie să confirme mesajul de oprire. Nu s-a lansat aplicația pe profilul utilizatorului.
- Decizie: fără distribuție nouă și fără acces la contul NewsBlur.
- Executabil local de test: `bin/Release/net8.0-windows10.0.17763.0/Orizont.exe`; necesită .NET 8 Desktop Runtime.
- Confirmare utilizator: închiderea obișnuită a aplicației funcționează bine; nu s-a testat încă închiderea în timp ce sincronizarea manuală rulează.

## 2026-09-13 — Teste pentru filtrarea notificărilor Toast

- Scop: întărirea verificării automate pentru funcția 1.6 fără a modifica comportamentul observabil al notificărilor.
- Modificare: extrasă într-un selector pur logica de potrivire a cuvintelor-cheie; Toast-urile continuă să caute fără diferențierea majusculelor în titlu și conținut, câte o notificare per articol și maximum trei per actualizare.
- Teste adăugate: potrivire fără diferențierea majusculelor, căutare în conținut, prioritatea ordinii configurate, deduplicarea alertelor per articol, ignorarea termenilor goi și limita de trei.
- Fișiere atinse: `ToastNotificationService.cs`, `tests/CoreSmoke/Program.cs`, `docs/PROJECT-STATUS.md`, `docs/ROADMAP.md` și `WORKLOG.md`.
- Verificări: build Release reușit cu 0 avertismente și 0 erori; CoreSmoke a trecut cu 73 verificări și 1.200 de articole; LocalizationSmoke a trecut cu 1.139 de resurse și 1.060 de referințe UI; validatorul a raportat zero lipsuri, duplicate, erori de formatare sau texte românești netraduse; `git diff --check` a trecut.
- Verificare manuală rămasă: toast-uri Windows și JAWS/NVDA, inclusiv cu aplicația minimizată. Nicio notificare nu a fost trimisă în această verificare automată.
- Decizie: doar sursă locală; fără distribuție sau publicare.
- Executabil local de test: `bin/Release/net8.0-windows10.0.17763.0/Orizont.exe`; necesită .NET 8 Desktop Runtime.

## 2026-09-13 — Integrarea și verificarea locală a funcțiilor 1.6

- Pași din foaia de parcurs: River of News, earcons pentru navigare și notificări Toast la cuvinte-cheie.
- Modificări: conectat semnalul de capăt al listei la listele Feeduri și Articole; localizat titlul Toast-ului prin resursele aplicației în toate cele opt limbi și adăugat test pentru traducerea/formatul placeholderului. Comportamentul de selecție River of News rămâne bazat pe cheile stabile, nu pe etichetele traduse.
- Fișiere atinse: `MainWindow.xaml`, `ToastNotificationService.cs`, `Resources/UiStrings*.resx`, `tests/LocalizationSmoke/Program.cs`, `docs/PROJECT-STATUS.md`, `docs/ROADMAP.md` și `WORKLOG.md`.
- Verificări: CoreSmoke trecut cu 68 verificări; LocalizationSmoke trecut pentru ro-RO și cele șapte limbi secundare (1.139 resurse/limbă); validatorul complet fără lipsuri, duplicate, erori de formatare sau traduceri românești netraduse; build Release fără avertismente și erori; `git diff --check` pe fișierele acestei etape trecut cu avertismente informative LF→CRLF.
- Verificare manuală: nu s-a pornit aplicația. Confirmarea JAWS/NVDA a earcon-urilor, focalizării River of News și a anunțării notificărilor Windows, inclusiv când aplicația e minimizată, rămâne necesară.
- Decizie: implementare doar locală; fără distribuție, publicare, acces NewsBlur sau modificări ale datelor utilizatorului.
- Executabil local de test (framework-dependent): `bin/Release/net8.0-windows10.0.17763.0/Orizont.exe`; necesită .NET 8 Desktop Runtime.

## 2026-09-13 — Corecție a excepției la schimbarea vederii River of News

- Simptom: două rapoarte locale indicau `InvalidOperationException: Sequence contains no matching element` în `FolderFilter_SelectionChanged`, la alegerea filtrelor pentru „River of News”.
- Cauză: elementele din filtre erau găsite cu `First()` comparând etichetele afișate în română (`Necitite`, `Oricând`); comparația nu este stabilă în toate limbile/interfețele.
- Corecție: selecția folosește acum helperul existent `SelectComboItem` și cheile stabile `Unread`/`Anytime`; starea de suprimare a evenimentului este restabilită în `finally`.
- Fișiere modificate pentru această intervenție: `MainWindow.xaml.cs`, `docs/PROJECT-STATUS.md`, `docs/ROADMAP.md` și `WORKLOG.md`. Modificările preexistente ale utilizatorului au fost păstrate.
- Verificări: rerulare secvențială după o interferență temporară de fișiere intermediare produsă de lansarea paralelă inițială; build Release trecut cu 0 avertismente/erori; CoreSmoke trecut cu 68 verificări și 1.200 de articole; LocalizationSmoke trecut pentru ro-RO și toate cele șapte limbi secundare (1.138 resurse/limbă); validator complet trecut cu zero erori. `git diff --check` pe fișierele acestei corecții a trecut; au rămas doar avertismentele Git informative LF→CRLF.
- Verificare manuală: aplicația nu a fost pornită și nu s-a accesat NewsBlur, pentru a nu declanșa sincronizarea; JAWS/NVDA trebuie să confirme schimbarea vederii și stabilitatea filtrelor.
- Decizie: nicio distribuție nouă și nicio modificare a datelor locale sau remote.
- Executabil local de test (framework-dependent): `bin/Release/net8.0-windows10.0.17763.0/Orizont.exe`; necesită .NET 8 Desktop Runtime.

## 2026-09-13 — Opțiuni separate pentru sincronizarea NewsBlur la pornire

- Cerință: posibilitatea de a activa/dezactiva din Setări sincronizările NewsBlur.
- Modificare: adăugate două bife independente pentru feeduri/foldere și articole/stări la pornire. Sincronizarea periodică completă rămâne controlată separat de opțiunea și intervalul existente; comenzile manuale rămân disponibile. Pe un profil nou, sincronizarea articolelor/stărilor așteaptă importul inițial al structurii.
- Fișiere atinse pentru această intervenție: `AppSettings.cs`, `NewsBlurConnection.cs`, `MainWindow.xaml.cs`, `SettingsWindow.xaml`, `SettingsWindow.xaml.cs`, `Resources/UiStrings*.resx`, `tests/CoreSmoke/Program.cs`, `docs/PROJECT-STATUS.md`, `docs/ROADMAP.md` și `WORKLOG.md`. Schimbările preexistente fără legătură au fost păstrate.
- Verificări: build Release reușit cu 0 avertismente/erori; CoreSmoke trecut cu 68 verificări; validatorul de localizare și LocalizationSmoke au trecut pentru română și cele șapte limbi secundare. `git diff --check` a indicat doar un spațiu final la `WORKLOG.md:19`, într-o înregistrare preexistentă fără legătură; linia nu a fost modificată.
- Verificare manuală: nu s-a pornit aplicația pe profilul utilizatorului și nu s-a folosit sesiunea NewsBlur reală, pentru a evita pornirea sincronizării sau modificarea datelor remote. Confirmarea JAWS/NVDA pentru accesarea, citirea și persistența noilor bife rămâne necesară.
- Decizie: nu s-a creat distribuție și nu s-au modificat feedurile, istoricul, datele remote, versiunea publică sau GitHub.
- Executabil local de test (framework-dependent): `bin/Release/net8.0-windows10.0.17763.0/Orizont.exe`; necesită .NET 8 Desktop Runtime.

* Scop: Implementarea funcționalităților River of News, notificări sonore (Earcons) și alerte vizuale (Toasts) cu cuvinte cheie.
* Fișiere modificate:
  - MainWindow.xaml și MainWindow.xaml.cs: integrare River of News în lista de foldere, adăugare evenimente de tastatură pentru earcons la capetele listelor, apelare serviciu notificări la adăugarea articolelor noi.
  - SettingsWindow.xaml și SettingsWindow.xaml.cs: adăugare opțiune pentru cuvinte cheie notificări.
  - AppSettings.cs: adăugare setare KeywordAlerts.
  - SoundAlertService.cs: adăugare funcții PlayFolderChanged și PlayListEnd.
  - ToastNotificationService.cs (nou): implementare alerte folosind Microsoft.Toolkit.Uwp.Notifications.
  - CititorRSS.Jaws.csproj: adăugare pachet NuGet, modificare TargetFramework la
et8.0-windows10.0.17763.0 pentru suport notificări Windows.
* Teste rulate: dotnet build cu succes (0 erori).
* Executabil test: c:\Users\grigo\Documents\ChatGPT\New project\Orizont RSS\bin\Debug\net8.0-windows10.0.17763.0\Orizont.exe
## 2026-09-13 — Curățarea cache-urilor reconstruibile

- Cerință: curățarea fișierelor temporare din proiect, păstrând sursele, istoricul și arhivele locale de revenire.
- Copie de siguranță înainte de ștergere: `../Orizont-RSS-source-safety-before-cache-cleanup-20260913-183019.zip`, 616 fișiere, 12,86 MiB. Fiecare intrare a fost comparată SHA-256 cu fișierul sursă; arhiva exclude `.git`, directoarele de build și numele convenite pentru date locale/secrete. SHA-256 arhivă: `1EA2F5EF881C72E4D5EA8FEE1B58BEFFE439636885F5F742CBBCC0C9FBE27E72`.
- Eliminate 10 directoare generate: `bin/Debug`, `obj`, `packaging/installer/bin`, `packaging/installer/obj` și `bin`/`obj` din CoreSmoke, LocalizationSmoke și EspeakSmoke. Verificarea înaintea ștergerii a confirmat că toate căile sunt în repository, fără puncte de reanalizare sau fișiere cu nume de setări, feeduri, backupuri ori baze de date. Spațiu eliberat estimat: 697,9 MiB.
- Păstrate: toate cele 17 directoare locale `test-*`, finalurile/installer-ele 1.5.3 și 1.5.4, checkpointul de rollback, sursele neînregistrate, manifestele WinGet și scripturile auxiliare. Executabilul local curent din `bin/Release/net8.0-windows10.0.17763.0/Orizont.exe` a rămas intact.
- Nu s-au modificat codul aplicației, datele utilizatorului, feedurile, setările sau NewsBlur; nu s-a creat o distribuție și nu s-a publicat nimic. Testele nu au fost relansate după eliminarea cache-urilor, deoarece ar recrea directoarele curățate; buildul și smoke-testele anterioare rămân valabile pentru sursa neschimbată.

## 2026-09-13 — Remedierea codării, localizării și verificărilor automate

- Scop: corectarea constatărilor din auditul complet al resurselor și documentației, fără schimbarea comportamentelor aplicației sau a datelor utilizatorului.
- Resurse UI: corectate textele recuperabile prin conversie reversibilă în germană, spaniolă, franceză și portugheză; eliminate din toate cele opt culturi 11 chei istorice/orfane, inclusiv variante cu diacritice pierdute și două chei Toast vechi. Cheile canonice folosite de aplicație au fost păstrate.
- Documentație: restaurată codarea UTF-8 a secțiunii istorice din acest jurnal și corectate fragmentele deteriorate din ghidurile română, germană, spaniolă, franceză și portugheză.
- Protecții automate: validatoarele și `LocalizationSmoke` detectează acum mojibake și chei obsolete; verificatorul de text scanează ghiduri, toate resursele, documentația și pagina publică. Scripturile PowerShell folosite de CI au BOM UTF-8 pentru Windows PowerShell 5.1. Workflow-ul CI și validarea completă compilează explicit instalatorul.
- Build/teste: aplicația Release compilată cu 0 erori; avertismentul NU1900 rămâne de mediu (indexul de audit NuGet nu a putut fi accesat). Instalator Release: 0 avertismente/erori. CoreSmoke: 82 verificări pe 1.200 de articole. LocalizationSmoke: 1.149 de resurse și 1.070 de șiruri UI detectate pentru ro-RO și cele șapte culturi. eSpeakSmoke: 132 voci și 104 variante. Verificatoarele localizării, ghidurilor și codării au trecut inclusiv în Windows PowerShell 5.1; 39 de fișiere text au zero marcatori de codare deteriorată.
- Verificare manuală: aplicația nu a fost lansată pe profilul utilizatorului, pentru a nu porni sincronizarea NewsBlur; confirmarea JAWS/NVDA și evaluarea editorială umană a formulărilor rămân manuale.
- Nu s-au schimbat feeduri, setări, istoric, date NewsBlur, versiunea sau Release-ul public 1.5.4. Nu s-a creat distribuție.
- Executabil local de test: `bin/Release/net8.0-windows10.0.17763.0/Orizont.exe`.

Acest jurnal păstrează trasabilitatea modificărilor efective din proiect. Se notează acțiunile asupra fișierelor, nu raționamentul intern al agentului.

## 2026-09-12 — Actualizarea paginilor publice la versiunea 1.5.4

- Motiv: după publicarea release-ului `v1.5.4`, utilizatorul a observat că pagina de prezentare anunța încă versiunea 1.5.3.
- Modificări: toate cele opt pagini localizate din `docs/index*.html` afișează acum 1.5.4 în titlul secțiunii de descărcare, subsol și metadatele JSON-LD `softwareVersion`. Linkurile de instalare și descărcare rămân direcționate către release-ul latest. `docs/PROJECT-STATUS.md` și `docs/ROADMAP.md` reflectă release-ul public și assets verificate.
- Comportamente păstrate: nu s-au modificat codul aplicației, linkurile, versiunile installerului/portabilului, feedurile, setările, datele NewsBlur sau arhivele de distribuție.
- Verificări: toate cele opt pagini trec verificarea statică pentru absența lui 1.5.3, `softwareVersion` 1.5.4 și păstrarea linkurilor; `git diff --check` a trecut. Avertismentele LF→CRLF sunt informative.
- Publicarea a fost inițial blocată de indisponibilitatea acreditărilor în sesiunea Codex și de permisiunile read-only ale conectorului GitHub. Utilizatorul a confirmat apoi că Git Credential Manager era deja conectat; accesul la ramura `main` a fost verificat din nou prin Git.
- Flux reușit: avertizarea a persistat și după încercarea setării globale cu calea exactă. Push-ul a reușit apoi din PowerShell-ul obișnuit, cu `-c safe.directory=<calea exactă>` limitat la comanda respectivă, după conectarea GCM. JAWS a anunțat progresul până la „100% / done”.
- Rezultat verificat: commitul `3857f5e7b5f39a575e8da44447867d4fa4971ffd` de pe `main` corespunde commitului local; pagina live afișează „Versiunea 1.5.4”. `docs/PROJECT-STATUS.md` și `docs/ROADMAP.md` au fost actualizate pentru a consemna publicarea.
- Nu s-a creat un executabil și nu s-a creat o distribuție nouă; schimbarea privește numai paginile și documentația publică.

## 2026-09-12 — Variante vocale eSpeak NG și setări extinse

- Scop: adaptarea în Orizont RSS a variantelor și controalelor eSpeak NG din Orizont Interpret, fără preluarea rutării audio specifice acelei aplicații.
- Cod și setări: selectorul separat al variantei eSpeak NG, reglajul intonației și fallback-ul anunțat către vocea de bază; preferințele noi se salvează în configurație și în backup fără a schimba SAPI5 sau Gemini.
- Date/licență: adăugate variantele oficiale `ian`, `mike2` și `Reed` din eSpeak NG 1.52.0; proveniența și GPL-3.0-or-later sunt notate în `ThirdParty/eSpeakNG/UPSTREAM.md`.
- Localizare: etichetele, mesajul de fallback și starea listării variantelor sunt traduse în română, engleză, spaniolă, franceză, germană, portugheză, maghiară și italiană.
- Verificări: build Release fără erori sau avertismente; CoreSmoke trecut (56 verificări); LocalizationSmoke trecut pentru en-US, es-ES, fr-FR, de-DE, pt-BR, hu-HU și it-IT; 948/948 chei verificate pentru fiecare limbă secundară; eSpeakSmoke trecut cu 132 voci, 104 variante, vocea română și sinteza Ian/Mike2/Reed cu intonație la 22050 Hz. Backup-ul păstrează limba, varianta și intonația.
- Verificare manuală: JAWS/NVDA trebuie să confirme focalizarea și anunțurile din Setări voce și să asculte vocile/variantele efective; nu a fost folosit profilul utilizatorului și nu s-au atins setări active.
- Distribuție: nu s-a creat și nu s-a publicat o distribuție nouă.

## 2026-09-12 — Confirmări manuale eSpeak și feedul de test

- Confirmare utilizator: setările vocale funcționează, iar modificările rămân după închiderea aplicației.
- Confirmare utilizator: feedul de test există deja în lista de surse; nu s-a adăugat încă o copie.
- Foaia de parcurs a fost actualizată: pentru exemplele RSS rămân de confirmat actualizarea efectivă, focalizarea pe primul articol și ștergerea cu confirmare. Nu s-a creat o distribuție și nu s-a reconstruit executabilul, deoarece această intervenție actualizează doar documentația.

## 2026-09-09 — Verificare elemente publice și WinGet

- Scop: verificarea paginii GitHub Pages, a Release-ului 1.5.3 și a pregătirii manifestului WinGet, fără creare de distribuție nouă.
- Fișiere actualizate: `docs/PROJECT-STATUS.md`, `docs/ROADMAP.md`, `WORKLOG.md`.
- Pagina publică: pagina principală și toate cele opt pagini localizate s-au încărcat; fiecare afișează versiunea 1.5.3, linkul recomandat către `OrizontSetup.exe`, alternativa portabilă și structura accesibilă cu titluri, regiuni și texte alternative. `robots.txt` și `sitemap.xml` sunt prezente și coerente.
- Release: API-ul GitHub confirmă Release stabil `v1.5.3`, cu arhiva Windows și `OrizontSetup.exe` încărcate. Hash-ul local al arhivei (`7536070499680C2C2859C69C181BB8B6689EFA510E51C8E61E01DBD4EB48F6EB`) corespunde manifestului și assetului public.
- WinGet: clientul local este `1.29.290`; `winget validate --manifest packaging\\winget\\Grifnas.OrizontRSS\\1.5.3` a reușit. Căutarea exactă și căutarea după nume nu găsesc încă pachetul, deci manifestul nu este publicat în catalog și nu s-a creat un PR automat.
- Comportament protejat: aplicația, instalatorul existent, release-ul 1.5.3 și datele utilizatorului nu au fost modificate.
- Verificare manuală: instalarea/dezinstalarea au fost deja testate de utilizator; retestarea țintită JAWS/NVDA pentru instalator și verificarea instalării WinGet non-administrator rămân pași manuali.
- Distribuție: nu s-a creat și nu s-a publicat o versiune nouă.
- Executabil de test: nu s-a reconstruit; versiunea locală existentă rămâne `bin/Release/net8.0-windows/Orizont.exe`.

## 2026-09-09 — NewsBlur adăugat pe roadmap

- Scop: consemnarea unei integrări viitoare cu NewsBlur, fără schimbarea aplicației funcționale.
- Fișiere actualizate: `docs/ROADMAP.md`, `docs/PROJECT-STATUS.md`, `WORKLOG.md`.
- Plan consemnat: adaptor separat, autentificare și consimțământ explicit, import abonamente/foldere, sincronizare controlată a stărilor și păstrarea OPML ca rezervă.
- Sursă tehnică: documentația API oficială NewsBlur — <https://www.newsblur.com/api>.
- Verificări: `git diff --check` și inspecția documentelor; nu s-a modificat codul și nu s-a creat distribuție nouă.
- Executabil de test: nu s-a reconstruit; pentru verificarea versiunii locale existente se poate folosi `bin/Release/net8.0-windows/Orizont.exe`.

## 2026-09-07 — Exemple RSS pentru testare în fiecare limbă

- Scop: oferirea unui exemplu de lucru imediat pentru fiecare limbă a interfeței, la cererea utilizatorului.
- Fișiere adăugate: `DemoFeedCatalog.cs`.
- Fișiere actualizate: `Models.cs`, `MainWindow.xaml`, `MainWindow.xaml.cs`, `tests/CoreSmoke/Program.cs`, toate resursele `Resources/UiStrings*.resx`, `docs/PROJECT-STATUS.md`, `docs/ROADMAP.md`.
- Comportament: meniul Feeduri are comenzile „Adaugă feed demonstrativ local”, „Adaugă exemple RSS pentru limba interfeței” și „Elimină feedurile demonstrative”. Feedul local conține trei articole fictive, inclusiv marcaje citit/favorit/Mai târziu, și nu este trimis la actualizare pe internet. Feedul online al limbii curente este verificat înainte de salvare; duplicatele sunt refuzate.
- Corecție de focalizare: după adăugarea unui exemplu, filtrul de folder este mutat automat pe folderul demonstrativ, iar feedul și primul articol rămân vizibile și selectabile.
- Catalog online: câte o adresă RSS oficială pentru română, engleză, spaniolă, franceză, germană, portugheză, maghiară și italiană. Catalogul este separat de feedurile personale și marchează vizibil exemplele în lista accesibilă.
- Verificări: build Release reușit fără erori sau avertismente; CoreSmoke trecut cu 26 verificări; localizare completă 829/829 pentru toate cele opt limbi; ghidurile verificate pentru en, es, fr, de, pt, hu și it; `git diff --check` fără erori.
- Verificare manuală: trebuie efectuată de utilizator cu JAWS/NVDA pentru focusul după adăugare, citirea celor trei articole și confirmarea eliminării; serviciul Computer Use nu este disponibil în această sesiune.
- Distribuție: nu s-a creat și nu s-a publicat o versiune nouă.
- Executabil de test: `bin/Release/net8.0-windows/Orizont.exe`.

## 2026-09-08 — Metadate SEO pentru pagina publică

- Scop: îmbunătățirea indexării și a previzualizărilor la distribuirea paginii GitHub Pages.
- Fișiere actualizate: toate cele opt `docs/index*.html`, `docs/PROJECT-STATUS.md`, `docs/ROADMAP.md`.
- Fișiere adăugate: `docs/sitemap.xml`, `docs/robots.txt`.
- Comportament: fiecare pagină are descriere localizată, URL canonical propriu, nouă legături `hreflang` inclusiv `x-default`, Open Graph, Twitter Card și JSON-LD pentru `WebSite` și `SoftwareApplication`. Sitemap-ul enumeră toate paginile cu URL-uri absolute și este declarat în robots.txt.
- Protecții: nu s-au adăugat meta-keywords și nu s-a modificat aplicația Windows, instalatorul sau datele utilizatorului.
- Verificări: toate cele opt pagini au câte un description, canonical, nouă hreflang, JSON-LD și opt metadate Open Graph; JSON-LD se parsează fără erori; sitemap-ul este XML valid; `git diff --check` fără erori.
- Publicare: modificările sunt pregătite local; nu s-a făcut commit/push și nu s-a creat distribuție nouă.

## 2026-09-09 — Capturi demonstrative în limba engleză

- Scop: înlocuirea textului românesc din galeria publică cu o limbă internațională comună, conform aprobării utilizatorului.
- Fișiere actualizate: `docs/assets/screenshots/main-window.png`, `reader.png`, `context-menu.png`, `settings.png`, `docs/assets/screenshots/README.md`, `docs/PROJECT-STATUS.md`, `docs/ROADMAP.md`.
- Comportament vizual: cele patru previzualizări păstrează dimensiunea 1440×882 și structura WPF demonstrativă, dar afișează interfața, meniul contextual, cititorul și setările în engleză. Datele sunt fictive și nu includ profilul personal.
- Verificări: imaginile au fost regenerate offline și inspectate vizual; textul românesc și caracterele afișate greșit au fost eliminate; utilitarul temporar de generare a fost șters după folosire.
- Distribuție: nu s-a creat o distribuție nouă.

## 2026-09-08 — Commit și push GitHub pentru modificările publice

- Scop: publicarea automată a modificărilor aprobate de utilizator.
- Acțiune: commitul `5a491b6` („Add multilingual RSS demos and SEO metadata”) a fost împins cu succes în `origin/main` pentru repository-ul `grifnas/OrizontRSS`.
- Verificare: `ls-remote` confirmă hash-ul remote `5a491b65d4d8c93f53a039b13da5a1d1db8c7a4d`; arborele local este curat.
- Notă: nu s-a creat release, instalator nou sau distribuție nouă; GitHub Pages poate avea nevoie de câteva minute pentru redeploy.

## 2026-09-07 — Localizare maghiară și italiană

- Scop: adăugarea limbilor `hu-HU` și `it-IT`, solicitată ca necesitate stringentă.
- Fișiere adăugate: `Resources/UiStrings.hu-HU.resx`, `Resources/UiStrings.it-IT.resx`, `Ghid-utilizator-Orizont-RSS.hu.html`, `Ghid-utilizator-Orizont-RSS.it.html`, `docs/index.hu.html`, `docs/index.it.html`.
- Fișiere actualizate: `Localization/UiCulture.cs`, `Localization/UserGuideLocator.cs`, `packaging/installer/InstallerLanguage.cs`, `tests/LocalizationSmoke/Program.cs`, `tools/verify-localization.ps1`, `tools/verify-user-guides.ps1`, `tools/verify-distribution.ps1`, `tools/translate-localization.ps1`, `tools/translate-user-guide.ps1`, `docs/index*.html`, `README.md`, `docs/PROJECT-STATUS.md`, `docs/ROADMAP.md`, `WORKLOG.md`.
- Comportament: detectarea automată după limba Windows recunoaște maghiara și italiana; ambele apar în Setări și în alegerea inițială a instalatorului; ghidurile și paginile publice au pagini dedicate. Traducerile sunt incluse static și nu adaugă dependențe la rularea aplicației.
- Verificări: build aplicație Release fără erori sau avertismente; build instalator fără erori; CoreSmoke trecut (16 verificări, 1.200 articole); LocalizationSmoke trecut pentru toate cele șapte culturi testate, inclusiv `hu-HU` și `it-IT`; eSpeakSmoke trecut (132 voci); verificarea localizării 814/814 pentru fiecare cultură; verificarea ghidurilor trecută pentru en, es, fr, de, pt, hu și it.
- Verificare manuală: executabilul aplicației a pornit și a rămas activ în smoke testul local; testarea cu JAWS/NVDA a listelor de limbă și a anunțurilor rămâne necesară înaintea unei distribuții publice.
- Distribuție: nu s-a creat și nu s-a publicat o versiune nouă.
- Executabil de test: `bin/Release/net8.0-windows/Orizont.exe`.

## 2026-09-07 — Pregătirea capturilor pentru pagina publică

- Scop: pregătirea galeriei de capturi de ecran recomandate pentru pagina GitHub Pages.
- Fișier adăugat: `docs/assets/screenshots/README.md`, cu cele patru capturi necesare și regulile de confidențialitate.
- Documentație actualizată: `docs/ROADMAP.md`, cu etapa și blocajul curent.
- Verificare: în proiect nu existau capturi ale interfeței, ci doar pictogramele aplicației. S-a încercat capturarea ferestrei reale prin serviciul Windows Computer Use, dar acesta a răspuns `Trusted RPC service is not configured: sky`. Nu s-au generat imagini artificiale și nu s-au folosit datele personale din profilul local.
- Distribuție: nu s-a creat și nu s-a publicat o versiune nouă.

## 2026-09-07 — Galerie vizuală demonstrativă pe GitHub Pages

- Scop: adăugarea unor imagini pentru promovarea interfeței, fără capturarea profilului personal.
- Fișiere adăugate: `docs/assets/screenshots/main-window.png`, `reader.png`, `context-menu.png`, `settings.png`.
- Fișiere actualizate: toate cele opt `docs/index*.html`, cu galerie responsive, text alternativ și descrieri localizate; `docs/ROADMAP.md`.
- Metodă: imaginile au fost generate offline cu un utilitar temporar WPF, folosind componente vizuale și date demonstrative. Utilitarul temporar a fost eliminat după generare.
- Verificări: cele opt pagini conțin fiecare cele patru imagini și câte patru texte alternative; imaginile au fost inspectate vizual și decupate la 1440×882 pentru eliminarea zonei negre de randare; nu sunt incluse date personale sau chei API.
- Distribuție: nu s-a creat și nu s-a publicat o versiune nouă.

## 2026-09-07 — Cerință GitHub pentru autentificare în doi pași

- Scop: consemnarea emailului GitHub care solicită activarea 2FA pentru contul `grifnas`.
- Fișiere modificate: `docs/ROADMAP.md`, `WORKLOG.md`.
- Termen: **21 octombrie 2026, ora 00:00 UTC**; după termen, accesul la GitHub va fi limitat până la activarea 2FA.
- Acțiune cerută utilizatorului: configurarea 2FA la <https://github.com/settings/two_factor_authentication/setup/intro> și păstrarea codurilor de recuperare într-un loc sigur.
- Impact asupra proiectului: niciunul asupra codului, feedurilor, articolelor, release-urilor sau GitHub Pages.
- Verificări: documentația a fost verificată textual; nu s-a modificat codul și nu s-a creat distribuție.
- Executabil de test: nu este necesar pentru această actualizare exclusiv documentară.

## 2026-09-06 — Workflow de sincronizare a pachetelor

- Scop: consemnarea modului obligatoriu prin care modificările ajung atât în instalator, cât și în versiunea portabilă.
- Fișiere modificate: `docs/ROADMAP.md`, `WORKLOG.md`.
- Documentație: foaia de parcurs precizează folosirea aceleiași stări a sursei, creșterea versiunii, buildurile și testele, actualizarea hash-ului și încărcarea ambelor pachete în același release GitHub; pagina publică trebuie verificată după publicare.
- Verificări: documentația a fost verificată textual; nu s-a modificat codul și nu s-a creat distribuție.
- Executabil de test: nu este necesar pentru o modificare exclusivă de documentație.

## 2026-09-06 — Menționarea contribuției OpenAI Codex pe pagina publică

- Scop: prezentarea transparentă a colaborării la fel ca în secțiunea „Despre” a aplicației.
- Fișiere modificate: toate cele șase `docs/index*.html`, `docs/PROJECT-STATUS.md`, `WORKLOG.md`.
- Comportament: fiecare limbă afișează contribuția lui Grigore Frișan și OpenAI Codex și leagă documentul complet `ACKNOWLEDGEMENTS.md`.
- Verificări: toate cele șase pagini conțin mențiunea și legătura; nu s-a modificat codul aplicației și nu s-a creat distribuție.
- Executabil de test: nu este necesar pentru o modificare exclusivă GitHub Pages.

## 2026-09-06 — Selectarea automată a limbii pe pagina publică

- Scop: deschiderea paginii GitHub Pages în limba preferată a browserului utilizatorului.
- Fișiere modificate: `docs/index.html`, `docs/PROJECT-STATUS.md`, `WORKLOG.md`.
- Comportament: numai URL-ul rădăcină detectează `navigator.languages`/`navigator.language`; limbile ro, en, es, fr, de și pt trimit la pagina corespunzătoare, iar orice altă limbă trimite la engleză. Pagini precum `index.en.html` nu sunt redirecționate, astfel încât alegerea manuală rămâne funcțională.
- Verificări: hartă statică pentru toate cele șase pagini și fallback engleză; nu s-a modificat codul aplicației și nu s-a creat distribuție.
- Executabil de test: nu este necesar pentru o modificare exclusivă GitHub Pages.

## 2026-09-05 — Restaurarea dependențelor în CI

- Scop: corectarea celui de-al doilea eșec al workflow-ului GitHub după separarea surselor instalatorului.
- Fișiere modificate: `.github/workflows/ci.yml`, `WORKLOG.md`.
- Cauză: `LocalizationSmoke` și `eSpeakSmoke` erau rulate cu `--no-restore` pe runner curat, fără `project.assets.json`.
- Remediere: cele două comenzi permit restaurarea normală a dependențelor.
- Verificări: ambele smoke testuri trecute local cu restaurare normală; workflow-ul GitHub va rula din nou după commit.
- Notă: avertizarea GitHub despre Node.js 20 rămâne informativă și nu blochează execuția.

## 2026-09-05 — Repararea workflow-ului CI

- Scop: eliminarea eșecurilor repetate GitHub Actions raportate prin email.
- Fișiere modificate: `CititorRSS.Jaws.csproj`, `docs/PROJECT-STATUS.md`, `WORKLOG.md`.
- Cauză: globurile implicite SDK includeau sursele proiectului separat `packaging/installer` în compilarea aplicației principale, iar referința Windows Forms exista doar în proiectul instalatorului.
- Remediere: sursele C# și XAML ale instalatorului sunt excluse explicit din proiectul aplicației; instalatorul rămâne compilat prin `packaging/installer/OrizontSetup.csproj`.
- Verificări: build Release fără erori; CoreSmoke trecut (16 verificări, 1.200 articole); LocalizationSmoke trecut pentru en-US, es-ES, fr-FR, de-DE și pt-BR; eSpeakSmoke trecut (132 voci); verificarea localizării și ghidurilor trecută.
- Notificările de eroare au fost mutate în Coș înainte de remediere; următorul workflow GitHub va confirma remedierea pe server.

## 2026-09-05 — Localizarea dialogului de limbă pentru cititoarele de ecran

- Scop: eliminarea anunțului românesc „Limba instalatorului” atunci când interfața instalatorului este în engleză.
- Fișiere modificate: `packaging/installer/LanguageWindow.xaml.cs`, `WORKLOG.md`.
- Remediere: numele și textul de ajutor pentru lista de limbi și instrucțiunile dialogului sunt actualizate din textele limbii selectate.
- Verificări: publicare win-x64 fără erori.
- Executabil de test: `bin/Release/installer-1.5.3-win-x64/OrizontSetup.exe`.

## 2026-09-05 — Buton public pentru instalator

- Scop: facilitarea descărcării pentru utilizatorii finali printr-un buton direct către instalator.
- Fișiere modificate: `docs/index.html`, `docs/index.en.html`, `docs/index.es.html`, `docs/index.fr.html`, `docs/index.de.html`, `docs/index.pt.html`, `docs/PROJECT-STATUS.md`, `WORKLOG.md`.
- Comportament: toate cele șase pagini GitHub Pages au buton principal „instalează” către `releases/latest/download/OrizontSetup.exe`; arhiva portabilă rămâne link alternativ către ultimul release. Butonul are stil vizibil și indicator de focus accesibil.
- Verificări: fiecare pagină conține ambele linkuri; URL-ul public al instalatorului răspunde HTTP 200 și livrează 161.696.832 bytes.
- Executabil de test: nu s-a modificat codul aplicației; instalatorul public verificat este `https://github.com/grifnas/OrizontRSS/releases/latest/download/OrizontSetup.exe`.

## 2026-09-05 — Localizarea etichetei folderului de instalare

- Scop: eliminarea anunțului mixt română-engleză pentru câmpul folderului de instalare.
- Fișiere modificate: `packaging/installer/MainWindow.xaml.cs`, `WORKLOG.md`.
- Remediere: numele de automatizare al grupului și textul de ajutor al câmpului sunt setate din limba selectată, nu rămân valorile românești din XAML.
- Verificări: publicare win-x64 fără erori.
- Executabil de test: `bin/Release/installer-1.5.3-win-x64/OrizontSetup.exe`.

## 2026-09-05 — Localizarea anunțului pentru pictograma desktop

- Scop: corectarea anunțului JAWS/NVDA care rămânea în română după alegerea limbii engleze.
- Fișiere modificate: `packaging/installer/MainWindow.xaml.cs`, `WORKLOG.md`.
- Remediere: `AutomationProperties.Name` și `AutomationProperties.HelpText` pentru opțiunea pictogramei sunt actualizate din textele limbii selectate, la fel ca textul vizibil.
- Verificări: publicare win-x64 fără erori; verificare statică a setării proprietăților localizate.
- Executabil de test: `bin/Release/installer-1.5.3-win-x64/OrizontSetup.exe`.

## 2026-09-05 — Corectarea tranziției dialogului de limbă

- Scop: remedierea închiderii neașteptate a instalatorului după apăsarea butonului `Continue`.
- Fișiere modificate: `packaging/installer/App.xaml.cs`, `WORKLOG.md`.
- Cauză identificată: modul implicit WPF `OnLastWindowClose` închidea aplicația între dialogul de limbă și fereastra principală.
- Remediere: `ShutdownMode.OnExplicitShutdown` pe durata dialogului, apoi revenire la `OnMainWindowClose` după afișarea instalatorului; excepțiile de pornire sunt jurnalizate în `%TEMP%\\OrizontSetup-startup.log`.
- Verificări: publicare win-x64 fără erori; test automat UI Automation — după `Continue`, procesul rămâne activ și titlul devine `Install Orizont RSS`.
- Executabil de test: `bin/Release/installer-1.5.3-win-x64/OrizontSetup.exe`.

## 2026-09-05 — Pregătirea publicării publice

- Scop: inițierea demersurilor pentru publicarea publică a Orizont RSS 1.5.3, fără publicare externă neautorizată.
- Fișiere adăugate: `PUBLICATION.md`, `docs/index.html`, `.github/workflows/ci.yml`, `.github/ISSUE_TEMPLATE/bug_report.yml`, `.github/ISSUE_TEMPLATE/feature_request.yml`.
- Fișiere actualizate: `README.md`, `docs/PROJECT-STATUS.md`, `docs/ROADMAP.md`, `WORKLOG.md`.
- Conținut: plan etapizat GitHub Releases, GitHub Pages, WinGet și Microsoft Store; pagină publică accesibilă cu linkuri demonstrative; CI Windows pentru build, smoke tests, localizare și ghiduri; formulare de feedback fără date sensibile.
- Verificări: fișierele publice sunt prezente; funcționalitatea aplicației nu a fost modificată. Executabilul stabil pentru testare rămâne [`bin/Release/final-1.5.3-win-x64/Orizont.exe`](bin/Release/final-1.5.3-win-x64/Orizont.exe).

## 2026-09-05 — Publicarea sursei în GitHub

- Scop: încărcarea sursei Orizont RSS în depozitul public furnizat de utilizator.
- Depozit: `https://github.com/grifnas/OrizontRSS.git`, ramura `main`.
- Commit inițial publicat: `64bc049` (`Prepare Orizont RSS 1.5.3 for public release`).
- Actualizare: linkurile din `PUBLICATION.md` și `docs/index.html` au fost fixate pe depozitul real `grifnas/OrizontRSS`.
- Stare: sursa este publicată în `main`, iar tagul `v1.5.3` este publicat; Release-ul cu arhivele binare și activarea Pages rămân de finalizat în interfața GitHub.

## 2026-09-05 — Asset Windows publicat în Release

- Scop: verificarea publicării arhivei Windows pentru utilizatorii finali.
- Release: `https://github.com/grifnas/OrizontRSS/releases/tag/v1.5.3`.
- Rezultat: `Orizont-RSS-1.5.3-win-x64.zip` apare ca asset oficial, cu 85.194.997 bytes; API-ul GitHub confirmă `draft=false`, `prerelease=false`, `asset_count=1`.
- Verificare download: URL-ul public al asset-ului a răspuns `HTTP 200` și a transferat 85.194.997 bytes.

## 2026-09-05 — Activarea GitHub Pages

- Scop: publicarea unei pagini accesibile de prezentare și descărcare pentru Orizont RSS.
- Configurație: ramura `main`, directorul `/docs`.
- URL public: `https://grifnas.github.io/OrizontRSS/`.
- Verificare: `HTTP 200`; titlu `Orizont RSS — cititor RSS accesibil`; limba HTML `ro`; linkul către `releases/latest` prezent.

## 2026-09-05 — Pagini GitHub Pages multilingve

- Scop: extinderea paginii publice pentru toate limbile interfeței.
- Fișiere adăugate: `docs/index.en.html`, `docs/index.es.html`, `docs/index.fr.html`, `docs/index.de.html`, `docs/index.pt.html`.
- Fișier actualizat: `docs/index.html`, cu selector accesibil de limbă și indicarea paginii curente.
- Conținut: aceleași informații despre versiune, funcții, accesibilitate, confidențialitate, contribuții și descărcare, traduse pentru engleză, spaniolă, franceză, germană și portugheză.
- Verificare locală: toate cele șase pagini conțin `lang`, titlu, navigare de limbă și linkul către Release-ul stabil; codul aplicației nu a fost modificat.

## 2026-09-05 — Distribuția Orizont RSS 1.5.3

- Scop: generarea distribuției 1.5.3 la cererea expresă a utilizatorului.
- Fișiere modificate: `CititorRSS.Jaws.csproj`, `CHANGELOG.md`, `RELEASE-NOTES-1.5.3.md`, `BUILDING.md`, toate ghidurile HTML, `tests/LocalizationSmoke/Program.cs`, `tools/verify-all.ps1`, `tools/verify-distribution.ps1`, `docs/PROJECT-STATUS.md`, `docs/ROADMAP.md`, `WORKLOG.md`.
- Verificări înainte de publicare: localizare 814/814 pentru en-US, es-ES, fr-FR, de-DE și pt-BR; ghiduri complete; CoreSmoke, LocalizationSmoke și eSpeakSmoke trecute; publish Release self-contained reușit.
- Verificarea distribuției: versiune fișier 1.5.3.0, versiune produs 1.5.3, 441 fișiere eSpeak și toate fișierele obligatorii prezente; fără PDB, date locale sau alte fișiere interzise.
- Arhive: `Orizont-RSS-1.5.3-win-x64.zip` — SHA-256 `7536070499680C2C2859C69C181BB8B6689EFA510E51C8E61E01DBD4EB48F6EB`; `Orizont-RSS-1.5.3-source.zip` — SHA-256 `F20BB0A12A38162847A6E0D0A13502EDBDC03EF3FD7EE25257A3A2375037FBA4`.

## 2026-09-05 — Confirmarea manuală a facilităților Orizont

- Scop: închiderea etapei de verificare după remedierea barei de stare a conversației AI.
- Fișiere modificate: `docs/PROJECT-STATUS.md`, `WORKLOG.md`.
- Rezultat: utilizatorul a verificat bara de stare și celelalte facilități Orizont și a confirmat că funcționează corect.
- Executabil de test folosit: `bin/Release/test-ai-status-v1-win-x64/Orizont.exe`.

## 2026-09-04 — Anunțarea barei de stare în conversația AI

- Scop: remedierea situației în care mesajele din bara de stare a răspunsului Gemini erau vizibile, dar nu erau anunțate de cititoarele de ecran.
- Fișiere modificate: `AiResponseWindow.xaml`, `AiResponseWindow.xaml.cs`, `docs/PROJECT-STATUS.md`, `WORKLOG.md`.
- Comportament: `SpeechStatus` este găzduit într-un StatusBar dedicat și actualizat prin `StatusAnnouncer`, inclusiv pentru stările vocale, erorile motorului vocal și maximizare/restaurare.
- Verificări: publish Release self-contained reușit; CoreSmoke, LocalizationSmoke și eSpeakSmoke trecute; localizare completă 814/814; ghidurile utilizatorului verificate.
- Executabil de test: `bin/Release/test-ai-status-v1-win-x64/Orizont.exe`.

## 2026-09-03 — Meniu contextual pentru conversația AI

- Scop: îmbunătățirea accesibilă a conversațiilor AI și a partajării, conform foii de parcurs.
- Fișiere modificate: `AiResponseWindow.xaml`, `AiResponseWindow.xaml.cs`, toate resursele `Resources/UiStrings*.resx`, `docs/PROJECT-STATUS.md`, `docs/ROADMAP.md`, `WORKLOG.md`.
- Comportament: Shift+F10 în răspunsul Gemini oferă grupuri pentru citire vocală, copiere și distribuire, plus comanda de focalizare pe întrebarea următoare; comenzile reutilizează acțiunile verificate ale ferestrei.
- Verificări: publish Release self-contained reușit; localizare completă 814/814 pentru en-US, es-ES, fr-FR, de-DE și pt-BR; CoreSmoke, LocalizationSmoke și eSpeakSmoke trecute.
- Executabil de test: `bin/Release/test-ai-context-v1-win-x64/Orizont.exe`.

## 2026-09-03 — Verificare de consolidare conform foii de parcurs

- Scop: verificarea automată a stării curente după etapa alertelor sonore, fără modificarea funcțiilor stabile.
- Fișiere modificate: `WORKLOG.md`.
- Verificări: publish Release self-contained reușit; ghidurile utilizatorului trecute pentru en, es, fr, de și pt; localizare 813/813 fără erori pentru toate cele cinci limbi suplimentare; CoreSmoke, LocalizationSmoke și eSpeakSmoke trecute; distribuția existentă 1.5.2 verificată cu 441 fișiere eSpeak și versiunile 1.5.2.0/1.5.2.
- Observație: verificarea manuală JAWS/NVDA rămâne necesară pentru confirmarea anunțurilor și alertelor sonore; nu s-a creat o distribuție nouă.
- Executabil de test: `bin/Release/test-roadmap-v1-win-x64/Orizont.exe`.

## 2026-09-03 — Control separat și limitare pentru alertele sonore

- Scop: consolidarea alertelor sonore aprobate, cu testare directă și fără repetare deranjantă la actualizări fără articole noi.
- Fișiere modificate: `AppSettings.cs`, `SettingsWindow.xaml`, `SettingsWindow.xaml.cs`, `SoundAlertService.cs`, `MainWindow.xaml.cs`, toate resursele `Resources/UiStrings*.resx`, `docs/PROJECT-STATUS.md`, `docs/ROADMAP.md`, `WORKLOG.md`.
- Comportament: controale separate pentru finalizare reușită, articole noi și erori; buton „Testează sunetul”; erorile au prioritate, iar succesul fără articole noi este limitat la o alertă la cinci minute. Setările sunt păstrate și la curățarea manuală.
- Verificări: publish Release self-contained reușit; localizare completă 813/813 pentru en-US, es-ES, fr-FR, de-DE și pt-BR; CoreSmoke, LocalizationSmoke și eSpeakSmoke trecute.
- Executabil de test: `bin/Release/test-alerts-v2-win-x64/Orizont.exe`.

## 2026-09-03 — Alerte sonore pentru actualizarea feedurilor

- Scop: feedback audio discret la finalizarea actualizării feedurilor, fără a întrerupe citirea vocală.
- Fișiere modificate: `AppSettings.cs`, `SettingsWindow.xaml`, `SettingsWindow.xaml.cs`, `SoundAlertService.cs`, `MainWindow.xaml.cs`, toate resursele `Resources/UiStrings*.resx`, `docs/PROJECT-STATUS.md`, `docs/ROADMAP.md`, `WORKLOG.md`.
- Comportament: sunetul Asterisk la actualizare reușită și Exclamation când există erori de feed; funcția poate fi dezactivată din Setări aplicație și este activată implicit pentru utilizatorii existenți.
- Verificări: publish Release self-contained reușit; localizare completă 808/808 pentru en-US, es-ES, fr-FR, de-DE și pt-BR; CoreSmoke trecut (16 verificări, 1.200 articole); LocalizationSmoke și eSpeakSmoke trecute.
- Executabil de test: `bin/Release/test-alerts-win-x64/Orizont.exe`.

## 2026-08-28 — Reguli de prevenire a regresiilor și citire vocală în Cititor Orizont

- Scop: restabilirea citirii vocale în fereastra separată „Cititor Orizont” și instituirea unui proces de lucru verificabil.
- Fișiere modificate: `ArticleReaderWindow.xaml`, `ArticleReaderWindow.xaml.cs`, `MainWindow.xaml.cs`, `README.md`, `docs/ROADMAP.md`, `AGENTS.md`.
- Schimbări funcționale: conectarea ferestrei Cititor Orizont la `SpeechService`; comenzi F9, Ctrl+Alt+V/P/S și Escape; opțiuni de citire în meniul contextual.
- Documentație: adăugarea foii de parcurs, a scurtăturilor și a regulilor obligatorii de prevenire a regresiilor.
- Verificări: compilare Release fără erori sau avertismente; CoreSmoke trecut (16 verificări, 1.200 articole); LocalizationSmoke trecut pentru en-US, es-ES, fr-FR, de-DE și pt-BR.
- Executabil de test: `bin/Release/net8.0-windows/Orizont.exe`.

## Regula jurnalului

Orice intervenție viitoare asupra proiectului trebuie adăugată aici după aplicarea modificării și verificarea rezultatului. Intrarea trebuie să includă data, scopul, fișierele atinse, efectul, testele și calea executabilului de test, dacă a fost construit.

## 2026-09-05 — Prezentare publică și instrucțiuni de pornire

- Scop: clarificarea paginii publice a proiectului pentru utilizatori noi, fără modificarea funcțiilor stabile ale aplicației.
- Fișiere modificate: `README.md`, `WORKLOG.md`.
- Schimbări: linkuri directe către pagina GitHub Pages multilingvă, Release-ul 1.5.3, codul-sursă și Issues; pași de instalare rapidă; secțiune dedicată accesibilității JAWS/NVDA; instrucțiuni mai clare pentru raportarea problemelor și trimitere către documentația de publicare.
- Verificări: verificare statică a linkurilor și a secțiunilor Markdown; nu s-a modificat codul aplicației și nu s-a creat o distribuție nouă.
- Executabil de test: `bin/Release/final-1.5.3-win-x64/Orizont.exe` (neschimbat; disponibil pentru retestare manuală).

## 2026-09-05 — Manifest WinGet pregătit pentru revizie

- Scop: pregătirea instalării prin Windows Package Manager folosind Release-ul stabil existent, fără trimitere încă în depozitul Microsoft.
- Fișiere adăugate: `packaging/winget/Grifnas.OrizontRSS/1.5.3/Grifnas.OrizontRSS.yaml`, `Grifnas.OrizontRSS.locale.ro-RO.yaml`, `Grifnas.OrizontRSS.locale.en-US.yaml`, `Grifnas.OrizontRSS.installer.yaml`; `docs/ROADMAP.md` actualizat.
- Comportament protejat: arhiva și executabilul publicate nu au fost modificate; nu s-a creat o distribuție nouă.
- Metadate: identificator propus `Grifnas.OrizontRSS`, instalare portabilă x64 din arhiva oficială Release, alias `orizont-rss`, hash SHA-256 verificat local.
- Verificări: structură multi-fișier și câmpuri YAML verificate static; URL-ul, versiunea și hash-ul corespund Release-ului 1.5.3; nu s-a executat instalarea WinGet pe un Windows curat.
- Executabil de test: `bin/Release/final-1.5.3-win-x64/Orizont.exe` (neschimbat; disponibil pentru retestare manuală).

## 2026-09-05 — Verificare automată completă după pregătirea publicării

- Scop: verificarea automată a stării actuale înainte de următoarea etapă publică.
- Fișiere modificate: doar `WORKLOG.md`.
- Verificări: build Release fără erori sau avertismente; CoreSmoke trecut (16 verificări, 1.200 articole); LocalizationSmoke trecut pentru en-US, es-ES, fr-FR, de-DE și pt-BR; eSpeakSmoke trecut (132 voci); localizare 814/814 fără lipsuri, intrări extra sau erori; ghiduri HTML trecute; distribuția dezarhivată verificată cu versiunea fișierului `1.5.3.0`, versiunea produsului `1.5.3` și 441 fișiere eSpeak NG.
- Observație: `verify-all.ps1` așteaptă directorul distribuției, nu arhiva ZIP; verificarea finală a fost rerulată cu `bin/Release/final-1.5.3-win-x64` și a trecut.
- Rezultat: nu au fost identificate regresii automate; nu s-a creat o distribuție nouă.
- Executabil de test: `bin/Release/final-1.5.3-win-x64/Orizont.exe`.

## 2026-09-05 — Test WinGet local

- Scop: verificarea instalării reale din manifestul local WinGet, pas cu pas, cu utilizatorul.
- Rezultat: validarea manifestului a trecut; instalarea a raportat succes; `winget list` afișează `Orizont RSS 1.5.3`; executabilul instalat a fost găsit în `%LOCALAPPDATA%\Microsoft\WinGet\Packages\Grifnas.OrizontRSS__DefaultSource\Orizont.exe` și a pornit normal.
- Observație: aliasul `orizont-rss.exe` a fost creat în `%LOCALAPPDATA%\Microsoft\WinGet\Links`, dar nu a fost recunoscut în sesiunea PowerShell curentă deoarece acel folder nu era disponibil în `PATH`. Acest lucru nu a împiedicat pornirea aplicației.
- Comportament protejat: nu au fost atinse feedurile, articolele sau setările existente; nu s-a creat o distribuție nouă și nu s-a trimis manifestul în depozitul Microsoft.
- Executabil de test: copia instalată prin WinGet; executabilul local de referință rămâne `bin/Release/final-1.5.3-win-x64/Orizont.exe`.

## 2026-09-05 — Dezinstalare WinGet verificată

- Scop: confirmarea curățării instalării locale WinGet după testul de pornire.
- Rezultat: `winget uninstall --id Grifnas.OrizontRSS -e` a dezinstalat cu succes copia instalată prin manifest.
- Comportament protejat: testul nu a modificat feedurile, articolele sau setările aplicației și nu a afectat Release-ul public.
- Concluzie: ciclul local WinGet validare → instalare → pornire → dezinstalare este închis cu succes.
- Executabil de test: nu mai există copia WinGet instalată; executabilul local de referință rămâne `bin/Release/final-1.5.3-win-x64/Orizont.exe`.

## 2026-09-05 — Decizie: amânarea trimiterii WinGet

- Decizie: trimiterea manifestului în `microsoft/winget-pkgs` se amână până la pregătirea unui instalator Windows accesibil.
- Motiv: testul WinGet portabil a confirmat instalarea și pornirea, dar nu a creat o intrare evidentă în meniul Start, iar verificarea în regim non-administrator nu este încă efectuată.
- Ordine stabilită: instalator accesibil cu scurtătură și navigare din tastatură → test administrator/non-administrator → Pull Request WinGet.
- Comportament protejat: manifestul existent, Release-ul 1.5.3 și funcțiile aplicației rămân neschimbate; nu s-a creat o distribuție nouă.

## 2026-09-05 — Primul instalator Windows accesibil

- Scop: crearea unui instalator autonom, per utilizator, care descarcă Release-ul oficial, verifică hash-ul și creează scurtături în meniul Start.
- Fișiere adăugate: `packaging/installer/OrizontSetup.csproj`, `App.xaml`, `App.xaml.cs`, `MainWindow.xaml`, `MainWindow.xaml.cs`; `docs/PROJECT-STATUS.md` actualizat.
- Comportament: interfață WPF cu controale etichetate pentru cititoare de ecran; instalare în `%LOCALAPPDATA%\Programs\Orizont RSS`; păstrarea datelor utilizatorului; scurtături pentru pornire și dezinstalare; verificare SHA-256 a arhivei înainte de extragere.
- Verificări: compilare fără erori sau avertismente; publicare autonomă win-x64 reușită; executabilul `OrizontSetup.exe` are versiunea de fișier `1.5.3.0`, versiunea produsului `1.5.3`, 68,28 MB și pornește fără închidere imediată. Publicarea a emis avertismente de conectare la NuGet, fără a bloca rezultatul; testarea manuală cu JAWS/NVDA rămâne necesară.
- Comportament protejat: nu s-a modificat codul aplicației; nu s-au atins feeduri, articole sau setări; distribuția publică 1.5.3 existentă nu a fost înlocuită.
- Executabil de test: `bin/Release/installer-1.5.3-win-x64/OrizontSetup.exe`.

## 2026-09-05 — Închiderea instalatorului după pornirea aplicației

- Scop: corectarea comportamentului observat la testul manual: aplicația pornea, dar fereastra instalatorului rămânea deschisă.
- Fișier modificat: `packaging/installer/MainWindow.xaml.cs`.
- Schimbare: butonul „Pornește Orizont RSS” lansează aplicația instalată și închide imediat fereastra instalatorului.
- Verificări: recompilare și publicare autonomă win-x64 reușite; aplicația principală nu a fost modificată.
- Executabil de test: `bin/Release/installer-1.5.3-win-x64/OrizontSetup.exe`.

## 2026-09-05 — Curățare completă la dezinstalarea instalatorului

- Scop: eliminarea folderului gol rămas după dezinstalarea observată în testul manual.
- Fișier modificat: `packaging/installer/MainWindow.xaml.cs`.
- Schimbare: procesul de ștergere amânată rulează din folderul temporar, nu din folderul pe care îl elimină, pentru a permite ștergerea completă a directorului instalării.
- Verificări: publicare autonomă win-x64 reușită; problema a fost izolată ca limitare de director de lucru, fără atingerea datelor utilizatorului.
- Executabil de test: `bin/Release/installer-1.5.3-win-x64/OrizontSetup.exe`.

## 2026-09-05 — Retestare instalare și dezinstalare completă

- Scop: verificarea manuală a instalatorului corectat după observația privind folderul gol rămas.
- Rezultat: instalarea și pornirea aplicației au reușit; scurtătura din meniul Start a pornit aplicația; dezinstalarea confirmată a eliminat complet folderul `%LOCALAPPDATA%\Programs\Orizont RSS`, executabilul, copia instalatorului și ambele scurtături.
- Comportament protejat: nu au fost modificate feedurile, articolele sau setările utilizatorului; nu rulează procese Orizont după dezinstalare.
- Concluzie: ciclul instalator accesibil → instalare → pornire → scurtătură Start → dezinstalare completă este trecut manual.
- Executabil de test: `bin/Release/installer-1.5.3-win-x64/OrizontSetup.exe`.

## 2026-09-05 — Limbă, pictogramă desktop și bară de stare în instalator

- Scop: îmbunătățirea experienței de instalare pentru utilizatori nevăzători.
- Fișiere adăugate/modificate: `packaging/installer/LanguageWindow.xaml`, `LanguageWindow.xaml.cs`, `InstallerLanguage.cs`, `App.xaml.cs`, `MainWindow.xaml`, `MainWindow.xaml.cs`; `docs/PROJECT-STATUS.md` actualizat.
- Schimbări: dialog inițial de limbă cu preselectarea limbii Windows și șase opțiuni; interfața principală și mesajele de progres localizate în română, engleză, spaniolă, franceză, germană și portugheză; opțiune implicit activată pentru pictogramă pe desktop; bara de stare este un `StatusBar` cu regiune live `Assertive`, nume de automatizare actualizat și procente de descărcare anunțate etapizat.
- Verificări: build fără erori; publicare autonomă win-x64 reușită; executabilul are versiunea `1.5.3.0`/`1.5.3`; verificare statică pentru dialog, cele șase limbi, pictogramă și regiune live; avertismentele de restaurare sunt numai de conectare la NuGet și nu blochează publicarea. Testarea manuală JAWS/NVDA a acestor funcții noi rămâne necesară.
- Comportament protejat: instalarea, pornirea, scurtăturile existente și dezinstalarea completă rămân disponibile; nu sunt atinse feedurile, articolele sau setările.
- Executabil de test: `bin/Release/installer-1.5.3-win-x64/OrizontSetup.exe`.

## 2026-09-01 — Perioade scurte de păstrare

- Scop: adăugarea perioadelor de 1, 3, 7 și 14 zile pentru curățarea automată a articolelor obișnuite.
- Fișiere modificate: `SettingsWindow.xaml`, `MainWindow.xaml.cs`, `WORKLOG.md`.
- Comportament protejat: valoarea implicită rămâne 90 de zile; Favoritele și articolele „Mai târziu” rămân protejate; regula separată de 90 de zile pentru feedurile fără articole nu se schimbă.
- Verificări: compilare Release fără erori sau avertismente; CoreSmoke trecut (16 verificări, 1.200 articole); LocalizationSmoke trecut pentru en-US, es-ES, fr-FR, de-DE și pt-BR.
- Executabil de test: `bin/Release/net8.0-windows/Orizont.exe`.

## 2026-09-01 — Marcarea tuturor articolelor afișate ca citite

- Scop: buton accesibil în lista de articole și comandă contextuală pentru marcarea tuturor articolelor vizibile ca citite.
- Fișiere modificate: `MainWindow.xaml`, `MainWindow.xaml.cs`, `Resources/UiStrings.resx`, `Resources/UiStrings.en-US.resx`, `Resources/UiStrings.es-ES.resx`, `Resources/UiStrings.fr-FR.resx`, `Resources/UiStrings.de-DE.resx`, `Resources/UiStrings.pt-BR.resx`, `WORKLOG.md`.
- Comportament: se aplică numai articolelor afișate după filtrele curente, cere confirmare, salvează imediat și anunță numărul modificat; articolele ascunse nu sunt afectate.
- Verificări: compilare Release fără erori sau avertismente; localizare 800/800 pentru toate cele cinci limbi suplimentare; CoreSmoke și LocalizationSmoke trecute.
- Executabil de test: `bin/Release/net8.0-windows/Orizont.exe`.

## 2026-09-01 — Eliminarea redundanței din meniul contextual

- Scop: păstrarea unei singure comenzi pentru marcarea tuturor articolelor afișate.
- Fișiere modificate: `MainWindow.xaml`, `WORKLOG.md`.
- Comportament: butonul rămâne pentru toate articolele afișate; meniul contextual păstrează doar operațiile asupra articolelor selectate, inclusiv marcarea ca citite și ștergerea cu `Delete`.
- Verificări: compilare Release fără erori sau avertismente; CoreSmoke trecut (16 verificări, 1.200 articole); LocalizationSmoke trecut pentru en-US, es-ES, fr-FR, de-DE și pt-BR.
- Executabil de test: `bin/Release/net8.0-windows/Orizont.exe`.

## 2026-09-01 — Partajare îmbunătățită pentru conversațiile AI

- Scop: extinderea partajării răspunsurilor Gemini fără Telegram.
- Fișiere modificate: `AiResponseWindow.xaml`, `AiResponseWindow.xaml.cs`, toate resursele `Resources/UiStrings*.resx`, `WORKLOG.md`.
- Funcții: buton pentru copierea conversației cu articolul și sursa; buton pentru distribuirea conversației prin WhatsApp; fallback prin clipboard când conversația depășește limita URL.
- Verificări: compilare Release fără erori sau avertismente; localizare 805/805 pentru toate cele cinci limbi suplimentare; CoreSmoke și LocalizationSmoke trecute.
- Executabil de test: `bin/Release/net8.0-windows/Orizont.exe`.

## 2026-09-01 — Terminologie uniformă pentru partajare

- Scop: eliminarea neuniformității dintre „Trimite conversația” și „Distribuie prin WhatsApp”.
- Fișiere modificate: `AiResponseWindow.xaml`, `AiResponseWindow.xaml.cs`, toate resursele `Resources/UiStrings*.resx`, `WORKLOG.md`.
- Comportament: toate acțiunile de partajare a conversației folosesc „Distribuie”; „Trimite” rămâne pentru întrebările trimise către Gemini.
- Verificări: compilare Release fără erori sau avertismente; localizare 806/806 pentru toate cele cinci limbi suplimentare; CoreSmoke și LocalizationSmoke trecute.
- Executabil de test: `bin/Release/net8.0-windows/Orizont.exe`.

## 2026-08-28 — Verificare finală și distribuție 1.5.2

- Verificare completă: build, CoreSmoke, LocalizationSmoke, eSpeakSmoke, localizare completă, ghiduri și verificarea distribuției au trecut.
- Localizare: 797 resurse traduse pentru fiecare dintre cele cinci limbi suplimentare; nicio cheie lipsă sau eroare.
- Distribuții generate la cererea expresă: `Orizont-RSS-1.5.2-Windows-x64.zip` și `Orizont-RSS-1.5.2-Source.zip`.
- SHA-256 Windows x64: `AC7B61D3555D0F3520D2A76F2C5F65C5F31E3162F39F8F13EA4C1B83B54E2FF9`.
- SHA-256 sursă: `A38E4BE48291DAE4E24CC9C75D5693D04A5CE86F60C95F955DC6B44D70B596BB`.

## 2026-08-28 — Documentarea stării proiectului și a regulilor de lucru

- Scop: consemnarea stării actuale, a etapelor închise și a planului de continuare după experimentul Android.
- Fișiere modificate: `docs/PROJECT-STATUS.md`, `AGENTS.md`, `WORKLOG.md`.
- Documentație: `PROJECT-STATUS.md` separă realizatul, lucrul activ, pașii propuși și ideile neautorizate; `AGENTS.md` precizează separarea proiectului Windows de prototipuri și interzice ajustările speculative fără test reproductibil.
- Verificări: citirea documentației existente și verificarea conținutului documentelor noi; nu s-a modificat codul și nu s-a creat distribuție.
- Executabil de test: nu s-a construit în această intervenție.
## 2026-09-09 — Pregătirea trimiterii manifestului WinGet

- Scop: trimiterea setului multi-fișier `Grifnas.OrizontRSS` 1.5.3 către depozitul comunitar oficial `microsoft/winget-pkgs`.
- Verificări: nu există un PR deschis pentru identificatorul și versiunea pachetului; validarea locală WinGet a trecut; URL-ul și hash-ul arhivei publice corespund.
- Rezultat intermediar: WinGet `1.29.290` nu include comanda `submit`; deși fork-ul `grifnas/winget-pkgs` există și are drepturi de administrator pentru utilizator, integrarea GitHub a refuzat operațiile de scriere cu HTTP 403. Browserul de lucru cere autentificare manuală înainte de fork și încărcarea celor patru fișiere YAML.
- Următorul pas: după autentificarea manuală în GitHub, creare fork, încărcare exclusivă în `manifests/g/Grifnas/OrizontRSS/1.5.3/` și deschidere PR către `master`.
- Actualizare: fork-ul `grifnas/winget-pkgs` a fost creat de utilizator și este vizibil prin API; integrarea rămâne read-only și nu poate încărca fișierele chiar și în fork. Autentificarea într-un browser extern nu este partajată cu integrarea Codex.
- Actualizare: prin credential helper-ul Git local au fost create și împinse cele patru fișiere în ramura `submission/orizont-rss-1.5.3`; validarea copiei din ramură a trecut. Deschiderea PR-ului prin API rămâne blocată cu HTTP 403, astfel încât PR-ul trebuie creat din interfața GitHub.
- Rezultat final al etapei: PR-ul oficial `microsoft/winget-pkgs#431971` a fost creat și verificat prin API, cu titlul `Add Grifnas Orizont RSS 1.5.3`, 1 commit și 4 fișiere modificate. Botul Microsoft a aplicat etichetele `New-Package` și `Needs-CLA`; validările sunt încă în așteptare.
- Actualizare: autorul a răspuns în PR cu `@microsoft-github-policy-service agree`; eticheta `Needs-CLA` a fost eliminată. PR-ul rămâne deschis, cu `New-Package`, iar statusul tehnic este încă `pending`.

## 2026-09-09 — Checkpoint local înainte de NewsBlur

- Scop: păstrarea unei copii locale de revenire înaintea implementării integrării NewsBlur, cu risc minim pentru publicarea existentă.
- Fișiere și artefacte locale: `bin/Release/checkpoint-pre-NewsBlur-1.5.4/` conține portabilul reconstruit din sursa curentă, arhiva sursă Git și `OrizontSetup-1.5.3-rollback.exe`.
- Decizie de siguranță: nu s-au modificat metadatele versiunii, Release-ul GitHub, manifestele WinGet sau URL-ul instalatorului. Instalatorul rămâne 1.5.3 deoarece bootstrapperul descarcă intenționat Release-ul public 1.5.3.
- Verificări: publicarea autonomă win-x64 a reușit; distribuția portabilă locală trece `verify-distribution.ps1`; limbile en-US, es-ES, fr-FR, de-DE, pt-BR, hu-HU și it-IT sunt prezente; testele CoreSmoke, LocalizationSmoke și eSpeakSmoke au trecut în verificarea automată.
- Notă de verificare: vechiul folder `final-1.5.3-win-x64` a fost respins de `verify-all.ps1` deoarece îi lipsesc hu-HU și it-IT; checkpoint-ul reconstruit este cel verificat și nu folosește acel folder vechi.
- Rezultat: checkpoint local nepublic, pregătit pentru revenire; versiunea reală 1.5.4 se va construi numai după NewsBlur și actualizarea controlată a tuturor metadatelor.
- Executabil de test/rollback: `bin/Release/checkpoint-pre-NewsBlur-1.5.4/OrizontSetup-1.5.3-rollback.exe`.

## 2026-09-09 — Prima etapă de autentificare NewsBlur

- Scop: adăugarea unei ferestre accesibile pentru autentificarea și crearea contului NewsBlur, fără a afecta fluxul RSS local.
- Fișiere adăugate: `NewsBlurConnection.cs`, `NewsBlurAuthWindow.xaml`, `NewsBlurAuthWindow.xaml.cs`; fișiere actualizate: `AppSettings.cs`, `BackupPolicy.cs`, `MainWindow.xaml`, `MainWindow.xaml.cs`, resursele `Resources/UiStrings*.resx`, `docs/PROJECT-STATUS.md`, `docs/ROADMAP.md`.
- Funcții: autentificare cu utilizator și parolă, creare cont cu e-mail, deconectare, deschiderea site-ului NewsBlur în browser; parola nu este salvată, iar sesiunea este protejată cu DPAPI pentru contul Windows curent.
- OAuth: panou explicativ și legătură către documentația oficială; Google, Facebook și alți furnizori nu sunt activați până la primirea unui client ID și secret aprobat de NewsBlur.
- Verificări: build Release reușit; CoreSmoke, LocalizationSmoke, eSpeakSmoke și `verify-localization.ps1` trecute; publicare autonomă locală și `verify-distribution.ps1` trecute. Avertismentul NU1900 provine de la indisponibilitatea temporară a indexului NuGet și nu a blocat buildul.
- Comportament protejat: fluxul RSS local, cheile AI, feedurile, articolele și backupurile existente rămân neschimbate; nu s-a creat o distribuție publică și nu s-a modificat WinGet.
- Executabil de test: `bin/Release/test-newsblur-auth-v1-win-x64/Orizont.exe`.

## 2026-09-09 — Verificarea sesiunii NewsBlur și numărul de feeduri

- Scop: eliminarea ambiguității după autentificare, deoarece sincronizarea abonamentelor nu este încă implementată.
- Fișiere modificate: `NewsBlurConnection.cs`, `NewsBlurAuthWindow.xaml`, `NewsBlurAuthWindow.xaml.cs`, resursele `Resources/UiStrings*.resx`.
- Funcții: după autentificare se verifică endpointul `/reader/feeds`; fereastra raportează dacă sesiunea este validă și câte feeduri a returnat NewsBlur. Pentru sesiunile existente există butonul „Verifică sesiunea NewsBlur”.
- Verificări: build Release, CoreSmoke, LocalizationSmoke, publicare autonomă și `verify-distribution.ps1` trecute; avertismentul NU1900 nu a blocat buildul.
- Comportament protejat: nu se descarcă încă feedurile în lista locală și nu se modifică articolele până la etapa separată de sincronizare.
- Executabil de test: `bin/Release/test-newsblur-auth-v1-win-x64/Orizont.exe`.

## 2026-09-09 — Mesaje detaliate la autentificarea NewsBlur

- Scop: corectarea feedbackului când NewsBlur returnează erori de autentificare.
- Fișier modificat: `NewsBlurConnection.cs`.
- Corecție: răspunsurile API cu `errors` ca obiect JSON sunt acum interpretate și afișate cu numele câmpului și mesajul serverului, nu doar ca eroare generică.
- Verificări: build Release, CoreSmoke, LocalizationSmoke, publicare autonomă și `verify-distribution.ps1` trecute; avertismentul NU1900 este numai de la indexul NuGet indisponibil.
- Executabil de test: `bin/Release/test-newsblur-auth-v1-win-x64/Orizont.exe`.

## 2026-09-09 — Buton accesibil pentru verificarea sesiunii NewsBlur

- Scop: butonul de verificare nu mai trebuie ascuns din navigarea JAWS atunci când nu există încă o sesiune.
- Fișier modificat: `NewsBlurAuthWindow.xaml.cs`.
- Comportament: butonul „Verifică sesiunea NewsBlur” este activ permanent și anunță explicit lipsa sesiunii; după autentificare, sesiunea este salvată imediat, astfel încât să nu fie pierdută dacă verificarea secundară a numărului de feeduri nu răspunde.
- Verificări: build Release, CoreSmoke, LocalizationSmoke, publicare autonomă și `verify-distribution.ps1` trecute; avertismentul NU1900 nu a blocat buildul.
- Executabil de test: `bin/Release/test-newsblur-auth-v1-win-x64/Orizont.exe`.

## 2026-09-09 — Feedback vocal și clarificarea datelor NewsBlur

- Scop: investigarea raportului că autentificarea și verificarea sesiunii nu oferă niciun feedback perceptibil.
- Fișiere modificate: `NewsBlurAuthWindow.xaml`, `NewsBlurAuthWindow.xaml.cs`.
- Corecții: mesajele de așteptare, succes, eroare și verificare sunt anunțate prin `StatusAnnouncer` și bare de stare live; butonul rămâne navigabil; câmpul de autentificare precizează că API-ul cere numele de utilizator, nu adresa de e-mail.
- Verificări: build Release, CoreSmoke, LocalizationSmoke, publicare autonomă și `verify-distribution.ps1` trecute; avertismentul NU1900 nu a blocat buildul.
- Executabil de test: `bin/Release/test-newsblur-auth-v1-win-x64/Orizont.exe`.

## 2026-09-09 — Antet HTTP explicit pentru NewsBlur

- Scop: reducerea riscului ca serverul NewsBlur să trateze cererile aplicației ca trafic neidentificat.
- Fișier modificat: `NewsBlurConnection.cs`.
- Corecție: clientul HTTP trimite acum un User-Agent Orizont RSS și solicită răspuns JSON; nu se schimbă parolele, cookie-urile sau datele locale.
- Verificări: build Release, CoreSmoke, LocalizationSmoke, publicare autonomă și `verify-distribution.ps1` trecute; o rulare paralelă inițială a fost repetată separat după o coliziune temporară de fișiere de resurse.
- Executabil de test: `bin/Release/test-newsblur-auth-v1-win-x64/Orizont.exe`.

## 2026-09-09 — Gruparea meniului principal Feeduri

- Scop: reducerea aglomerării meniului `Feeduri` fără schimbarea comenzilor sau a scurtăturilor.
- Fișiere modificate: `MainWindow.xaml`, resursele `Resources/UiStrings*.resx`.
- Organizare: `Adaugă și descoperă`, `Feeduri demonstrative`, `Actualizare`, `Organizare`, `Import, export și copii de siguranță` și `Servicii externe`.
- Verificări: `verify-localization.ps1 -RequireComplete`, build Release, CoreSmoke, publicare autonomă și `verify-distribution.ps1` trecute; avertismentul NU1900 nu a blocat buildul.
- Comportament protejat: comenzile existente, scurtăturile, meniurile contextuale și fluxul local NewsBlur nu au fost schimbate.
- Executabil de test: `bin/Release/test-newsblur-menu-v1-win-x64/Orizont.exe`.

## 2026-09-09 — Comenzi de actualizare permanent navigabile

- Scop: comenzile „Oprește actualizarea în curs” și „Reîncearcă feedurile cu eroare” erau dezactivate în starea obișnuită și puteau fi omise de JAWS.
- Fișiere modificate: `MainWindow.xaml`, `MainWindow.xaml.cs`.
- Corecție: cele două comenzi rămân permanent disponibile în submeniul `Actualizare`; când nu există o acțiune aplicabilă, handlerul anunță situația fără să modifice datele.
- Verificări: build Release, CoreSmoke, `verify-localization.ps1 -RequireComplete`, publicare autonomă și `verify-distribution.ps1` trecute; avertismentul NU1900 nu a blocat buildul.
- Executabil de test: `bin/Release/test-newsblur-menu-v2-win-x64/Orizont.exe`.

## 2026-09-09 — Sincronizare sigură a abonamentelor NewsBlur

- Scop: preluarea abonamentelor și folderelor NewsBlur în regim controlat, fără ștergeri locale și fără import de articole sau stări.
- Fișiere modificate: `NewsBlurConnection.cs`, `MainWindow.xaml`, `MainWindow.xaml.cs`, resursele `Resources/UiStrings*.resx`, `docs/PROJECT-STATUS.md` și `docs/ROADMAP.md`.
- Funcții: export OPML oficial NewsBlur, parser recursiv pentru foldere, eliminare duplicate după adresă, rezumat accesibil și confirmare înainte de modificare; feedurile locale absente din NewsBlur sunt păstrate, iar feedurile existente își pot actualiza numele și folderul.
- Localizare: toate cele șapte fișiere de cultură au acum 911 chei, fără chei lipsă, valori goale, erori de format sau termeni protejați încălcați.
- Verificări: build Release reușit; CoreSmoke trecut cu 26 verificări; verificarea localizării cu `-RequireComplete` trece pentru en-US, es-ES, fr-FR, de-DE, pt-BR, hu-HU și it-IT. Avertismentul NU1900 provine de la indisponibilitatea indexului NuGet și nu blochează buildul.
- Decizie de siguranță: nu s-au modificat versiunea publică, Release-ul GitHub, manifestele WinGet sau GitHub Pages.
- Executabil de test: `bin/Release/test-newsblur-sync-v1-win-x64/Orizont.exe`.

## 2026-09-09 — Prima etapă de sincronizare bidirecțională NewsBlur

- Scop: sincronizarea controlată a stărilor articolelor existente între Orizont RSS și NewsBlur.
- Fișiere modificate: `Models.cs`, `FeedStore.cs`, `NewsBlurConnection.cs`, `MainWindow.xaml`, `MainWindow.xaml.cs`, resursele `Resources/UiStrings*.resx`, `docs/PROJECT-STATUS.md` și `docs/ROADMAP.md`.
- Funcții: se rețin identificatorul feedului NewsBlur, `story_hash` și ultima stare confirmată; articolele sunt asociate prin hash, adresă, identificator sau titlu și dată. Rularea inițială creează baza fără suprascrieri, iar rulările următoare pot prelua sau trimite citit/necitit, favorite și etichete.
- Protecții: conflictele nu sunt suprascrise automat; `Mai târziu`, ștergerile, importul de articole noi și sincronizarea automată în fundal rămân în afara etapei. Cererile sunt grupate și distanțate pentru a respecta recomandările API NewsBlur.
- Localizare: toate cele șapte fișiere de cultură au acum 923 chei, fără chei lipsă sau în plus.
- Verificări: build Release reușit; CoreSmoke trecut cu 26 verificări; publicare autonomă win-x64 și `verify-distribution.ps1` trecute. Avertismentul NU1900 provine de la indisponibilitatea indexului NuGet și nu blochează buildul.
- Decizie de siguranță: nu s-au modificat versiunea publică, Release-ul GitHub, manifestele WinGet sau GitHub Pages.
- Executabil de test: `bin/Release/test-newsblur-bidirectional-v1-win-x64/Orizont.exe`.

## 2026-09-09 — Corecție pentru baza locală a sincronizării NewsBlur

- Scop: împiedicarea interpretării unei diferențe existente la prima asociere drept modificare locală nouă la rularea următoare.
- Corecție: fiecare articol păstrează separat ultima stare locală și ultima stare remote confirmată; prima rulare nu suprascrie și nu trimite diferențele existente.
- Verificări: build Release, CoreSmoke, publicare autonomă win-x64, `verify-distribution.ps1` și `git diff --check` trecute. Avertismentul NU1900 provine de la indisponibilitatea indexului NuGet.
- Executabil de test: `bin/Release/test-newsblur-bidirectional-v2-win-x64/Orizont.exe`.

## 2026-09-09 — Sincronizare controlată a feedurilor, folderelor și articolelor lipsă NewsBlur

- Scop: apropierea sincronizării NewsBlur de obiectivul utilizatorului de a accesa aceeași colecție de pe mai multe calculatoare.
- Fișiere modificate: `NewsBlurConnection.cs`, `MainWindow.xaml`, `MainWindow.xaml.cs`, `docs/PROJECT-STATUS.md` și `docs/ROADMAP.md`.
- Funcții: comandă separată pentru feeduri și foldere; feedurile locale care nu există remote sunt trimise după confirmare, feedurile remote noi sunt importate local, iar numele/folderul remote au prioritate la diferențe. Nu se fac ștergeri automate.
- Articole: endpointul NewsBlur este solicitat cu textul disponibil, iar sincronizarea stărilor importă articolele lipsă cu titlu, conținut, adresă, dată, citit/necitit, favorite și etichete. Articolele importate sunt păstrate la actualizările RSS ulterioare.
- Limitări documentate: „Mai târziu”, notițele AI, folderele goale, ștergerile sincronizate, sincronizarea automată în fundal și rezolvarea avansată a conflictelor rămân locale sau neimplementate.
- Sursă tehnică: documentația oficială NewsBlur — <https://www.newsblur.com/api>.
- Decizie de siguranță: nu s-au modificat versiunea publică, Release-ul GitHub, manifestele WinGet sau GitHub Pages; distribuția publică nu este creată.

## 2026-09-09 — Direcție aprobată pentru extinderea sincronizării NewsBlur

- Decizie: următoarele funcții se implementează etapizat, nu implicit toate odată: Saved Stories/stele către Favorite sau „Mai târziu”, etichete bidirecționale, redenumire și mutare feeduri/foldere, vizualizări speciale, text complet la cerere, stări agregate și sincronizare automată.
- Reguli: se păstrează confirmarea înainte de modificări remote, ștergerea rămâne dezactivată implicit, conflictele trebuie documentate și rezolvate explicit, iar fiecare intervenție se verifică și se notează în `WORKLOG.md`.
- Date excluse: parolele, cheile API, notițele AI și setările vocale rămân locale.
- Documentație actualizată: `docs/ROADMAP.md` și `docs/PROJECT-STATUS.md`.
- Nu s-a modificat codul și nu s-a creat o distribuție nouă.

## 2026-09-09 — Sesiunea A: Saved Stories și etichete NewsBlur

- Scop: sincronizarea configurabilă a articolelor salvate și a etichetelor între NewsBlur și Orizont RSS.
- Fișiere modificate: `AppSettings.cs`, `BackupPolicy.cs`, `Models.cs`, `SettingsWindow.xaml`, `SettingsWindow.xaml.cs`, `MainWindow.xaml.cs`, resursele `Resources/UiStrings*.resx`, `docs/PROJECT-STATUS.md` și `docs/ROADMAP.md`.
- Funcții: în Setări aplicație → Sincronizare NewsBlur se poate alege maparea stelelor NewsBlur către `Favorite`, `De citit mai târziu` sau ambele. Baza locală reține starea mapată, astfel încât modificările ulterioare și etichetele să poată fi trimise sau preluate fără a interpreta greșit prima rulare.
- Protecții: alegerea se aplică numai la sincronizarea explicită, nu șterge articole și nu modifică parole, chei API, notițe AI sau setări vocale. Backupul păstrează preferința fără date de autentificare.
- Verificări: build Release, CoreSmoke (26 verificări), `verify-distribution.ps1` și `git diff --check` trecute; avertismentul NU1900 provine de la indexul NuGet indisponibil și nu blochează buildul.
- Decizie de siguranță: nu s-au modificat versiunea publică, Release-ul GitHub, manifestele WinGet sau GitHub Pages; nu s-a creat o distribuție publică.
- Executabil local de test: `bin/Release/test-newsblur-saved-tags-v1-files-win-x64/Orizont.exe`.

## 2026-09-09 — Sesiunea B: feeduri/foldere, vizualizări și stări agregate NewsBlur

- Scop: continuarea fluxului aprobat cu metadate de feed, vizualizări virtuale, text complet și operații agregate.
- Fișiere modificate: `Models.cs`, `FeedStore.cs`, `NewsBlurConnection.cs`, `MainWindow.xaml`, `MainWindow.xaml.cs`, `docs/PROJECT-STATUS.md` și `docs/ROADMAP.md`.
- Funcții: redenumirea și mutarea feedurilor pot fi trimise către NewsBlur când numai copia locală s-a schimbat; modificările remote sunt preluate local; modificările concurente sunt păstrate neschimbate. Au fost adăugate vizualizările Saved, Unread și All NewsBlur, comanda de marcare ca citit a folderului selectat și preluarea textului complet NewsBlur la cerere, cu fallback RSS.
- Protecții: nu se șterge nimic; comenzile remote cer confirmare; articolele importate și stările lor sunt păstrate; sincronizarea automată în fundal nu a fost activată.
- Localizare: fișierele resursă verificate anterior au fost restaurate după o generare automată care producea duplicate; mesajele noi folosesc temporar fallbackul sursă și vor fi traduse controlat înaintea unei distribuții.
- Verificări: build Release, CoreSmoke (26 verificări), `verify-distribution.ps1` și `git diff --check` trecute; singurul avertisment este NU1900 pentru indexul NuGet indisponibil.
- Decizie de siguranță: nu s-au modificat versiunea publică, Release-ul GitHub, manifestele WinGet sau GitHub Pages; nu s-a creat distribuție publică.
- Executabil local de test: `bin/Release/test-newsblur-phase2-v1-files-win-x64/Orizont.exe`.

## 2026-09-09 — Sesiunea C: sincronizare automată prudentă NewsBlur

- Scop: sincronizarea automată în fundal a articolelor și stărilor, cu control explicit al utilizatorului.
- Fișiere modificate: `AppSettings.cs`, `BackupPolicy.cs`, `SettingsWindow.xaml`, `SettingsWindow.xaml.cs`, `MainWindow.xaml.cs`, `docs/PROJECT-STATUS.md` și `docs/ROADMAP.md`.
- Funcții: în Setări aplicație → Sincronizare NewsBlur se poate activa sincronizarea automată și alege intervalul de 15, 30, 60 sau 180 de minute. Timerul pornește numai după încărcarea aplicației și existența unei sesiuni NewsBlur protejate, se oprește la închiderea ferestrei și nu permite rulări simultane.
- Protecții: sincronizarea automată apelează numai sincronizarea bidirecțională a articolelor și stărilor; feedurile și folderele nu sunt modificate automat, nu se fac ștergeri și setarea rămâne dezactivată implicit. Erorile sunt anunțate în bara de stare fără a închide aplicația.
- Localizare: mesajele noi folosesc cheia de traducere cu fallback sursă; completarea controlată a resurselor pentru toate limbile rămâne criteriu înaintea unei distribuții.
- Verificări: build Release reușit; CoreSmoke trecut cu 26 verificări; avertismentul NU1900 provine de la indisponibilitatea indexului NuGet și nu blochează buildul. Verificarea manuală cu JAWS/NVDA a timerului rămâne necesară deoarece sincronizarea în fundal depinde de sesiunea NewsBlur a utilizatorului.
- Decizie de siguranță: nu s-au modificat versiunea publică, Release-ul GitHub, manifestele WinGet sau GitHub Pages; nu s-a creat distribuție publică.
- Executabil local de test: `bin/Release/test-newsblur-autosync-v1-files-win-x64/Orizont.exe`.

## 2026-09-12 — Sincronizarea controlată a dezabonărilor NewsBlur

- Scop: continuarea sincronizării între calculatoare fără a transforma ștergerile locale în modificări remote neașteptate.
- Fișiere modificate: `Models.cs`, `AppSettings.cs`, `BackupPolicy.cs`, `NewsBlurConnection.cs`, `MainWindow.xaml.cs`, `tests/CoreSmoke/Program.cs`, `docs/PROJECT-STATUS.md`, `docs/ROADMAP.md` și `WORKLOG.md`.
- Funcții: ștergerea locală a unui feed asociat NewsBlur salvează o cerere de dezabonare persistentă; comanda explicită de sincronizare afișează numărul cererilor și cere confirmare înainte de apelarea endpointului NewsBlur `/reader/delete_feed`. Dacă un feed asociat lipsește din NewsBlur, utilizatorul poate alege între ștergerea copiei locale și articolelor ei, reabonare sau anulare. Coada este păstrată în backup fără sesiunea de autentificare.
- Protecții: sincronizarea automată a articolelor/stărilor nu execută dezabonări; anularea nu aplică schimbări; eroarea remote păstrează cererea pentru reîncercare; comenzile locale de ștergere sunt blocate cât timp sincronizarea feedurilor rulează. Ștergerea articolelor individuale rămâne locală, deoarece API-ul NewsBlur documentează dezabonarea feedurilor, dar nu un endpoint de ștergere a unui articol. Ștergerea unui folder local doar mută feedurile în „Neorganizate”, deci nu declanșează dezabonarea.
- Sursă tehnică: documentația oficială NewsBlur — <https://www.newsblur.com/api>.
- Verificări: build Release reușit; CoreSmoke trecut cu 27 verificări; LocalizationSmoke trecut pentru cele șapte limbi secundare; verificarea resurselor și `git diff --check` trecute. Publicarea autonomă pentru Windows x64 a eșuat la restaurarea pachetelor, deoarece conexiunea TLS către `api.nuget.org` nu a putut autentifica accesul (NU1301); executabilul de build framework-dependent este disponibil. Modificarea nu a trimis nicio cerere de ștergere către contul NewsBlur; verificarea manuală cu JAWS/NVDA a noilor dialoguri rămâne necesară.
- Localizare: textele noi folosesc fallbackul românesc; traducerea și verificarea lor în toate cele opt limbi sunt necesare înaintea unei distribuții.
- Decizie de siguranță: nu s-au modificat versiunea publică, Release-ul GitHub, manifestele WinGet sau GitHub Pages; nu s-a creat distribuție publică.
- Executabil local de test (framework-dependent, rezultat din build): `bin/Release/net8.0-windows/Orizont.exe`. Pentru rulare este necesar .NET 8 Desktop Runtime; publicarea autonomă pentru test poate fi refăcută după restabilirea accesului NuGet. Nu s-a creat o distribuție.

## 2026-09-12 — Rezolvarea conflictelor de metadate NewsBlur

- Scop: închiderea următorului punct din roadmap fără suprascriere automată a numelui sau folderului când valoarea s-a schimbat diferit în Orizont RSS și NewsBlur.
- Fișiere modificate în această etapă: `Models.cs`, `MainWindow.xaml.cs`, `tests/CoreSmoke/Program.cs`, `docs/PROJECT-STATUS.md`, `docs/ROADMAP.md` și `WORKLOG.md`. Modificările locale din etapa anterioară au fost păstrate.
- Funcții: numele și folderul sunt comparate independent cu baza ultimei sincronizări. Modificările fără suprapunere se combină. Pentru fiecare câmp schimbat diferit pe ambele părți, dialogul oferă Da (păstrează local și trimite în NewsBlur), Nu (preia valoarea NewsBlur local) sau Anulează (amână doar acel câmp; celelalte operații continuă). Alegerea locală actualizează baza numai după reușita API; erorile păstrează conflictul pentru următoarea încercare. Feedurile fără ID NewsBlur nu sunt marcate ca sincronizate cu succes.
- Protecții: alegerea implicită a dialogului este Anulează; închiderea dialogului este tratată tot ca amânare, nu ca acceptare locală. Nicio valoare concurentă nu este înlocuită fără alegerea utilizatorului. Sincronizarea automată a articolelor și stărilor nu este schimbată.
- Verificări: build Release reușit fără avertismente; CoreSmoke trecut cu 31 de verificări, inclusiv clasificarea conflictelor diferite, convergente, insensibile la majuscule pentru foldere și a editărilor într-o singură parte. LocalizationSmoke a trecut pentru cele șapte limbi secundare; scriptul a confirmat 942 de chei existente per limbă fără lipsuri sau erori; `git diff --check` a trecut. Dialogul nou nu a fost verificat manual cu JAWS/NVDA.
- Localizare: textele noi ale dialogului folosesc încă fallbackul românesc; trebuie traduse și verificate în cele opt limbi înainte de distribuție.
- Decizie de siguranță: nu s-a folosit sesiunea reală NewsBlur, nu s-au modificat abonamente remote, versiunea publică, Release-ul GitHub, WinGet sau GitHub Pages; nu s-a creat distribuție.
- Executabil local de test (framework-dependent): `bin/Release/net8.0-windows/Orizont.exe`; necesită .NET 8 Desktop Runtime. Publicarea autonomă de test rămâne afectată de eroarea de autentificare TLS NU1301 către NuGet consemnată la etapa anterioară.

## 2026-09-12 — Inițializare NewsBlur pe dispozitive noi și mutarea feedurilor în Neorganizate

- Scop: ca NewsBlur să fie puntea comună între calculatoare: un profil Orizont curat importă inițial din NewsBlur, apoi sincronizează bidirecțional; ștergerea folderului nu trebuie să dezaboneze feedurile.
- Fișiere modificate în această etapă: `AppSettings.cs`, `BackupPolicy.cs`, `NewsBlurConnection.cs`, `MainWindow.xaml.cs`, `tests/CoreSmoke/Program.cs`, `docs/PROJECT-STATUS.md`, `docs/ROADMAP.md` și `WORKLOG.md`. Modificările preexistente din arborele de lucru au fost păstrate.
- Funcții: marcajul inițializării este păstrat local per cont și exclus din backup. Prima sincronizare confirmată importă abonamentele/folderele și metadatele NewsBlur, păstrează feedurile reale locale care nu există remote și nu scrie în NewsBlur; feedurile demonstrative nu sunt sincronizate. După salvarea cu succes, sincronizarea feedurilor/folderelor devine bidirecțională. Instalările deja legate la NewsBlur sunt recunoscute și nu sunt retrogradate la import inițial. Sincronizarea articolelor/stărilor este blocată până la inițializarea abonamentelor.
- Organizare și ștergere: folderul local „Neorganizate” corespunde feedurilor NewsBlur de nivel superior. Ștergerea folderului mută feedurile prin `move_feed_to_folder` cu valorile goale cerute pentru destinația/sursa de nivel superior; nu se apelează `delete_folder`. Ștergerea feedului din „Neorganizate” rămâne dezabonare explicită din coada existentă, cu confirmare separată. Categoria „Neorganizate” nu poate fi ștearsă ca folder obișnuit.
- Sursă tehnică: documentația oficială NewsBlur — <https://www.newsblur.com/api>; `move_feed_to_folder` acceptă nume de folder goale pentru nivelul superior, iar `delete_folder` dezabonează feedurile din folder.
- Verificări: build Release reușit cu 0 avertismente și 0 erori; CoreSmoke trecut cu 44 verificări, inclusiv markerul per cont, migrarea instalărilor deja sincronizate, excluderea exemplelor și parametrii de mutare la nivel superior; LocalizationSmoke a trecut pentru cele șapte limbi secundare; `git diff --check` a trecut. Căutarea codului nu a găsit apeluri către `/reader/delete_folder`.
- Limitări/verificare manuală: nu s-a folosit sesiunea reală NewsBlur și nu s-au modificat abonamente remote. Dialogurile și fluxul cu JAWS/NVDA nu au fost testate manual. Noile mesaje folosesc momentan fallbackul românesc și trebuie traduse/verificate în toate cele opt limbi înaintea unei distribuții.
- Decizie de siguranță: versiunea, Release-ul GitHub, WinGet și GitHub Pages nu au fost modificate; nu s-a creat distribuție.
- Executabil local de test (framework-dependent): `bin/Release/net8.0-windows/Orizont.exe`; necesită .NET 8 Desktop Runtime.

## 2026-09-13 — Pregătirea actualizării WinGet la 1.5.4

- PR-ul existent `microsoft/winget-pkgs#431971` a fost reverificat: este deschis, necombinat, cu auto-merge activ; nu există alt PR deschis găsit pentru aceeași versiune.
- În checkout-ul separat `.tmp-winget-pkgs-submit`, setul de patru manifeste 1.5.3 a fost înlocuit cu setul 1.5.4. Fișierele corespund manifestelor locale ale release-ului; URL-ul portabil v1.5.4 și SHA-256 `1B32F73D6426B39F3B81BCE6F0DEAEA6B4218543EBAC3CFB456DCD479FDEDF24` au fost verificate cu fișierul publicat local.
- Validări: `winget validate --manifest ...\1.5.4` a reușit; `git diff --cached --check` a reușit. Nu s-a rulat `winget install --manifest`, deoarece ar instala aplicația; instalarea manifestului nu este necesară pentru simpla actualizare a PR-ului.
- Commit local și remote: `524e3e5` (`Update Grifnas.OrizontRSS to 1.5.4`). După ce utilizatorul a rulat comanda de push, PR-ul a fost reverificat: head SHA este `524e3e5da3f7cdde111e84033135d651c7237517`, PR-ul rămâne deschis/necombinat și diff-ul remote conține exact cele patru manifeste 1.5.4.
- GitHub API a refuzat inițial actualizarea metadata cu 403 (`Resource not accessible by integration`), iar browserul intern cerea autentificare. Utilizatorul a instalat și autentificat GitHub CLI în PowerShell-ul propriu, apoi a aplicat comanda `gh pr edit`; titlul `Update: Grifnas.OrizontRSS to 1.5.4` și descrierea au fost verificate ulterior prin API. Sesiunea PowerShell a Codex nu vede profilul `gh` al utilizatorului, deci comanda a trebuit rulată de acesta.
- Descrierea afirmă corect că `winget validate` a trecut și că testul `winget install --manifest` nu a fost rulat. PR-ul rămâne deschis și necombinat; verificările automate continuă. Botul a reactivat auto-merge-ul după push; la observația din browser, 8 din 29 verificări erau OK.
- Nu s-au construit și nu s-au publicat distribuții Orizont RSS și nu s-a modificat codul aplicației.

## 2026-09-13 — Link direct pentru versiunea portabilă de pe pagina publică

- Simptom raportat: apăsarea linkului „versiunea portabilă” deschidea pagina GitHub Releases în loc să înceapă descărcarea arhivei.
- Cauză: toate cele opt pagini localizate indicau numai către `/releases/latest`, fără calea către assetul ZIP.
- Corecție și publicare: linkurile din `docs/index.html`, `docs/index.en.html`, `docs/index.de.html`, `docs/index.es.html`, `docs/index.fr.html`, `docs/index.pt.html`, `docs/index.hu.html` și `docs/index.it.html` descarcă acum direct `/releases/latest/download/Orizont-RSS-1.5.4-win-x64.zip`. Commitul `7606912` a fost publicat pe `main`; butonul instalatorului și celelalte pagini nu s-au schimbat.
- Documentație actualizată: `docs/PROJECT-STATUS.md` și `docs/ROADMAP.md` consemnează publicarea și verificarea live.
- Verificări: validatorul local a trecut pentru toate cele opt pagini (link ZIP direct și buton de instalare păstrat); `git diff --check` a trecut, cu avertismente informative de normalizare LF→CRLF. API-ul GitHub confirmă SHA-ul `7606912b63f05f95b2bb3131ef063e8657179b11` pe `main`, iar pagina live a fost deschisă și expune noua adresă în linkul accesibil.
- Limitare: descărcarea fișierului ZIP nu a fost pornită în browser; a fost verificată adresa destinației de pe pagina publică, iar existența assetului a fost confirmată în release-ul `v1.5.4`.
- Decizie: modificare exclusiv statică, publicată în commitul `7606912`; fără build al aplicației, executabil nou sau distribuție.

## 2026-09-12 — Pregătirea publicării GitHub 1.5.4

- Cerere expresă: publicarea Orizont RSS 1.5.4 pe GitHub, inclusiv sursa, pagina publică și Release-ul cu portabilul și installerul.
- Verificarea ramurilor: `local/1.5.4-checkpoint` este cu 17 commituri înaintea lui `main`; `main` local corespunde lui `origin/main` (`7d25724`). Tagul `v1.5.4` nu există încă. Publicarea va fi fast-forward, fără force push.
- Fișiere publice de versiune actualizate: `README.md`, `PUBLICATION.md`, `docs/PROJECT-STATUS.md`, `docs/ROADMAP.md` și toate cele opt pagini `docs/index*.html`; paginile afișează acum 1.5.4, iar README-ul leagă direct instalatorul.
- Validarea completă rerulată pe `bin/Release/final-1.5.4-win-x64`: FULL VALIDATION PASSED; build Release 0 avertismente/erori; CoreSmoke 59 verificări; LocalizationSmoke pentru toate cele opt limbi; eSpeak NG 132 voci și 104 variante; verificare strictă 954/954 texte per limbă cu zero erori; ghidurile toate prezente și structura validă; distribuția are versiunea 1.5.4.0/1.5.4 și 444 fișiere eSpeak.
- Hash-uri locale confirmate: portabil `Orizont-RSS-1.5.4-win-x64.zip` SHA-256 `1B32F73D6426B39F3B81BCE6F0DEAEA6B4218543EBAC3CFB456DCD479FDEDF24`; installer `OrizontSetup-1.5.4.exe` SHA-256 `18AA82319575CC14E3082E3E8ECA97054C26EA0AB42E0AF381A057B941BC808B`. Arhiva sursă publicată va include paginile 1.5.4 actualizate; hash-ul va fi furnizat prin fișierul sidecar `.sha256`.
- Verificare manuală: JAWS/NVDA pe interfața 1.5.4 și testul NewsBlur pe al doilea calculator nu au fost efectuate de această sesiune; nu sunt declarate drept verificate.
- Stare externă la consemnare: publicarea GitHub nu a fost încă finalizată; pagina Releases solicită autentificarea proprietarului pentru atașarea fișierelor. Nicio dată locală sau remote NewsBlur nu a fost accesată ori modificată.

## 2026-09-12 — Publicarea sursei și a tagului 1.5.4

- Commitul `54d941498785bdcd3521e344b2d6c968bbfd7244` a fost împins fast-forward pe `main`; tagul `v1.5.4` pointează la același commit. Nu s-a folosit force push.
- Verificare publică: refs-urile GitHub confirmă `main` și `v1.5.4`; endpointul Release-by-tag răspunde 404, deci există sursa/tagul și arhivele GitHub generate automat, dar nu există încă Release cu pachetele binare.
- Pachetele atașabile sunt pregătite în `../release-assets-1.5.4/`: installer `OrizontSetup.exe`, portabilul, arhiva sursă curentă, notele de lansare și fișierele SHA-256. Arhiva sursă are 605 intrări și nicio intrare interzisă.
- Browserul GitHub a redirecționat către autentificarea Google. Autentificarea nu a fost automatizată; sunt necesare conectarea manuală și continuarea publicării Release-ului.
- Până când asseturile Release sunt publicate, GitHub Pages și eticheta de versiune descărcabilă rămân la 1.5.3, pentru ca linkul installerului să nu indice greșit versiunea.
- Testarea manuală JAWS/NVDA și confirmarea pe al doilea calculator rămân neefectuate; niciuna nu este declarată ca trecută.

## 2026-09-12 — Distribuția locală Orizont RSS 1.5.4

- Cerere aprobată: creare locală pentru Windows x64 cu arhivă portabilă, installer și sursă; nu publicare GitHub. Release-ul public 1.5.3, Pages și manifestele WinGet au rămas neschimbate.
- Comportamente protejate: inițializarea NewsBlur pe profil nou rămâne import unidirecțional; sincronizările ulterioare sunt bidirecționale; feedurile demonstrative sunt excluse; feedurile și articolele locale neasociate se păstrează; nu s-a pornit aplicația pe profilul utilizatorului și nu s-a folosit sesiunea NewsBlur reală.
- Localizare: mesajele NewsBlur și celelalte resurse noi au fost completate în engleză, spaniolă, franceză, germană, portugheză braziliană, maghiară și italiană. Verificarea strictă a raportat 954/954 chei în fiecare limbă, fără lipsuri, chei suplimentare, texte goale, erori de substituenți/termeni/structură sau marcatori interni. Etichetele simbolice și `OAuth` au rămas intenționat comune.
- Fișiere de versiune/documentație actualizate: `CititorRSS.Jaws.csproj`, `packaging/installer/OrizontSetup.csproj`, `packaging/installer/MainWindow.xaml.cs`, `packaging/installer/InstallerLanguage.cs`, `tests/LocalizationSmoke/Program.cs`, `tools/verify-all.ps1`, `tools/verify-distribution.ps1`, `BUILDING.md`, `CHANGELOG.md`, `RELEASE-NOTES-1.5.4.md`, `docs/PROJECT-STATUS.md`, `docs/ROADMAP.md` și `WORKLOG.md`; resursele celor șapte limbi au fost actualizate. Schimbările preexistente în cod și documente au fost păstrate.
- Installer: pachetul offline 1.5.4 încorporează arhiva portabilă și hash-ul SHA-256; hash-ul resursei extrase din assembly corespunde arhivei. Dacă lipsește payload-ul offline, installerul 1.5.4 nu descarcă accidental versiunea publică 1.5.3. Mărime installer: 247.188.504 bytes.
- Verificări: build aplicație și installer fără avertismente/erori; CoreSmoke 59; LocalizationSmoke în ro-RO plus șapte limbi; EspeakSmoke 132 voci/104 variante; verificarea strictă a localizării și a ghidurilor; `verify-all.ps1` a raportat `FULL VALIDATION PASSED`; distribuția portabilă are versiunea fișierului 1.5.4.0, produs 1.5.4 și 444 fișiere eSpeak; `git diff --check` trecut. Restaurarea runtime-ului oficial .NET 8.0.31 a reușit după un eșec TLS inițial; auditul NuGet nu a fost dezactivat permanent.
- Arhivă portabilă locală: `../Orizont-RSS-1.5.4-win-x64.zip`, 85.477.525 bytes, SHA-256 `1B32F73D6426B39F3B81BCE6F0DEAEA6B4218543EBAC3CFB456DCD479FDEDF24`.
- Installer offline local: `../OrizontSetup-1.5.4.exe`, 247.188.504 bytes, SHA-256 `18AA82319575CC14E3082E3E8ECA97054C26EA0AB42E0AF381A057B941BC808B`.
- Arhivă sursă locală: `../Orizont-RSS-1.5.4-source.zip`, cu sursa și documentația actuală, fără `.git`, directoare `bin/obj`, setări sau date personale; verificarea arhivei a confirmat fișierele-cheie și absența fișierelor de build/date locale. Hash-ul este în fișierul `.sha256` alăturat.
- Verificare manuală: instalarea/dezinstalarea și traseele JAWS/NVDA nu au fost simulate automat, ca să nu schimbe profilul Windows sau să pretindă acceptare de către cititorul de ecran. Rămân testabile de utilizator.
- Executabil autonom de test: `bin/Release/final-1.5.4-win-x64/Orizont.exe`.

## 2026-09-12 — Corectarea adresei exemplului RSS HotNews

- Scop: continuarea verificării manuale a exemplelor RSS din foaia de parcurs după ce utilizatorul a primit în JAWS mesajul că aplicația nu se poate conecta la serverul HotNews.
- Fișiere modificate: `DemoFeedCatalog.cs`, `tests/CoreSmoke/Program.cs`, `docs/ROADMAP.md`, `docs/PROJECT-STATUS.md` și `WORKLOG.md`.
- Diagnostic: catalogul folosea `https://rss.hotnews.ro`; rezolvarea DNS a eșuat cu „No such host is known”. Pagina HotNews care menționează această adresă este din 2008. Adresa `https://hotnews.ro/feed` de pe domeniul oficial a răspuns în verificarea web cu tipul `application/rss+xml`; descărcarea directă din mediul local nu a putut fi confirmată din cauza erorilor locale DNS/TLS.
- Modificare: exemplul românesc indică acum `https://hotnews.ro/feed`. Nu s-au schimbat alte feeduri, feeduri personale, setări sau date NewsBlur.
- Verificări: build Release reușit cu 0 avertismente și 0 erori; CoreSmoke trecut cu 45 de verificări; `git diff --check` trecut, cu avertismente informative LF→CRLF. Confirmarea că aplicația adaugă articolele de la noua adresă și verificarea focalizării/ștergerii rămân manuale cu JAWS.
- Decizie de siguranță: nu s-a creat distribuție și nu s-a modificat versiunea publică.
- Executabil local de test (framework-dependent): `bin/Release/net8.0-windows/Orizont.exe`; necesită .NET 8 Desktop Runtime.

## 2026-09-12 — Aplicarea retenției locale în fluxurile RSS și NewsBlur

- Scop: respectarea perioadei de păstrare configurate și împiedicarea reapariției în Orizont a articolelor NewsBlur expirate, fără ștergeri remote.
- Fișiere modificate pentru această intervenție: `ArticleRetention.cs`, `MainWindow.xaml.cs`, `tests/CoreSmoke/Program.cs`, `docs/PROJECT-STATUS.md`, `docs/ROADMAP.md` și `WORKLOG.md`. Modificările preexistente din arborele de lucru au fost păstrate.
- Funcționare: după o rundă de actualizare RSS, Orizont curăță articolele obișnuite expirate chiar dacă unele feeduri au eșuat sau actualizarea a fost oprită; favoritele și „Mai târziu” se păstrează. La sincronizarea NewsBlur, curățarea locală se aplică înaintea cererilor, iar articolele remote expirate sunt ignorate la import. Stelele NewsBlur păstrează articolul potrivit mapării Favorite/Mai târziu configurate.
- Protecții: nu se apelează API pentru ștergerea articolelor și nu se modifică sesiunea, abonamentele ori istoricul din NewsBlur. Feedurile, setările și datele locale existente nu au fost deschise sau modificate de un test live.
- Verificări: `dotnet build CititorRSS.Jaws.csproj -c Release --no-restore` reușit cu 0 avertismente și 0 erori; CoreSmoke a trecut cu 47 verificări; `git diff --check` a trecut (doar avertismentele Git informative LF→CRLF pentru fișiere existente).
- Verificare manuală: nu s-a folosit sesiunea NewsBlur reală și nu s-a simulat o indisponibilitate reală de feed; executabilul local este oferit utilizatorului pentru verificarea comportamentului cu datele sale. Schimbarea nu modifică interfața sau comenzile de tastatură.
- Decizie de siguranță: nu s-a creat distribuție și nu s-au modificat versiunea publică, Release-ul GitHub, WinGet sau GitHub Pages. Mesajele noi folosesc fallbackul românesc și trebuie traduse/verificate în cele opt limbi înaintea unei distribuții.
- Executabil local de test (framework-dependent): `bin/Release/net8.0-windows/Orizont.exe`; necesită .NET 8 Desktop Runtime.

## 2026-09-12 — NewsBlur ca sursă principală pentru articole

- Scop aprobat: Orizont RSS să folosească NewsBlur ca punte de articole între calculatoare, păstrând administrarea abonamentelor și a folderelor în Orizont și fără schimbări structurale automate.
- Fișiere modificate în această etapă: `MainWindow.xaml.cs`, `docs/PROJECT-STATUS.md`, `docs/ROADMAP.md` și `WORKLOG.md`. Modificările locale preexistente din proiect au fost păstrate.
- Funcționare: actualizarea manuală a unui feed sau a tuturor, actualizarea la pornire și actualizarea automată configurată încearcă NewsBlur mai întâi. Articolele și stările continuă să folosească mecanismul bidirecțional existent. Se folosește RSS direct numai dacă feedul nu există în contul NewsBlur, cererea generală nu poate fi făcută sau cererea pentru acel feed eșuează; răspunsul valid fără articole nu este tratat drept eroare. Fără sesiune NewsBlur utilizabilă, aplicația păstrează actualizarea RSS existentă.
- Protecții: un feed reușit prin NewsBlur își curăță contorul și mesajul de erori RSS anterioare, fără a șterge statutul de trei luni fără articole noi. Oprirea anulează cererea curentă, păstrează articolele deja primite și nu pornește fallback după anulare. Eșecul trimiterii unor stări nu aruncă articolele deja preluate. Alertele sonore existente sunt păstrate. Feedurile/folderele și dezabonările nu se sincronizează automat; acestea rămân pe comenzile explicite existente.
- Verificări: `dotnet build CititorRSS.Jaws.csproj -c Release --no-restore` a reușit cu 0 avertismente și 0 erori; CoreSmoke a trecut cu 47 de verificări; LocalizationSmoke a trecut pentru `en-US`, `es-ES`, `fr-FR`, `de-DE`, `pt-BR`, `hu-HU` și `it-IT`. `git diff --check` a trecut; Git a emis doar avertismente informative că fișierele cu LF vor fi normalizate la CRLF.
- Limitări: nu s-a deschis aplicația cu profilul utilizatorului, nu s-a apelat NewsBlur și nu s-au schimbat datele remote; astfel, JAWS 2026 și sesiunea NewsBlur reală trebuie verificate manual. Textele noi sunt în română până la traducerea controlată pentru celelalte limbi.
- Decizie: nu s-a creat distribuție și nu s-au modificat versiunea publică, Release-ul GitHub, WinGet sau GitHub Pages.
- Executabil local de test (framework-dependent): `bin/Release/net8.0-windows/Orizont.exe`; necesită .NET 8 Desktop Runtime.

## 2026-09-12 — Oglindirea bidirecțională automată a structurii NewsBlur

- Scop confirmat de utilizator: Orizont RSS și NewsBlur să oglindească abonamentele și organizarea, astfel încât modificările de pe un calculator să ajungă pe celelalte prin contul NewsBlur.
- Fișiere modificate în această etapă: `Models.cs`, `NewsBlurConnection.cs`, `MainWindow.xaml.cs`, `SettingsWindow.xaml.cs`, `tests/CoreSmoke/Program.cs`, `docs/PROJECT-STATUS.md`, `docs/ROADMAP.md` și `WORKLOG.md`. Modificările deja prezente în arborele de lucru au fost păstrate.
- Funcționare: după importul inițial confirmat pe un profil nou, oglindirea structurală rulează la pornirea aplicației când există sesiune NewsBlur și la intervalul setat dacă sincronizarea automată este activată. Adăugările, redenumirile și mutările de feeduri/foldere se propagă; schimbarea locală a URL-ului devine dezabonarea vechiului feed plus adăugarea celui nou. Ștergerea locală deja confirmată se transmite la sincronizare fără o a doua confirmare. Ștergerea remote elimină feedul și articolele locale asociate, iar celelalte calculatoare o vor prelua la următoarea sincronizare.
- Conflicte: editările independente se combină; conflictele simultane de nume/folder se amână în fundal și pot fi decise la o sincronizare manuală. După abonarea unui feed local nou, numele și folderul local sunt trimise la prima observare a feedului de către indexul NewsBlur, pentru a nu pierde eticheta locală.
- Referință API: documentația oficială NewsBlur — <https://www.newsblur.com/api> (abonare, redenumire, mutare și dezabonare feed; `delete_folder` nu este folosit).
- Protecții: înaintea oricărei mutații, exportul OPML și indexul `/reader/feeds?flat=true` trebuie să fie valide și să conțină aceleași adrese normalizate; la neconcordanță sincronizarea nu scrie și nu șterge nimic. Identitățile feedurilor asociate sunt verificate și duplicatele locale opresc oglindirea. Un folder local șters mută feedurile la nivelul superior, nu apelează endpointul NewsBlur `delete_folder`. Folderele complet goale nu pot fi oglindite, deoarece modelul local le deduce din feeduri.
- Verificări: build Release trecut cu 0 avertismente și 0 erori; CoreSmoke trecut cu 54 verificări, inclusiv snapshoturi complete/incomplete, normalizarea adreselor și clasificarea ștergerilor remote; LocalizationSmoke trecut pentru cele șapte limbi secundare; `git diff --check` trecut (numai avertismentele Git informative LF→CRLF).
- Verificare manuală rămasă: nu s-a folosit sesiunea reală NewsBlur și nu s-au modificat date remote. Noul flux trebuie testat de utilizator cu contul său și pe al doilea calculator; anunțurile/focalizarea necesită verificare țintită cu JAWS/NVDA. Mesajele noi folosesc fallbackul românesc și trebuie traduse în toate cele opt limbi înaintea unei distribuții.
- Decizie de siguranță: nu s-a creat distribuție și nu s-au schimbat versiunea publică, Release-ul GitHub, WinGet sau GitHub Pages.
- Executabil local de test (framework-dependent): `bin/Release/net8.0-windows/Orizont.exe`; necesită .NET 8 Desktop Runtime.

## 2026-09-12 — Dialoguri accesibile pentru duplicate și decizii NewsBlur

- Scop aprobat: la sincronizarea feedurilor/folderelor NewsBlur, utilizatorul să poată înțelege care adrese locale sunt duplicate și dialogurile de decizie să primească focalizare previzibilă.
- Comportamente protejate: sincronizarea continuă să se oprească înaintea oricărei mutații când există duplicate locale sau snapshot NewsBlur nevalid; nu se comasează și nu se șterge nimic fără confirmare separată; sincronizarea nu este relansată automat după curățare.
- Fișiere modificate pentru această intervenție: `MainWindow.xaml.cs`, `NewsBlurConnection.cs`, `NewsBlurDecisionWindow.xaml`, `NewsBlurDecisionWindow.xaml.cs`, `tests/CoreSmoke/Program.cs`, `docs/PROJECT-STATUS.md`, `docs/ROADMAP.md` și `WORKLOG.md`. Schimbările preexistente și modificările din turele anterioare au fost păstrate.
- Funcționare: oprirea pentru duplicate locale deschide acum o fereastră cu grupurile, numele, folderele și adresele normalizate. Utilizatorul poate anula sau poate deschide curățarea existentă, care cere confirmarea proprie; apoi sincronizarea trebuie pornită din nou. Duplicatele detectate în răspunsul NewsBlur sunt prezentate separat, fără a pretinde că pot fi șterse local de pe server. Confirmările sincronizării inițiale/manuale și rezolvările de conflict, precum și confirmările relevante din curățarea duplicatelor, folosesc dialoguri WPF cu focalizare explicită pe textul explicativ, Tab către opțiuni, Escape și opțiune sigură implicită.
- Verificări automate: build Release reușit cu 0 avertismente și 0 erori; CoreSmoke trecut cu 55 de verificări, inclusiv gruparea duplicatelor normalizate; LocalizationSmoke trecut pentru cele șapte limbi secundare; `git diff --check` trecut. Avertismentele Git privind normalizarea LF→CRLF sunt informative.
- Verificare manuală: nu a fost lansată aplicația pe profilul utilizatorului și nu s-a folosit o sesiune reală NewsBlur, pentru a evita pornirea sincronizării automate sau modificarea datelor remote. Confirmarea JAWS/NVDA pentru deschiderea dialogului, citirea textului și traseul Tab/Enter/Escape rămâne necesară.
- Localizare: textele noi folosesc fallbackul românesc și trebuie traduse/verificate în toate cele opt limbi înaintea unei distribuții.
- Decizie: nu s-a creat distribuție, nu s-au schimbat feeduri, setări, istoric sau date NewsBlur și nu s-a modificat release-ul public.
- Executabil local de test (framework-dependent): `bin/Release/net8.0-windows/Orizont.exe`; necesită .NET 8 Desktop Runtime.
## 2026-09-12 — Mesaje accesibile pentru panourile fără selecție sau conținut

- Scop aprobat: panourile goale să explice clar când lipsește selecția unui feed/articol sau când lista nu are rezultate, fără să afișeze mesaj peste conținut real.
- Comportamente protejate: nu s-au schimbat selecția implicită, navigarea cu tastele, filtrele, feedurile, articolele, setările sau sincronizarea NewsBlur; mesajele sunt suprapuse fără a primi focus și se ascund când panoul are elemente sau text.
- Funcționare: lista Feeduri distinge lipsa tuturor feedurilor de o vizualizare fără feeduri; lista Articole distinge lipsa feedului selectat de filtre fără rezultate; cititorul anunță când nu este selectat un articol sau când conținutul selectat nu este afișat. Textele sunt regiuni live UI Automation, anunțate la schimbare când panoul respectiv are focus; mesajul rămâne în numele accesibil al controlului pentru navigarea ulterioară.
- Fișiere modificate: `MainWindow.xaml`, `MainWindow.xaml.cs`, cele opt resurse `Resources/UiStrings*.resx`, `tests/LocalizationSmoke/Program.cs`, `docs/PROJECT-STATUS.md`, `docs/ROADMAP.md` și `WORKLOG.md`.
- Verificări: build Release trecut cu 0 avertismente și 0 erori; CoreSmoke trecut cu 56 de verificări; LocalizationSmoke trecut pentru `en-US`, `es-ES`, `fr-FR`, `de-DE`, `pt-BR`, `hu-HU` și `it-IT`, inclusiv cele șase texte noi; `git diff --check` trecut. Avertismentele Git LF→CRLF sunt informative.
- Verificare manuală: nu s-a lansat aplicația pe profilul utilizatorului, deoarece pornirea poate declanșa sincronizarea NewsBlur; JAWS/NVDA trebuie folosite pentru confirmarea anunțului live și a numelor accesibile, fără a schimba navigarea.
- Decizie: nu s-a creat distribuție și nu s-au modificat versiunea publică, GitHub, NewsBlur sau datele locale.
- Executabil local de test (framework-dependent): `bin/Release/net8.0-windows/Orizont.exe`; necesită .NET 8 Desktop Runtime.
## 2026-09-12 — Numărul de articole la selectarea unui folder

- Simptom raportat: după selectarea unui folder, numărul de feeduri era corect, dar numărul de articole reflecta vizualizarea globală.
- Cauză: la restaurarea sesiunii putea rămâne activ modul „Citește acum”; schimbarea folderului actualiza lista de feeduri, dar nu dezactiva acest mod, iar lista de articole continua să agregheze toate feedurile.
- Corecție: schimbarea folderului dezactivează acum „Citește acum” înainte de reîncărcarea listei; articolele și numărul anunțat se calculează pentru folderul ales, cu filtrele existente păstrate.
- Comportamente protejate: selectarea și numărul feedurilor, filtrele active, navigarea cu tastatura, funcționarea explicită a butonului „Citește acum” și starea feedurilor/articolelor locale nu sunt modificate.
- Fișiere modificate: `MainWindow.xaml.cs`, `docs/PROJECT-STATUS.md`, `docs/ROADMAP.md` și `WORKLOG.md`.
- Verificări: build Release reușit cu 0 avertismente și 0 erori; CoreSmoke trecut cu 56 de verificări; LocalizationSmoke trecut pentru toate cele opt limbi; `git diff --check` trecut, cu avertismente informative de normalizare LF→CRLF. Verificarea manuală cu JAWS/NVDA rămâne necesară pentru anunțul numărului în folder.
- Executabil local de test (framework-dependent): `bin/Release/net8.0-windows/Orizont.exe`; necesită .NET 8 Desktop Runtime.
- Decizie: nu s-a creat distribuție și nu s-au schimbat feeduri, setări, versiunea publică sau date NewsBlur.

## 2026-09-12 — Sincronizare NewsBlur după curățarea duplicatelor

- Cerință confirmată: după fiecare curățare reușită, sincronizarea feedurilor și folderelor să ruleze automat pentru ca NewsBlur să nu reimporte feedurile suprapuse eliminate.
- Comportamente păstrate: curățarea cere în continuare confirmarea existentă; o copie locală cu aceeași adresă normalizată ca feedul păstrat nu produce dezabonare; feedurile demonstrative sunt excluse; snapshoturile NewsBlur incomplete sau duplicate opresc mutațiile; inițializarea unui profil nou rămâne import unidirecțional.
- Modificări: feedurile suprapuse eliminate sunt adăugate în coada persistentă de dezabonare, cu identificator NewsBlur dacă este cunoscut sau adresă pentru rezolvare la sincronizare. Sincronizarea post-curățare pornește automat când contul este conectat. Dacă instrumentul este deschis dintr-o sincronizare deja în curs, sincronizarea curentă se reia după curățare, fără concurență. În prima inițializare, adresele marcate pentru ștergere nu sunt reimportate local, dar NewsBlur nu este modificat până la o sincronizare bidirecțională ulterioară.
- Fișiere modificate pentru această intervenție: `MainWindow.xaml.cs`, `NewsBlurConnection.cs`, `tests/CoreSmoke/Program.cs`, `docs/PROJECT-STATUS.md`, `docs/ROADMAP.md` și `WORKLOG.md`. Schimbările preexistente din arborele de lucru au fost păstrate.
- Verificări: build Release reușit fără avertismente și erori; CoreSmoke trecut cu 59 de verificări; LocalizationSmoke trecut pentru toate cele opt limbi; `git diff --check` trecut (doar avertismente Git informative despre normalizarea LF→CRLF).
- Verificare manuală: nu a fost lansată aplicația pe profilul utilizatorului și nu a fost folosită sesiunea NewsBlur reală, pentru a nu modifica abonamente remote. JAWS/NVDA și confirmarea pe contul real rămân de verificat de utilizator.
- Decizie: nu s-a creat distribuție și nu s-au schimbat feeduri locale, NewsBlur, versiunea publică, GitHub, WinGet sau GitHub Pages.
- Executabil local de test (framework-dependent): `bin/Release/net8.0-windows/Orizont.exe`; necesită .NET 8 Desktop Runtime.

## 2026-09-13 — Confirmarea testării instalatorului 1.5.4 pe două calculatoare

- Confirmare utilizator: instalatorul public 1.5.4 a fost instalat și verificat pe acest PC și pe al doilea calculator; punctul 3 din foaia de parcurs este închis.
- Punct rămas: testarea instalării/dezinstalării prin WinGet, în regim non-administrator, după aprobarea PR-ului `microsoft/winget-pkgs#431971` și apariția pachetului în catalog. Notificarea primită indică așteptarea aprobării unui moderator; nu cere acțiuni suplimentare acum.
- Fișiere documentare atinse: `docs/ROADMAP.md`, `docs/PROJECT-STATUS.md` și `WORKLOG.md`.
- Verificare: controlul diferențelor și `git diff --check`; nu s-au construit aplicația sau distribuții și nu s-a modificat GitHub.

## 2026-09-13 — Traducere online Google Translate fără cheie API

- Cerință acceptată: adăugarea unei alternative de traducere pentru utilizatorii fără cheie DeepL sau Gemini, tratată ca soluție online de compromis.
- Comportamente protejate: comenzile Gemini și DeepL, limba interfeței, textul original al articolului, focusul și navigarea cu săgețile în cititor. Nu se trimite text către Google fără alegerea explicită a comenzii și confirmarea avertismentului.
- Modificări: serviciul Google este separat și fără cheie API, detectează automat limba sursă, folosește limba interfeței pentru țintă, fragmentează articolele lungi și tratează limitarea/erorile. Traducerea este afișată într-o fereastră WPF separată, cu focus inițial pe textul read-only; închiderea revine la selecția articolului. Resursele pentru toate cele opt limbi au fost completate.
- Fișiere atinse: `GoogleTranslateConnection.cs`, `ArticleTranslationWindow.xaml`, `ArticleTranslationWindow.xaml.cs`, `ArticleReaderWindow.xaml`, `ArticleReaderWindow.xaml.cs`, `tests/CoreSmoke/Program.cs`, cele opt `Resources/UiStrings*.resx`, `docs/PROJECT-STATUS.md`, `docs/ROADMAP.md` și `WORKLOG.md`.
- Verificări: build Release reușit cu 0 erori; CoreSmoke a trecut cu 86 de verificări, inclusiv răspuns HTTP simulat, fragmentarea textului și maparea limbilor; LocalizationSmoke a trecut cu 1.166 de resurse și 1.086 de referințe UI pentru ro-RO și cele șapte culturi secundare; `verify-localization.ps1 -RequireComplete` a raportat zero probleme pentru toate culturile; `git diff --check` a trecut. Avertismentul NU1900 indică doar indisponibilitatea indexului de audit NuGet.
- Verificare manuală necesară: JAWS/NVDA, anunțarea confirmării și a progresului, focusul în fereastra rezultatului, citirea cu săgețile și revenirea cu Escape. Niciun articol real nu a fost trimis la Google în teste.
- Decizie: build local de test; fără distribuție, publicare sau modificarea setărilor, feedurilor și datelor NewsBlur.
- Executabil local de test (framework-dependent; necesită .NET 8 Desktop Runtime): `bin/Release/net8.0-windows10.0.17763.0/Orizont.exe`.

## 2026-09-13 — Preferințe de limbă pentru Google Translate

- Cerință confirmată: configurarea limbii-sursă cu autodetectare și a limbii-țintă pentru traducerea Google Translate.
- Comportamente protejate: Gemini și DeepL rămân neschimbate; autodetectarea și ținta egală cu limba interfeței sunt valorile implicite; textul articolului este trimis numai după confirmarea existentă; traducerea nu modifică originalul.
- Modificări: panoul Setări Inteligență artificială include două liste accesibile: detectare automată sau limbă-sursă explicită, respectiv limba interfeței sau limbă-țintă explicită. Lista selectată conține 38 de limbi uzuale. Preferințele sunt salvate local și incluse în backup, fără chei API sau date sensibile. Traducerea transmite acum codul sursei și al țintei alese.
- Fișiere atinse în această intervenție: `AppSettings.cs`, `GoogleTranslateConnection.cs`, `ArticleReaderWindow.xaml.cs`, `SettingsWindow.xaml`, `SettingsWindow.xaml.cs`, `BackupPolicy.cs`, `tests/CoreSmoke/Program.cs`, cele opt fișiere `Resources/UiStrings*.resx`, `docs/PROJECT-STATUS.md`, `docs/ROADMAP.md` și `WORKLOG.md`.
- Verificări: build Release reușit cu 0 erori; CoreSmoke a trecut cu 91 de verificări, inclusiv parametrii de limbă în HTTP simulat, valorile implicite și backupul; LocalizationSmoke a trecut cu 1.172 de resurse și 1.092 de referințe UI pentru toate cele opt limbi; `verify-localization.ps1 -RequireComplete` a raportat zero probleme; `git diff --check` a trecut. Avertismentul NU1900 rămâne o problemă de acces la indexul de audit NuGet.
- Verificare manuală: nu am deschis profilul cu datele utilizatorului și nu am trimis vreun articol real către Google. Rămân de verificat cu JAWS/NVDA navigarea listelor, salvarea și redeschiderea setărilor, precum și o traducere explicită cu limbă-sursă și țintă selectate.
- Decizie: nu s-a creat distribuție, nu s-a publicat nimic și nu s-au modificat feedurile, istoricul sau NewsBlur.
- Executabil local de test (framework-dependent; necesită .NET 8 Desktop Runtime): `bin/Release/net8.0-windows10.0.17763.0/Orizont.exe`.

## 2026-09-13 — Localizarea instrucțiunii implicite a agentului AI

- Simptom raportat: cu interfața în engleză, câmpul „Instrucțiuni permanente pentru agent” afișa textul implicit în română.
- Cauză: `AppSettings` păstra textul standard românesc, iar `SettingsWindow` îl afișa fără localizare. Câmpul este pentru instrucțiunile Gemini/agentului AI; traducerea Google Translate nu îl folosește.
- Corecție: doar valoarea standard este afișată tradusă după limba interfeței. La salvare, textul implicit localizat revine la forma canonică română, pentru a funcționa corect la schimbarea limbii și la restaurarea backupului. Instrucțiunile personalizate rămân nemodificate.
- Fișiere atinse: `AppSettings.cs`, noul `AiInstructionsLocalization.cs`, `SettingsWindow.xaml.cs`, `MainWindow.xaml.cs`, cele opt `Resources/UiStrings*.resx`, `tests/CoreSmoke/Program.cs`, `docs/PROJECT-STATUS.md`, `docs/ROADMAP.md` și `WORKLOG.md`.
- Verificări: build Release reușit cu 0 erori; CoreSmoke a trecut cu 94 de verificări, inclusiv localizarea pentru engleză, serializarea canonică și păstrarea textului personalizat; LocalizationSmoke și `verify-localization.ps1 -RequireComplete` au trecut cu 1.173 de chei în toate cele opt limbi și zero probleme.
- Verificare manuală JAWS/NVDA a câmpului rămâne necesară. Avertismentul NU1900 este doar indisponibilitatea indexului de audit NuGet.
- Decizie: build local de test; fără distribuție, publicare sau modificări ale setărilor salvate, feedurilor și datelor NewsBlur.
- Executabil local de test (framework-dependent; necesită .NET 8 Desktop Runtime): `bin/Release/net8.0-windows10.0.17763.0/Orizont.exe`.

## 2026-09-14 — Google Translate în toate meniurile contextuale de articol

- Cerință confirmată: opțiunea Google Translate să existe în meniurile contextuale relevante pentru articol, indiferent de limba interfeței.
- Comportamente protejate: Gemini și DeepL rămân neschimbate; traducerea folosește limbile-sursă/țintă configurate; textul complet este trimis la Google numai după confirmarea utilizatorului; originalul articolului nu este înlocuit; rezultatul apare în fereastra separată accesibilă existentă.
- Modificări: opțiunea localizată „Tradu cu Google Translate (fără cheie API)” a fost adăugată în meniul contextual al listei de articole și în cel al conținutului din fereastra principală. Cititorul Orizont avea deja această comandă. Handlerul principal curăță textul HTML, traduce articolul activ, anunță progresul/erorile și restabilește focalizarea în zona din care a fost pornită comanda.
- Fișiere atinse: `MainWindow.xaml`, `MainWindow.xaml.cs`, `tests/LocalizationSmoke/Program.cs`, `docs/PROJECT-STATUS.md`, `docs/ROADMAP.md` și `WORKLOG.md`. Cheia de interfață era deja tradusă pentru toate cele opt limbi, deci nu au fost necesare chei noi.
- Verificări: build Release reușit cu 0 erori; CoreSmoke trecut cu 94 de verificări; LocalizationSmoke trecut cu 1.173 de resurse și 1.092 de referințe UI pentru ro-RO și cele șapte limbi secundare; `verify-localization.ps1 -RequireComplete` a raportat zero probleme în toate limbile; `git diff --check` trecut. Avertismentul NU1900 indică indisponibilitatea indexului de audit NuGet; avertismentele LF→CRLF sunt informative.
- Verificare manuală: nu s-a lansat profilul utilizatorului și nu s-a trimis niciun articol către Google. Confirmarea JAWS/NVDA a opțiunii, anunțurilor și revenirii focusului în lista/conținutul articolului rămâne necesară.
- Decizie: doar build local de test; fără distribuție, publicare sau modificări ale feedurilor, setărilor, istoricului ori datelor NewsBlur.
- Executabil local de test (framework-dependent; necesită .NET 8 Desktop Runtime): `bin/Release/net8.0-windows10.0.17763.0/Orizont.exe`.

## 2026-09-14 — Confirmarea testării Google Translate din zona de conținut

- Confirmare utilizator: a testat comanda Google Translate dintr-un meniu contextual al conținutului articolului și a raportat că funcționează foarte bine.
- Domeniu confirmat: numai testul din zona de conținut; lista de articole și cititorul JAWS/NVDA nu sunt declarate testate în această confirmare.
- Fișiere documentare actualizate: `docs/PROJECT-STATUS.md`, `docs/ROADMAP.md` și `WORKLOG.md`.
- Nu au fost modificate codul, executabilul, feedurile, setările, istoricul, GitHub sau NewsBlur; nu s-a făcut build și nu s-a creat distribuție.

## 2026-09-15 — Scheme de culori contrastante în Setări aplicație

- Scop aprobat: adăugarea selectorului de scheme contrastante ca primă opțiune în Setări aplicație, cu integrare Windows și maximum cinci variante utile pentru vedere slabă.
- Comportamente protejate: modul `Windows automat` rămâne implicit; setările existente, sincronizarea NewsBlur, feedurile/articolele, navigarea cu tastatura, vocea și meniurile contextuale nu au fost schimbate. Alegerea se aplică numai după Salvare.
- Fișiere atinse: `ColorThemeManager.cs`, `App.xaml`, `App.xaml.cs`, `AppSettings.cs`, `BackupPolicy.cs`, `SettingsWindow.xaml`, `SettingsWindow.xaml.cs`, `MainWindow.xaml.cs`, `ArticleReaderWindow.xaml`, cele opt `Resources/UiStrings*.resx`, `tests/CoreSmoke/Program.cs`, `docs/PROJECT-STATUS.md`, `docs/ROADMAP.md` și `WORKLOG.md`.
- Funcționare: `Windows automat`, negru pe alb, alb pe negru, negru pe galben și galben pe albastru închis. Toate stilurile principale folosesc resurse semantice dinamice; modul automat reia culorile sistemului când Windows își schimbă tema. Detaliile articolului nu mai folosesc `Foreground="Gray"` hardcodat.
- Verificări: `dotnet build CititorRSS.Jaws.csproj -c Release --no-restore` reușit cu 0 erori; CoreSmoke trecut cu 97 verificări; LocalizationSmoke trecut cu 1.181 resurse/limbă și 1.100 șiruri UI; `tools/verify-localization.ps1 -RequireComplete` fără probleme; `git diff --check` fără erori. `tools/verify-all.ps1` nu a fost folosit deoarece cere obligatoriu un `-DistributionPath`, iar această intervenție nu autorizează distribuție.
- Verificare manuală rămasă: confirmarea JAWS/NVDA a focusului inițial pe selector și a lizibilității/focusului în fiecare temă. Nu s-au modificat datele utilizatorului, GitHub, NewsBlur sau versiunea publică și nu s-a creat distribuție.
- Executabil local de test: `bin/Release/net8.0-windows10.0.17763.0/Orizont.exe` (framework-dependent; necesită .NET 8 Desktop Runtime).

## 2026-09-15 — Corecție aplicare temă după salvarea Setări aplicație

- Auditul codului a identificat că aplicarea temei fusese plasată accidental după salvarea autentificării NewsBlur, nu imediat după salvarea dialogului general de setări.
- Corecție: `ColorThemeManager.Apply(_settings.ColorScheme)` este acum apelat în `OpenSettingsAsync`, imediat după `SaveSettingsAsync`; apelul fără legătură din `NewsBlurAuth_Click` a fost eliminat.
- Verificări după corecție: build Release cu 0 erori, CoreSmoke cu 97 verificări, LocalizationSmoke cu 1.181 resurse și verificatorul complet al localizării fără probleme; pornirea executabilului local a afișat `Orizont RSS 1.5.4` și procesul a răspuns normal. Nu se creează distribuție.

## 2026-09-15 — Sursă curățată pentru traducerea DeepL și Google Translate

- Cerință confirmată: ambele servicii trebuie să primească textul lizibil al articolului, fără reclamele, meniurile și subsolul paginii observate în unele rezultate Google Translate.
- Modificări: `ArticleTranslationSource` este folosit de fluxurile DeepL și Google. Textul complet deja curățat este preferat; când acesta pare să conțină cel puțin două indicii clare de chrome al paginii (publicitate, navigare sau rețele sociale), aplicația reîncarcă pagina și folosește extractorul existent (`article`/`main`), cu fallback la textul RSS normalizat dacă pagina nu poate fi citită. Au fost corectate expresiile regulate care nu eliminau efectiv etichetele de navigare/subsol și au fost adăugate tăieri controlate pentru boilerplate GSMArena, inclusiv comentarii, oferte afiliate și „Adăugați ca sursă preferată”. Curățarea se aplică acum și textului păstrat local înainte de afișarea în lista principală și în cititorul Orizont; titlul repetat și metadatele „Source” sunt eliminate când titlul articolului este cunoscut. A fost corectată și expresia care elimina accidental litera finală `t` din cuvinte înaintea unei linii noi. Originalul articolului rămâne neschimbat.
- Teste automate: build Release reușit cu 0 erori; CoreSmoke trecut cu 110 verificări, inclusiv fallbackul, reextracția pentru chrome, eliminarea boilerplate-ului inline, curățarea cache-ului local și păstrarea literelor finale; LocalizationSmoke trecut cu 1.184 resurse și 1.103 referințe UI; eSpeakSmoke trecut cu 132 voci și 104 variante; `verify-localization.ps1 -RequireComplete`, verificatoarele ghidurilor/codării și `git diff --check` au trecut. NU1900 rămâne avertismentul de acces la indexul de audit NuGet.
- Verificare manuală rămasă: o traducere reală DeepL și Google cu JAWS/NVDA, pentru confirmarea că textul rezultat nu mai include chrome atunci când pagina permite extracția; nu s-au folosit date remote și nu s-a creat distribuție.
- Executabil local de test (framework-dependent; necesită .NET 8 Desktop Runtime): `bin/Release/net8.0-windows10.0.17763.0/Orizont.exe`.

## 2026-09-15 — Confirmare manuală DeepL după curățarea sursei

- Utilizatorul a testat un articol GSMArena prin DeepL și confirmă că rezultatul conține corpul articolului fără reclame, meniuri, comentarii sau oferta afiliată. Eticheta „Sursă (în franceză)” rămâne conținut editorial al articolului, nu chrome de pagină.
- Footerul de atribuire Orizont RSS, nota „Traducere automată realizată prin DeepL.” și URL-ul sursei originale sunt afișate corect.
- Nu au fost modificate codul, feedurile, setările, istoricul, NewsBlur, GitHub sau distribuțiile în această confirmare manuală.

## 2026-09-15 — Confirmare manuală a curățării în cititorul Orizont

- Utilizatorul a verificat un articol Oppo/GSMArena direct în cititorul Orizont, fără traducere. Rezultatul conține numai titlul/metadata de atribuire și corpul articolului; titlul duplicat, autorul/data/categoria, meniurile, reclamele și metadatele „Source” nu mai apar.
- Footerul „Conținut preluat prin Orizont RSS” și URL-ul sursei originale sunt păstrate corect.
- Confirmarea acoperă cititorul original; nu au fost modificate codul, feedurile, setările, istoricul, NewsBlur, GitHub sau distribuțiile în această etapă.

## 2026-09-15 — Marcatori de extracție pentru toate limbile interfeței

- Cerință acceptată: filtrele textuale de chrome să nu fie limitate la română, deoarece articolele pot conține meniuri și boilerplate în limba sursei.
- Modificări: extractorul include acum marcatori de publicitate, comentarii, oferte afiliate, surse preferate și blocuri editoriale pentru română, engleză, germană, spaniolă, franceză, portugheză, maghiară și italiană. Detectarea conținutului suspect pentru reîncărcare folosește aceeași familie extinsă de indicii. Curățarea structurală HTML rămâne independentă de limbă.
- Verificări: CoreSmoke trecut cu 116 verificări, inclusiv câte un caz pentru fiecare limbă secundară; build Release fără erori; LocalizationSmoke 1.184 resurse și 1.103 referințe UI; eSpeakSmoke 132 voci și 104 variante; verificatoarele localizării, ghidurilor și codării au trecut. NU1900 rămâne avertismentul de acces la indexul de audit NuGet.
- Nu s-au modificat feedurile, setările, istoricul, NewsBlur, GitHub sau distribuțiile. Executabilul local de test rămâne `bin/Release/net8.0-windows10.0.17763.0/Orizont.exe`.
## 2026-09-16 — Intenție planificată: autoetichetarea articolelor după cuvinte-cheie

- Cerință discutată și consemnată ca idee pentru o etapă ulterioară: articolele să poată primi automat etichete existente pe baza unor cuvinte-cheie sau expresii configurate de utilizator.
- Direcție propusă: reguli opt-in per etichetă, potrivire în titlu/descriere/conținut, ignorarea diferențelor de majuscule și normalizarea diacriticelor, cu previzualizare și confirmare înainte de aplicare pentru a proteja etichetarea existentă.
- Stare: doar intenție documentată; nu s-a modificat codul, interfața, baza locală, feedurile, articolele, setările, NewsBlur, GitHub sau distribuțiile și nu s-au rulat teste ori builduri.

## 2026-09-16 — Diagnostic read-only pentru cinci feeduri fără asociere NewsBlur

- Scop: investigarea motivului pentru care cinci feeduri locale nu apar ca abonamente asociate în NewsBlur, fără a porni sincronizări și fără a modifica date remote.
- Dovezi locale: profilul conține 84 de feeduri; 79 au `NewsBlurFeedId`, iar exact 5 nu au identificator și păstrează `NewsBlurPendingLocalMetadataSync=true`: Biziday, zoso.ro, descopera.ro - Articole Stiri, VICE și Mediafax -. Toate au `ConsecutiveFailures=0`; patru au articole primite la actualizarea locală din 16 septembrie, iar VICE are zero articole.
- Cauză probabilă: `AddFeedAsync` consideră suficient răspunsul HTTP 2xx fără erori, dar nu extrage un eventual identificator returnat și nu confirmă printr-un snapshot ulterior că NewsBlur a creat abonamentul. Asocierea locală se face numai dacă adresa reapare ulterior în OPML/feed-index. `FeedKey` nu echivalează aliasuri de host sau căi canonice (de exemplu `www.zoso.ro` versus `zoso.ro`).
- Indicii de adresă: cele cinci adrese locale folosesc forma `http://`; zoso are o adresă publică actuală fără `www`, iar VICE folosește în surse publice un flux `/en/feed/`, ceea ce sugerează că `/ro/rss` este vechi. Biziday și Descopera redirecționează către HTTPS; Mediafax a răspuns local cu RSS valid. Acestea sunt indicii, nu confirmări ale răspunsului contului NewsBlur.
- Limită: nu s-a folosit sesiunea NewsBlur și nu s-au retransmis feedurile, deoarece aceasta ar putea crea duplicate sau modifica abonamentele. Următorul pas sigur este o verificare explicită a răspunsului `add_url`/snapshot și a adreselor canonice, după aprobarea utilizatorului.
- Verificări: citirea și sumarizarea `feeds.json`, inspecția codului de sincronizare și teste HTTP read-only pentru adresele publice; nu s-au rulat builduri și nu s-au modificat codul, setările, feedurile, articolele, NewsBlur, GitHub sau distribuțiile.

## 2026-09-16 — Ordine alfabetică și navigare rapidă în lista Feeduri

- Cerință: feedurile să fie afișate într-o ordine inteligibilă și să poată fi găsite prin apăsarea primei litere, ca în Windows Explorer.
- Comportamente protejate: filtrele de folder, selecția multiplă cu Ctrl/Shift, meniul contextual, sincronizarea NewsBlur, lista de articole și navigarea cu săgeți nu au fost schimbate.
- Modificări: `FeedListNavigation.Order` sortează feedurile după nume, apoi folder și URL, iar `FindNextByInitial` caută circular următorul nume care începe cu litera apăsată. `MainWindow` aplică aceeași ordine în lista globală și în agregarea folderelor și interceptează numai literele fără Ctrl/Alt/Windows; la găsire, selecția este mutată și feedul este anunțat în bara de stare. Textul de ajutor pentru listă a fost completat în toate cele opt limbi.
- Fișiere atinse: `FeedListNavigation.cs`, `MainWindow.xaml.cs`, cele opt `Resources/UiStrings*.resx`, `tests/CoreSmoke/Program.cs`, `docs/PROJECT-STATUS.md`, `docs/ROADMAP.md` și `WORKLOG.md`.
- Verificări: build Release reușit cu 0 erori; CoreSmoke trecut cu 121 verificări; LocalizationSmoke trecut cu 1.184 resurse și 1.103 șiruri UI; `verify-localization.ps1 -RequireComplete` fără probleme; `git diff --check` fără erori. Avertismentul NU1900 rămâne indisponibilitatea indexului de audit NuGet. Nu s-au modificat feedurile, articolele, setările, NewsBlur, GitHub sau distribuțiile.
- Verificare manuală necesară: JAWS/NVDA trebuie folosite pentru a confirma focalizarea pe lista Feeduri, apăsarea literelor, revenirea circulară, anunțul feedului și păstrarea selecției multiple când se folosesc Ctrl/Shift.
- Executabil local de test (framework-dependent; necesită .NET 8 Desktop Runtime): `bin/Release/net8.0-windows10.0.17763.0/Orizont.exe`.

## 2026-09-19 — Mod cititor dual (Text clasic și WebReader) în cititorul Orizont

- Cerință implementată: Adăugarea unui mod de vizualizare WebReader (folosind WebView2) în fereastra Cititor Orizont (`ArticleReaderWindow`), alături de modul existent de text simplu accesibil. Utilizatorul poate selecta modul implicit din Setări aplicație și îl poate comuta instantaneu din fereastra Cititor prin tasta `F8` sau din meniul `Cititor`.
- Condiție strictă respectată: Pentru modul WebReader au fost păstrate toate opțiunile din meniul contextual (`ReaderContextMenu` accesibil prin `Shift+F10` sau tasta `Apps`): traducere Google Translate, traducere DeepL, comenzi AI (rezumare, traducere, explicare, idei principale, discuție liberă), citire vocală cu eSpeak NG/SAPI5 (tasta `F9`), copiere și distribuire pe e-mail / WhatsApp. La apelarea traducerii sau a comenzilor AI, dacă nu este selectat text, întreg textul articolului este trimis automat.
- Comportamente protejate: Modul clasic de text simplu (`TextBox`) rămâne disponibil și complet funcțional ca opțiune selectabilă; comenzile de tastatură existente (`F9`, `F11`, `Escape`, `Ctrl+Alt+...`) rămân intacte. Meniul contextual al browserului Chromium este dezactivat în favoarea meniului accesibil Orizont; linkurile apăsate în WebReader se deschid în browserul prestabilit al sistemului fără a părăsi cititorul.
- Fișiere atinse: `CititorRSS.Jaws.csproj`, `Models/AppSettings.cs`, `Views/ArticleReaderWindow.xaml`, `Views/ArticleReaderWindow.xaml.cs`, `Views/SettingsWindow.xaml`, `Views/SettingsWindow.xaml.cs`, cele opt fișiere `Resources/UiStrings*.resx`, `docs/PROJECT-STATUS.md` și `WORKLOG.md`.
- Teste rulate: `dotnet build CititorRSS.Jaws.csproj -c Release` (0 erori, 0 avertismente); `CoreSmoke` trecut cu 62 verificări; `tools/verify-text-encoding.ps1` fără erori de mojibake (0 pe toate fișierele); `git diff --check` fără erori.
- Executabil local de test (framework-dependent; necesită .NET 8 Desktop Runtime și WebView2 Runtime): `bin/Release/net8.0-windows10.0.17763.0/Orizont.exe`.
- Verificare manuală: Utilizatorul a testat noul mod WebReader și a confirmat funcționarea și utilitatea acestuia ca alternativă de citire în cititorul Orizont.
- Nu s-a creat distribuție și nu s-au modificat datele utilizatorului.

## 2026-09-26 — Transfer OpenAI multifurnizor în versiunea de lucru

- Scop: transferarea funcțiilor OpenAI validate în copia izolată `Orizont RSS-experiment-ai-providers` către versiunea de lucru, la cererea expresă a utilizatorului. Utilizatorul a confirmat că OpenAI funcționează impecabil în experiment înaintea transferului.
- Modificări: furnizor implicit Gemini/OpenAI în Setări AI; configurare și păstrare separată a cheii OpenAI, model editabil și descoperire de modele text prin endpointul `/v1/models`; rutare a rezumatului, traducerii, explicației, punctelor principale, întrebării libere și continuării conversației prin adaptorul comun. OpenAI folosește Responses API cu `store=false`, link direct pentru gestionarea cheii și mesaje pentru erori de autentificare/cotă. Întrebările AI trimit textul articolului doar la comanda utilizatorului.
- Securitate și compatibilitate: Gemini rămâne implicit pentru setările implicite/profilurile existente; cheia este păstrată prin mecanismul local `SecretProtector`, nu se copiază calea de date izolată din experiment, iar cheile Gemini/OpenAI nu sunt incluse în backup. Restaurarea păstrează furnizorul/modelul și cheile locale. Setările, numele accesibile și mesajele sunt traduse în toate cele opt limbi.
- Fișiere OpenAI noi: `Services/Ai/AiProviderIds.cs`, `Services/Ai/AiProviderService.cs`, `Services/Ai/OpenAiConnection.cs`, `tests/OpenAiSmoke/` și extensii în setări, backup, ferestrele AI, cititorul principal/Orizont, resurse, documentație și checklistul manual. Modificările locale anterioare din checkout au fost păstrate.
- Verificări: OpenAiSmoke 17/17; CoreSmoke 103; RulesSmoke 42; ShortcutsSmoke 95; ScaleSmoke 12 pentru 50.000 articole sintetice; EspeakSmoke trecut; LocalizationSmoke 1.374 resurse și 1.253 șiruri UI în opt limbi; `verify-localization.ps1 -RequireComplete` fără chei lipsă, duplicate, mojibake ori erori de formatare; `verify-text-encoding.ps1` cu 0 mojibake; `git diff --check` fără erori de spațiere.
- Build permanent: `dotnet build CititorRSS.Jaws.csproj -c Release` reușit, 0 erori. Au rămas două avertismente NU1900 din cauza indisponibilității temporare a indexului online de audit NuGet; buildul a produs executabilul `bin/Release/net8.0-windows10.0.17763.0/Orizont.exe`.
- La momentul integrării, confirmarea manuală pe versiunea stabilă era încă în așteptare; vezi înregistrarea ulterioară de mai jos. Cititorul de ecran folosit nu a fost precizat, așadar nu se atribuie verificării o validare JAWS/NVDA.
- Selectorul temporar de furnizor pentru o singură conversație, propus în planul inițial, nu este în acest transfer. Nu s-a creat distribuție, nu s-a publicat nimic și nu s-au folosit chei API/profilul personal pentru teste reale.

## 2026-09-26 — Confirmare manuală OpenAI în versiunea de lucru

- Utilizatorul a verificat funcțiile OpenAI după transferul în versiunea de lucru și a confirmat: „merge foarte bine, ca și în teste”. Se consemnează ca validare manuală funcțională a integrării transferate.
- Utilizatorul nu a precizat ce cititor de ecran a folosit; nu se marchează separat ca verificare JAWS sau NVDA și nu se extinde la alte ecrane ori combinații netestate explicit.
- Doar documentare: nu s-a modificat codul, nu s-au relansat testele/buildul și nu s-a creat ori publicat o distribuție.

## 2026-09-26 — Mistral integrat în versiunea locală pentru testare

- Scop: continuarea planului de furnizori AI după confirmarea OpenAI. S-a adăugat Mistral incremental, păstrând Gemini implicit și integrările Gemini/OpenAI existente.
- Configurare: selector Gemini/OpenAI/Mistral; cheie Mistral distinctă, protejată local; model separat (`mistral-small-latest` inițial); bifa pentru furnizor implicit; buton direct spre `https://console.mistral.ai/api-keys/`. Mesajul explică trimiterea articolului doar după comanda AI și posibilele cote/costuri.
- API: testarea cheii folosește `GET https://api.mistral.ai/v1/models`, selectând modelele cu `completion_chat=true`, fără a trimite articol. Generarea și continuarea conversației folosesc `POST /v1/chat/completions`. Mesajele de eroare limitează detaliile și redactează cheia. Apelurile AI din lista principală și Cititor Orizont folosesc setările Mistral; conversația capturează modelul selectat. Cheia nu se include în backup, iar restaurarea păstrează cheia și activarea locale.
- Localizare actualizată în opt limbi. `LocalizationSmoke`: 1.382 resurse și 1.261 șiruri UI; `verify-localization.ps1 -RequireComplete`: zero chei lipsă/extra/duplicate, zero șiruri goale, erori de formatare/termeni/structură, mojibake sau chei vechi.
- Smoke testul furnizorilor AI a fost adăugat și în GitHub Actions ca `AiProviderSmoke`; rulează numai cu HTTP-uri simulate, fără chei sau apeluri externe.
- Verificări: `tests/OpenAiSmoke` (raportează `AiProviderSmoke`) 31 verificări, inclusiv model-list filtering, rutare, cererea de chat, cheia bearer, eroare redactată și excluderea cheii din backup; `CoreSmoke` 103/103; `RulesSmoke` 42/42; `ShortcutsSmoke` 95/95; `ScaleSmoke` 12 verificări/50.000 articole sintetice; `EspeakSmoke` trecut; `verify-text-encoding.ps1` zero mojibake; `git diff --check` fără erori de spațiere. Build Release reușit, zero erori și două avertismente NU1900 deoarece indexul de audit NuGet nu a răspuns.
- Executabil local de test, în locația permanentă: `bin/Release/net8.0-windows10.0.17763.0/Orizont.exe`.
- Nu a fost folosită cheie Mistral reală și nu a fost apelat un API real. Rămân testarea de către utilizator a cheii/conexiunii, a acțiunilor/continuării, persistenței furnizorului implicit și a focalizării/anunțurilor cu JAWS sau NVDA. Viabilitatea Mistral nu este încă confirmată. După confirmare se poate continua cu DeepSeek. Fără distribuție, release, push sau modificarea datelor utilizatorului.

## 2026-09-27 — DeepSeek integrat în versiunea locală pentru testare

- Confirmare anterioară: utilizatorul a răspuns „da, e bine” la verificarea Mistral. Se notează că Mistral este în regulă pentru testarea făcută de utilizator; cititorul de ecran și setul exact de scenarii nu au fost precizate.
- Scop: continuarea planului aprobat de furnizori AI, fără modificarea comportamentului Gemini/OpenAI/Mistral și păstrând Gemini ca implicit.
- Funcții: DeepSeek este inclus în selector, rutarea tuturor acțiunilor AI și continuarea conversației în lista principală și Cititor Orizont. Are cheie separată, protejată local; model separat cu `deepseek-flash` inițial; testul conexiunii actualizează lista modelelor disponibile și nu trimite articolul; butonul de cheie deschide `https://platform.deepseek.com/api_keys`.
- API conform documentației oficiale: `GET https://api.deepseek.com/models` pentru enumerare și `POST https://api.deepseek.com/chat/completions` pentru generare; cererea nu folosește streaming și trimite instrucțiunile ca mesaj system, iar conținutul articolului numai după o comandă AI a utilizatorului. Sunt utilizate identificatoare actuale precum `deepseek-flash` și `deepseek-v4-pro`. Erorile limitează detaliile și redactează cheia.
- Protecții: cheia și bifa de activare sunt excluse din backup; restaurarea păstrează credentialele locale și modelul DeepSeek al acestui calculator. Nicio cheie reală nu a fost folosită și nu s-a apelat API-ul real.
- Localizare/documentație: etichetele accesibile DeepSeek reutilizează șirurile Mistral localizate, înlocuind numai numele furnizorului. `docs/PROJECT-STATUS.md`, `docs/ROADMAP.md` și checklistul manual au fost actualizate.
- Verificări: `AiProviderSmoke` 47/47 cu HTTP simulat, `CoreSmoke` 103/103, `LocalizationSmoke` 1.382 resurse/1.261 șiruri UI pentru ro-RO și șapte culturi, `verify-localization.ps1 -RequireComplete` fără erori și `verify-text-encoding.ps1` fără mojibake. `git diff --check` fără erori de spațiere; doar avertismentele informative existente LF→CRLF.
- Build permanent: `dotnet build CititorRSS.Jaws.csproj -c Release` reușit, 0 erori; două avertismente NU1900 deoarece indexul de audit NuGet nu a răspuns. Executabil: `bin/Release/net8.0-windows10.0.17763.0/Orizont.exe`.
- Confirmare utilizator după transfer: „merge foarte bine și DeepSeek”. Aceasta confirmă funcționarea în testarea utilizatorului; nu precizează setarea implicită, fiecare acțiune sau verificarea cu JAWS/NVDA. Nu s-a creat distribuție, release sau push și nu s-au modificat datele/feedurile utilizatorului.

## 2026-09-27 — Footerul de proveniență adăugat distribuirii AI

- Cauză identificată: e-mailul/WhatsApp din `AiResponseWindow` construiau documentul separat și omiteau footerul deja folosit de distribuirea directă a articolelor și de fereastra traducerii Google.
- Remediere: footerul cu mențiunea Orizont RSS și sursa originală este inclus în documentul AI copiat/exportat și în distribuirea prin e-mail/WhatsApp. Pentru comanda AI „Traducere”, nota „Traducere automată realizată prin {furnizor}” este adăugată. Limitele URI păstrează footerul; când conținutul este scurtat, documentul complet este copiat în clipboard. Sursa afișată în metadatele documentului rămâne și în footer pentru transparență.
- Comportamente protejate: traducerea directă DeepL/Google, distribuirea obișnuită a articolelor, furnizorii AI și conținutul original nu au fost schimbate. Nu au fost folosite chei API reale în această intervenție și nu s-au modificat feeduri, setări sau date personale.
- Fișiere atinse: `Services/Content/ArticleSharing.cs`, `MainWindow.xaml.cs`, `Views/ArticleReaderWindow.xaml.cs`, `Views/AiResponseWindow.xaml.cs`, `tests/CoreSmoke/Program.cs`, `docs/PROJECT-STATUS.md`, `docs/ROADMAP.md`, `docs/MANUAL-REGRESSION-CHECKLIST.md` și `WORKLOG.md`.
- Verificări: CoreSmoke 107/107; AiProviderSmoke 47/47 cu HTTP simulat; LocalizationSmoke 1.382 resurse și 1.259 șiruri UI pentru ro-RO și cele șapte culturi; validatorul strict al localizării fără erori; `dotnet build CititorRSS.Jaws.csproj -c Release` fără erori (două avertismente NU1900, indexul de audit NuGet indisponibil). Verificarea manuală JAWS/NVDA a distribuirii rămâne în așteptare.
- Executabil local de test, în locația permanentă: `bin/Release/net8.0-windows10.0.17763.0/Orizont.exe`. Fără distribuție, release, push sau modificarea datelor utilizatorului.

## 2026-09-27 — Confirmare manuală a footerului la distribuire

- Utilizatorul a testat executabilul și a confirmat: „da, merge”, referindu-se la footerul cu atribuirea Orizont RSS, traducătorul și sursa.
- Confirmarea închide verificarea funcțională manuală pentru distribuirea testată. Nu au fost precizate canalul exact (e-mail/WhatsApp) sau cititorul de ecran; nu se extinde la o certificare JAWS/NVDA.
- Actualizate numai `docs/PROJECT-STATUS.md`, `docs/ROADMAP.md` și `WORKLOG.md`. Nicio modificare de cod, setări, feeduri ori date; fără build, teste automate, distribuție, release sau push, deoarece intervenția este doar consemnarea confirmării.

## 2026-09-27 — Punctul A08: traducere, export și proveniență unitare

- Introdus `ArticleDistributionContext` cu articol/titlu, text original, text afișat, URL sursă, furnizor și limbă țintă. MainWindow și Cititor Orizont pregătesc traducerea DeepL prin `ArticleTranslationSource`; main DeepL folosește conținutul original, nu un panou care poate deja să afișeze traducerea. Revenirea la textul original/reîncărcarea șterge furnizorul și limba traducerii, evitând atribuirea învechită.
- Distribuirea articolului normal/tradus prin e-mail și WhatsApp, copierea articolului complet, exportul TXT/RTF, traducerea Google și documentul AI folosesc același contract de proveniență. Footerul cu linkul Orizont RSS și sursa originală este păstrat; traducerile arată furnizorul și limba, iar limitarea textului URI lasă footerul complet. Fereastra traducerii Google are buton accesibil de copiere a întregului document cu proveniență.
- Localizare: adăugată fraza care atribuie furnizorul și limba traducerii în ro-RO, en-US, es-ES, fr-FR, de-DE, pt-BR, hu-HU și it-IT.
- Fișiere: context/servicii de partajare și export, porturile de comenzi, MainWindow, Cititor Orizont, fereastra traducerii Google, fereastra răspunsului AI, cele opt resurse, CoreSmoke, WorkflowSmoke și documentația de proiect.
- Verificări: `tools/verify-source.ps1 -Mode Quick -NoRestore` trecut integral: build Release 0 erori (avertisment NU1900 doar pentru indexul de audit NuGet inaccesibil), CoreSmoke 127/127, WorkflowSmoke 125/125, RulesSmoke 42/42, ShortcutsSmoke 95/95, AiProviderSmoke 47/47, LocalizationSmoke 1.390 resurse/1.266 șiruri, eSpeak 132 voci/104 variante; validatorii Quick au trecut. Smoke-urile folosesc date sintetice și nu contactează furnizori, nu folosesc chei API sau profilul personal și nu deschid ferestre vizibile.
- Verificarea manuală cu JAWS/NVDA rămâne necesară pentru panoul principal, Cititor Text/WebReader, fereastra Google, copiere/export și răspuns AI; include un text lung pentru verificarea footerului după scurtare. Executabilul local de test este `bin/Release/net8.0-windows10.0.17763.0/Orizont.exe`. Fără distribuție, release, commit sau push.

## 2026-09-27 — Confirmare manuală JAWS pentru o parte din A08

- Utilizatorul a confirmat că funcționează: copierea traducerii din panoul principal păstrează atribuirea Orizont RSS, furnizorul și limba traducerii și sursa; revenirea la original șterge atribuirea traducerii; butonul de copiere din fereastra rezultatului Google copiază articolul cu footer.
- Această confirmare JAWS se aplică numai celor trei trasee enumerate. Rămân de verificat manual Cititor Text/WebReader, răspunsul AI, exportul TXT/RTF, e-mail/WhatsApp și păstrarea footerului la scurtarea textelor lungi; nu se extinde la NVDA.
- Actualizate numai documentele de progres și checklistul manual. Nu s-a schimbat codul, nu s-au relansat testele/buildul și nu s-a creat distribuție, release, commit sau push; nu s-au modificat datele utilizatorului.

## 2026-09-28 — Confirmarea subsolului în Cititor Orizont

- Utilizatorul a confirmat: „apare subsolul cu linkuri”, în urma verificării funcției de salvare din Cititor Orizont.
- Formatul exportat și modul de citire nu au fost precizate. Confirmarea atestă prezența subsolului, nu validarea ambelor formate TXT/RTF ori a anunțării accesibile a comenzii.
- Actualizate numai `docs/ROADMAP.md`, `docs/PROJECT-STATUS.md`, `docs/MANUAL-REGRESSION-CHECKLIST.md` și `WORKLOG.md`. Fără modificări de cod, teste, build, distribuție, release, commit sau push.

## 2026-09-29 — Confirmarea salvărilor TXT și RTF

- Utilizatorul a confirmat că ambele variante de salvare din Cititor Orizont, TXT și RTF, „se comportă la fel, adică foarte bine”. Confirmarea închide verificarea practică a conținutului exportat pentru ambele formate.
- Modul Text/WebReader și cititorul de ecran nu au fost precizate; nu se deduce din această confirmare că meniurile și anunțurile au fost testate cu JAWS/NVDA.
- Actualizate foaia de parcurs, starea proiectului, checklistul manual și registrul de lucru. Fără modificări de cod, teste, build, distribuție, release, commit sau push.

## 2026-09-29 — Confirmarea anunțurilor barei de stare

- Utilizatorul a confirmat că bara de stare anunță informațiile necesare despre conținutul articolului și alte stări relevante din Cititor Orizont.
- Nu a fost precizat cititorul de ecran sau modul Text/WebReader; consemnarea nu este etichetată drept confirmare JAWS/NVDA.
- Actualizate foaia de parcurs, starea proiectului, checklistul manual și registrul de lucru. Fără modificări de cod, teste, build, distribuție, release, commit sau push.

## 2026-09-29 — Cititor de ecran implicit pentru verificările practice

- Utilizatorul a precizat că folosește în general JAWS 2026 și foarte rar NVDA și a cerut să evităm întrebările repetate despre cititorul folosit.
- Regulă de lucru: tratează JAWS 2026 drept cititor implicit al confirmărilor practice; întreabă doar când distincția contează pentru diagnostic sau când există indiciu că s-a folosit NVDA. Nu extrapola o verificare JAWS la NVDA și nu rescrie retroactiv confirmări istorice fără temei.
- Actualizate `AGENTS.md`, checklistul manual, foaia de parcurs, starea proiectului și registrul de lucru. Fără modificări de cod, teste, build, distribuție, release, commit sau push.

## 2026-09-29 — Punctul 9/A09: protecție pentru cereri Google Translate

- Cauză: Cititor Orizont avea un indicator de cerere în curs, dar nu îl activa; fereastra principală nu împiedica deloc două cereri suprapuse.
- Implementare: poartă atomică comună MainWindow/Cititor Orizont; o activare concurentă este refuzată și anunță starea în curs. Refuzul dialogului de consimțământ anunță anularea și eliberează poarta; după succes/eroare se poate încerca din nou. Aplicația anulează tokenul Google la închidere și la schimbarea articolului selectat; Cititor Orizont folosește tokenul duratei sale de viață și verifică anularea după extragerea textului și după HTTP, fără să afișeze rezultate/erori după închidere. Tokenul este transmis prin `ArticleCommandPorts` către `GoogleTranslateConnection`. Poarta se eliberează înainte de afișarea ferestrei rezultatului, ca citirea ei să nu blocheze o nouă traducere.
- Verificare: `tools/verify-source.ps1 -Mode Quick -NoRestore` a trecut; Release build 0 erori (un avertisment NU1900, indexul online de vulnerabilități NuGet indisponibil), CoreSmoke 127/127, WorkflowSmoke 148/148, RulesSmoke 42/42, ShortcutsSmoke 95/95, AiProviderSmoke 47/47, LocalizationSmoke 1.390 resurse/1.265 referințe pentru opt limbi, eSpeak 132 voci/104 variante; validatoarele Quick au trecut cu zero erori/mojibake. Smoke-urile sunt sintetice, fără rețea Google sau profil personal.
- Risc rămas/verificare practică: testarea JAWS 2026 a anunțului barei de stare, refuzului și încercării duplicate în ambele ferestre, plus închiderea în timpul cererii. Fără distribuție, release, commit sau push.
- Executabil local standard de test: `bin/Release/net8.0-windows10.0.17763.0/Orizont.exe`.

## 2026-09-30 — Amânarea confirmării practice A09 și următorul pas

- Decizie utilizator: sărim momentan peste testul practic JAWS 2026 pentru punctul 9/A09 și continuăm cu următorul punct din foaia de parcurs. A09 rămâne implementat local și verificat automat, dar neînchis până la confirmarea practică ulterioară.
- Următorul punct planificat: punctul 10/A07, localizarea dincolo de catalog — texte dinamice, mesaje de eroare și exporturi în cele opt limbi, cu validare automată separată de revizia lingvistică și testarea JAWS.
- Nicio modificare de cod, test sau build în această actualizare; nicio distribuție, release, commit sau push.

## 2026-09-30 — Punctul A07: localizare dincolo de catalog

- Scanarea țintită a codului a descoperit texte generate de aplicație care nu erau localizate, deși etichetele vizibile obișnuite aveau resurse: metadate/data/feed la exportul TXT/RTF, validarea folderului de export și numele de rezervă al fișierului, lipsa limbii-țintă DeepL, două erori de extragere a conținutului pentru cititor, mesaje de verificare/descărcare a actualizării și nume/erori ale scurtăturii de dezinstalare din instalator.
- Remedieri: mesajele respective folosesc acum resursele UI; exporturile formatează data după cultura interfeței și localizează etichetele „Data publicării” și „Feed”; validările DeepL/export și erorile HTTP ale actualizatorului au text localizat. Pentru păstrarea compatibilității, un răspuns HTTP nereușit la descărcare rămâne `HttpRequestException` cu `StatusCode`, nu este transformat într-o eroare de validare generică. Scurtătura de dezinstalare și eliminarea numelor vechi sunt specifice fiecărei culturi din instalator.
- Resursele au fost completate în toate cele opt limbi. LocalizationSmoke verifică fișierele generate, fallbackul numelui exportat, erorile de validare și erorile HTTP/rețea simulate pentru toate culturile.
- Verificare completă locală: `tools/verify-source.ps1 -Mode Quick -NoRestore` — build Release 0 erori; CoreSmoke 127/127; WorkflowSmoke 148/148; RulesSmoke 42/42; ShortcutsSmoke 95/95; AiProviderSmoke 47/47; LocalizationSmoke 1.419 resurse/1.294 șiruri UI și validare strictă cu zero lipsuri, extra, duplicate, goale, erori de format/termeni/structură, texte românești nemapate, marcatori interni ori mojibake în fiecare cultură; eSpeak 132 voci/104 variante; validatorul de ghiduri/codare/runner a trecut. ScaleSmoke 12/12 pentru 50.000 articole sintetice; `verify-public-pages.ps1` a validat cele 8 pagini, linkurile, SEO, capturile, robots.txt și sitemap.xml. Proiectul instalatorului a fost compilat separat cu 0 erori. `git diff --check` nu a raportat erori de spațiere; au apărut numai avertismentele LF/CRLF deja cunoscute.
- Limite: validatorul nu dovedește naturalețea traducerilor; JAWS 2026 nu a fost rulat de agent în această probă. A07 rămâne deschis până la testul practic țintit cu interfața engleză și revizia lingvistică umană. Mesajele native ale Windows/serviciilor externe pot rămâne în limba furnizorului. NU1900 este avertismentul neblocant pentru indisponibilitatea indexului online NuGet; auditul de vulnerabilități nu este declarat.
- Fără distribuție nouă, release, commit, push, sincronizare NewsBlur, acces la profil sau date personale. Executabilul local de test a fost recompilat în locația standard: `bin/Release/net8.0-windows10.0.17763.0/Orizont.exe`.

## 2026-09-30 — Punctul A11: reper sintetic pentru performanță și clarificarea buildului

- Extins `tests/ScaleSmoke/Program.cs` cu un workload de 24 de articole sintetice a câte 262.144 caractere în ambele câmpuri `Content` și `FullContent`. Măsoară mediana a trei eșantioane pentru căutare locală, serializarea JSON indentată, scrierea snapshotului într-un fișier temporar și înlocuirea lui, export TXT și export RTF. Verifică potrivirile, round-trip-ul complet și prezența URL-ului sursei în exporturi. Folosește un director GUID sub `%TEMP%`, verifică părintele exact înainte de ștergere și nu accesează profilul aplicației, rețeaua ori feedurile reale.
- Rezultat pe mediul disponibil: căutare 64,1 ms; serializare 58,1 ms; scriere + înlocuire snapshot 6,6 ms pentru 16.205.414 bytes; TXT 2,2 ms; RTF 4,8 ms. Sunt trei eșantioane cu mediană, doar reper local; hardware-ul nu a putut fi interogat prin CIM, deci nu sunt praguri universale. Suitea ScaleSmoke: 17 verificări trecute; colecția separată existentă de 50.000 articole se procesează în 1,44 s în aceeași rulare.
- `tools/verify-source.ps1 -Mode Quick -NoRestore` a trecut după modificare: Release build 0 erori; CoreSmoke 127/127; WorkflowSmoke 148/148; RulesSmoke 42/42; ShortcutsSmoke 95/95; AiProviderSmoke 47/47; LocalizationSmoke 1.419 resurse/1.294 șiruri UI, zero probleme structurale în cele opt limbi; eSpeak și validatoarele Quick au trecut. Avertismentul NU1900 este numai imposibilitatea accesării indexului online NuGet pentru datele de vulnerabilitate. Codul aplicației nu a fost optimizat, deoarece testul nu a demonstrat blocaj.
- Limite: `FeedStore` folosește o cale statică în LocalAppData și nu a fost apelat pentru a proteja profilul. Serializarea temporară este reperul motorului JSON, nu o confirmare a durabilității pe disc. Nu s-au măsurat reacția WPF, focusul, tastatura sau JAWS; A11 rămâne deschis pentru acestea.
- Clarificare pentru linkul anterior: `bin\Release\net8.0-windows10.0.17763.0\Orizont.exe` este build framework-dependent; `Orizont.runtimeconfig.json` cere .NET 8 `Microsoft.NETCore.App` și `Microsoft.WindowsDesktop.App`. Folderul conține multe dependențe și, după compilarea instalatorului în aceeași destinație, și fișierele self-contained `OrizontSetup.exe`. Nu este o arhivă portabilă, iar executabilul Orizont nu trebuie recomandat drept gata de rulat fără .NET Desktop Runtime. Această confuzie a fost provocată de prezentarea mea incompletă a linkului. Nu am instalat runtime și nu am creat o distribuție nouă.
- Fără modificări ale feedurilor/setărilor, fără rularea aplicației pe profilul personal, fără distribuție, release, commit sau push. Fișierele atinse: `tests/ScaleSmoke/Program.cs`, `docs/ROADMAP.md`, `docs/PROJECT-STATUS.md`, `docs/MANUAL-REGRESSION-CHECKLIST.md`, `WORKLOG.md`. Nu s-a schimbat codul livrat al aplicației, deci nu s-a creat un executabil nou destinat utilizatorului.

## 2026-09-30 — A11 continuare: măsurarea listei WPF fără profil

- Extins suita existentă `tests/ScaleSmoke` să inițializeze resursele WPF ale aplicației și să aranjeze off-screen lista `Articles` și șablonul său real XAML. A folosit 1.000 de articole sintetice (texte mari la fiecare al 40-lea articol). Nu a afișat fereastra, nu a invocat `Window_Loaded`, nu a citit/scris profilul `LocalAppData`, nu a folosit feeduri sau rețeaua.
- Rezultat: layoutul inițial off-screen 968,9 ms; 5 containere de rând generate din 1.000; `VirtualizingStackPanel=True`, deci rândurile nevizibile nu sunt materializate toate. Rerularea benchmarkului mare a dat mediane 74,4 ms căutare, 91,6 ms serializare, 10,5 ms snapshot la 16.205.415 bytes, 2,1 ms TXT și 4,6 ms RTF; valorile diferă față de prima rulare și nu se declară praguri.
- Verificare: `dotnet run --project tests/ScaleSmoke/ScaleSmoke.csproj -c Release --no-restore` — 19 verificări trecute, 50.000 articole sintetice, fără date personale; proiectul aplicației referențiat a compilat fără erori. Avertismentul NU1900 arată că indexul online NuGet nu a fost accesibil. Prima încercare de compilare a testului s-a oprit din cauza importului lipsă `System.IO`; s-a corectat importul înainte de rularea reușită. Nicio fereastră nu a fost afișată.
- Pentru ca virtualizarea observată să fie protejată contra regresiei, testul a fost întărit cu verificări explicite că există `VirtualizingStackPanel` și că numărul rândurilor materializate este mai mic decât cele 1.000 de articole. Rularea finală a trecut 20/20; layout off-screen 579,0 ms, 5 rânduri materializate. Noile mediane ale testului mare: căutare 79,1 ms, serializare 112,0 ms, snapshot 12,8 ms la 16.205.415 bytes, TXT 1,9 ms, RTF 4,1 ms. Variația între rulări rămâne documentată; nu s-a stabilit prag și nu s-a optimizat cod.
- Limite: măsurarea nu cronometrează fereastra vizibilă și firul de interfață în execuție, filtrarea efectivă din `RefreshArticleList`, focusul, tastele sau anunțurile JAWS. Nu dovedește experiența utilizatorului și nu justifică schimbarea listei. A11 rămâne deschis pentru profil de test separat și probă JAWS; nu s-a modificat `FeedStore` și nu s-a redirecționat profilul Windows.
- Fișiere atinse în această continuare: `tests/ScaleSmoke/ScaleSmoke.csproj`, `tests/ScaleSmoke/Program.cs`, `docs/ROADMAP.md`, `docs/PROJECT-STATUS.md`, `docs/MANUAL-REGRESSION-CHECKLIST.md`, `WORKLOG.md`. Nicio schimbare în codul livrat al aplicației, nicio distribuție, release, commit sau push. Deși proiectul aplicației este referință de compilare pentru test, nu am pornit Orizont și nu ofer `Orizont.exe` drept fișier gata de rulat; rămâne framework-dependent și poate cere runtime-ul .NET 8 Desktop. `git diff --check` a ieșit cu cod 0, numai avertismentele LF/CRLF existente; validatorul de codare a ieșit cu 0 mojibake în fișierele verificate.

## 2026-09-30 — Build local autonom pentru testare

- La cererea utilizatorului de a continua și de a primi o versiune locală de test, am construit în folder izolat `bin/OrizontRSS-Test-1.6.0/`, fără să modific codul aplicației ori să ating buildul mixt din `bin/Release/net8.0-windows10.0.17763.0/` și instalarea existentă.
- Comandă: `dotnet publish .\CititorRSS.Jaws.csproj --configuration Release --runtime win-x64 --self-contained true --output <folderul izolat>`. Publicarea a reușit cu 0 erori; avertismentul NU1900 indică doar că indexul online pentru datele de vulnerabilitate NuGet nu a fost accesibil.
- Verificat: versiunea fișierului `Orizont.exe` este 1.6.0.0; runtimeconfig declară `includedFrameworks` .NET 8.0.31 și Windows Desktop 8.0.31; folderul are 259 fișiere și 179.302.263 bytes. Sunt prezente executabilul, dependențele, catalogul RSS, DLL-ul eSpeak și ghidurile localizate. Hash SHA-256 al executabilului: `E4AE310314FB669677F394E3B271AE5EC9EC44CF5F61B0856B93CF7B52D3211C`.
- Nu am pornit aplicația și nu am accesat profilul/NewsBlur; prin urmare pornirea efectivă și acceptarea JAWS rămân neconfirmate. Testul autonom nu cere runtime-ul .NET instalat, dar folosește profilul și mutexul aplicației curente; utilizatorul trebuie să închidă întâi instanța instalată și să nu mute `Orizont.exe` separat din folder. Copia este doar locală, nu arhivă/distribuție, release sau înlocuitor al instalării.
- `docs/PROJECT-STATUS.md` și `WORKLOG.md` au fost actualizate. Nicio sursă de aplicație, feed, setare sau instalare nu a fost modificată. A11 rămâne deschis pentru profil de test separat și verificarea practică a interfeței/JAWS.

## 2026-10-01 — A02: corectarea stării NewsBlur și verificare periodică live

- Auditul a găsit o inversare la trimiterea citit/necitit: ramura local-changed alegea coada după starea NewsBlur existentă, nu după noua stare locală. S-a introdus `NewsBlurReadStatePolicy` și s-au conectat acțiunile explicite `SendRead`/`SendUnread`; schimbările simultane rămân conflicte, iar o schimbare remote fără modificare locală se aplică local.
- CoreSmoke: 132/132 (5 cazuri noi: local→citit, local→necitit, remote→local, conflict și no-op). WorkflowSmoke: 148/148. Buildul Release autonom și `verify-distribution.ps1` au trecut în locația standard; SHA-256 executabil `E4AE310314FB669677F394E3B271AE5EC9EC44CF5F61B0856B93CF7B52D3211C`, `Orizont.dll` `A32AC27C36E583985F1643590A53BE5DB75B82A404617301F3DB46FD2B5706DC`. `git diff --check` exit 0, cu avertismentele LF/CRLF deja cunoscute. Nu s-a creat distribuție nouă.
- Verificare live cu articolul Bistrițeanul.ro, hash `10307904:f48859`: după marcarea locală ca citit, sincronizarea manuală a raportat o stare trimisă; GET independent în NewsBlur a găsit `read_status=1`. După marcarea locală ca necitit și a doua sincronizare, GET a confirmat `read_status=0`; valoarea locală și reperele au rămas necitite. Aceasta confirmă ambele valori trimise local→remote, nu încă preluarea remote→local live.
- Timer periodic probat fără comandă manuală: activat temporar la minimul UI de 15 minute; evenimentul a apărut la 15:35:51, patru secunde după intervalul din setări. Oglindire NewsBlur: 2 feeduri trimise, 0 eșuate; 0 feeduri importate, fără foldere/metadate/conflicte/dezabonări ori ștergeri remote. 58 feeduri verificate pentru articole; 7 fallback RSS, 7 reușite, 0 erori, 15 articole importate din NewsBlur și 16 articole noi prin RSS. Istoricul UI și scrierile `feeds.json` la 12:35:55Z și 12:36:41Z corespund ciclului automat.
- Restaurare după probă verificată în `settings.json`: auto-sync `False`, interval 30 min, feeds/folders at startup `False`, articles/states at startup `True`. Căutarea temporară a fost ștearsă, filtrul inițial „De citit mai târziu” restabilit. Efect profil: la sincronizarea de pornire din aceeași sesiune, 244 articole au fost importate din NewsBlur; regula existentă de păstrare la 1 zi a șters local 1 articol obișnuit expirat. Favoritele și Mai târziu au fost protejate; nu s-a șters nimic din NewsBlur. La ciclul periodic, 305 expirate au fost ignorate local.
- Rămân: probă live a unei stări modificate direct în NewsBlur și preluate local, al doilea calculator și identificarea celor 2 feeduri cu erori din testul structural anterior. Fără commit, push, instalator sau release.

## 2026-10-01 — A02: probă live NewsBlur → Orizont

- Preflight read-only pe contul `grifnas`: 56 de feeduri remote; ales un articol recent din `adevarul.ro`, inițial necitit atât local cât și în NewsBlur, cu reperele de sincronizare aliniate. Testul s-a oprit dacă această concordanță sau punctul de inițializare al contului nu erau valabile.
- Sesiunea NewsBlur este protejată DPAPI pentru utilizatorul Windows; prima încercare din sandbox cu identitatea `codexsandboxonline` nu a putut-o decripta și nu a modificat date. Proba a fost apoi executată sub profilul Windows autorizat, fără a afișa tokenul sesiunii.
- Starea unui singur articol a fost schimbată temporar remote din necitit în citit. S-a pornit buildul local verificat (SHA-256 `E4AE310314FB669677F394E3B271AE5EC9EC44CF5F61B0856B93CF7B52D3211C`) cu sincronizarea NewsBlur articole/stări la pornire activă; oglindirea structurii, bifa de actualizare RSS independentă la pornire, auto-sync, curățarea automată și verificarea actualizărilor au fost oprite doar pentru test. Ciclul NewsBlur poate totuși încerca RSS ca fallback la erorile unor feeduri; acest traseu nu a fost măsurat separat. Orizont a persistat `IsRead=true`, `NewsBlurLastRead=true` și `NewsBlurLastLocalRead=true` pentru articolul testat.
- Restaurare confirmată: articolul NewsBlur readus la necitit; aplicația închisă; `feeds.json` și `settings.json` restaurate identic prin SHA-256; copiile temporare eliminate. Verificarea de după test arată că Orizont nu rulează și setările inițiale sunt păstrate. Nu s-a atins structura abonamentelor și nu s-a creat distribuție, instalator, commit sau push.
- Rezultat: transferul remote→local este confirmat tehnic în profilul curent. Nu este o probă JAWS și nu înlocuiește verificarea între două calculatoare. Pentru închiderea A02 rămân izolarea celor două erori structurale raportate anterior și proba pe al doilea PC.

## 2026-10-01 — A02: identificarea read-only a neconcordanțelor structurale NewsBlur

- Scop: identificarea celor două feeduri implicate în raportarea istorică a sincronizării structurale, fără modificarea abonamentelor.
- Metodă: citire locală a `feeds.json`/`settings.json` și două comparații API exclusiv GET (`/reader/feeds?flat=true`, `/import/opml_export`) sub profilul Windows care poate decripta DPAPI. Tokenul sesiunii nu a fost afișat sau salvat.
- Rezultat: 58 feeduri locale eligibile; 56 feeduri în indexul NewsBlur; OPML are 57 outline-uri, dar 56 URL-uri unice. Cele 56 ID-uri locale existente corespund unui ID remote și aceleiași adrese; nu există feeduri remote-only. Exact două feeduri locale nu au ID și nu apar remote: `descopera.ro - Articole Stiri` (`http://www.descopera.ro/rss/`) și `Mediafax -` (`http://www.mediafax.ro/rss/economic/`). Pentru ambele există local o intrare a aceleiași mărci pe un URL FeedBurner, asociată deja cu ID NewsBlur. Cele două înregistrări fără ID au actualizare RSS reușită la 1 octombrie, fără erori locale. Este probabilă o nepotrivire între URL-ul local și URL-ul canonic deja asociat, dar echivalența conținutului nu a fost demonstrată.
- Cauză probabilă în integrare: `AddFeedAsync` nu extrage/atașează un ID din răspuns; oglindirea mărește contorul „trimise” după răspuns HTTP 2xx și verificarea câmpului `errors`, fără un GET ulterior de confirmare. De aceea, raportul de trimitere nu dovedește că NewsBlur a creat abonamentul. Mesajele exacte ale operațiilor istorice nu au fost păstrate, deci răspunsul serverului și motivul precis rămân necunoscute. Nu s-au retransmis aceste feeduri.
- Neconcordanță separată: OPML listează o singură adresă Adevărul de două ori, în folderele `Actualitate` și `ziare si reviste`; indexul flat o conține o singură dată. Codul curent deduplică OPML după adresă și păstrează prima înregistrare, astfel că asocierea folderului este ambiguă. Aceasta nu este una dintre cele două adrese locale lipsă.
- Nicio setare, înregistrare locală, articol, abonament NewsBlur sau executabil nu a fost modificat; fără POST, build, distribuție sau publicare. A02 rămâne deschis: trebuie stabilită o regulă sigură pentru asocierea URL-urilor alternative, iar testarea pe un al doilea calculator este în așteptare.

## 2026-10-01 — A02: normalizarea live Descopera, Adevărul și verificarea Mediafax

- Înainte de intervenție: backup local complet `feeds-before.json` și instantanee NewsBlur index/OPML/articole în `%LOCALAPPDATA%\Temp\OrizontRSS-NewsBlur-A02-bfa9e650b3004cf999f92e60bc1ca650`; SHA-256-ul backupului a fost identic cu profilul `feeds.json`. Sesiunea NewsBlur a fost decriptată numai în contextul Windows autorizat; tokenul nu a fost afișat sau scris. Aplicația era închisă.
- Descopera: fluxul actual `https://www.descopera.ro/feed` a fost adăugat în NewsBlur, folderul `diverse`, și confirmat în index/OPML ca ID 533980. A fost eliminat vechiul abonament FeedBurner ID 417812 după verificarea că noul era prezent și vechiul avea 6 articole citite, fără favorite/etichete. În profilul local, feedul activ GUID `249a731e-e957-4aa5-a250-4b3fb162a535` a fost normalizat la URL-ul canonic, asociat cu ID 533980 și marcat `NewsBlurPendingLocalMetadataSync=true`; toate cele 10 articole locale au fost păstrate. Feedul FeedBurner local GUID `91222b14-7aa9-4886-8b3c-0a86b7789f74` a fost eliminat numai după confirmarea că nu avea articole sau stare de automatizare. Backup exact înaintea modificării locale: `feeds-before-local-normalization.json`.
- Adevărul: s-a eliminat numai plasarea feedului ID 142667 din `ziare si reviste`; feedul a rămas în `Actualitate`. Verificarea a confirmat o singură plasare OPML și feedul încă prezent în index.
- Mediafax: fluxul local HTTP și HTTPS a răspuns 200 cu XML RSS. NewsBlur a întors la adăugarea URL-ului actual vechiul FeedBurner ID 1899064, cu `exception_code=553`. S-a încercat înlocuirea controlată: dezabonarea cu folderul l-a mutat la nivel principal; dezabonarea top-level a reușit; reabonarea URL-ului HTTPS actual a reatașat același ID și URL FeedBurner. Feedul a fost mutat înapoi în `Știri generale`. Noul Mediafax nu este în NewsBlur. Cele 6 articole vechi sunt citite, fără favorite și fără etichete. Snapshoturile lor și instantaneele API de dinaintea eliminării sunt păstrate în backup; feedul vechi local și remote au fost păstrate. Nu s-a inventat un URL alternativ.
- Starea finală verificată independent: index NewsBlur=56, OPML=56, fiecare cu 56 URL-uri unice și seturi identice. Local=57 feeduri, 56 comune, un singur local-only (`http://www.mediafax.ro/rss/economic/`, 10 articole), zero remote-only. Descopera este comun și canonic; vechiul Descopera FeedBurner lipsește; Adevărul apare doar în `Actualitate`; Mediafax FeedBurner rămâne comun în `Știri generale`, însă Mediafax Economic actual nu poate fi adăugat prin API.
- Modificări locale: numai `feeds.json` din profil a fost rescris atomic după verificarea draftului; SHA-256 final `517E86FB5FAF3AC707FF0EBE0B4A5841170ADC6D65155554B9B60E29EFE79C49`. Nu s-a modificat codul, nu s-a lansat aplicația și nu s-a creat build/distribuție/release. Executabilul de lucru rămâne 1.6.0 cu SHA-256-ul deja consemnat. A02 rămâne deschis pentru Mediafax și testul pe al doilea PC; structura nu a fost verificată cu JAWS.

## 2026-10-01 — A02: eliminarea intrării Mediafax FeedBurner vechi

- La cererea utilizatorului, am eliminat abonamentul vechi FeedBurner Mediafax ca să nu mai fie confundat cu fluxul actual. Înainte: Orizont era închis, profilul local se potrivea byte-cu-byte cu backupul din `%TEMP%\OrizontRSS-NewsBlur-A02-bfa9e650b3004cf999f92e60bc1ca650`, iar țintele remote erau ID `1899064`, URL `http://feeds.feedburner.com/MediafaxEconomic`, folder OPML `Știri generale`.
- NewsBlur: s-a trimis o singură cerere `/reader/delete_feed` pentru ID-ul exact și folderul verificat. După aceasta, feedul a lipsit atât din index, cât și din OPML; nu s-a încercat din nou adăugarea fluxului actual. Indexul și OPML au câte 55 URL-uri unice. Nu s-a modificat niciun alt abonament.
- Profil local: eliminat numai GUID-ul vechi `fd924734-4597-4cfe-a4ea-f1f2ce194775`, după ce draftul JSON a fost verificat împotriva backupului și înainte de înlocuire. Profilul a trecut de la 57 la 56 feeduri; GUID-ul activ `872b5a42-bc35-4e86-9a3f-8db18486618a`, URL `http://www.mediafax.ro/rss/economic/`, a rămas cu 10 articole. Numărul total local a rămas 674. Fluxul vechi avea zero articole locale și zero istoric de automatizare.
- Verificare finală: 55 URL-uri comune între NewsBlur și profilul local, un singur feed local-only (Mediafax actual), zero remote-only. Backupul dinaintea curățării păstrează cele 57 feeduri locale și cele 6 articole remote vechi, toate citite și fără favorite/etichete; nu au fost șterse din snapshot. Nu s-a modificat codul, nu s-a lansat aplicația, nu s-a rulat JAWS, build sau distribuție; executabilul 1.6.0 existent rămâne neschimbat. A02 rămâne deschis pentru asocierea fluxului Mediafax actual și testul între două calculatoare.
- Documentație sincronizată: `docs/ROADMAP.md`, `docs/PROJECT-STATUS.md`, `docs/ACCEPTANCE-STATUS.md` și acest jurnal.

## 2026-10-01 — A02: reîncercare controlată Mediafax după ștergerea FeedBurner

- Precondiții read-only: intrarea veche 1899064 lipsea din index și OPML; fluxul local actual era singurul Mediafax local, în `Știri generale`, cu 10 articole; URL-ul HTTPS a răspuns HTTP 200 cu `application/rss+xml` și conținut RSS. Aplicația era închisă.
- O singură cerere autentificată `/reader/add_url` pentru `http://www.mediafax.ro/rss/economic/` în `Știri generale` a răspuns `result=ok`, fără `feed_id`, `exception_code` sau `errors`. Verificarea imediată a indexului și OPML-ului nu a găsit URL-ul actual, dar a găsit din nou Mediafax FeedBurner ID 1899064. Deci răspunsul pozitiv nu confirma abonarea URL-ului cerut.
- Am dezabonat imediat numai ID-ul 1899064 din folderul exact observat. Starea remote finală: index=55, OPML=55, câte 55 URL-uri unice, seturi identice; FeedBurner vechi și URL-ul Mediafax actual lipsesc ambele. Profilul local nu a fost modificat în această reîncercare: 56 feeduri, 674 articole, Mediafax actual 10 articole local-only; backupurile rămân intacte.
- Citirea traseului din `MainWindow.xaml.cs`: oglindirea marchează local feedul ca trimis după un POST reușit și setează metadatele în așteptare fără verificare GET a adresei adăugate. La următoarea oglindire manuală, aliasul FeedBurner poate reapărea ca remote-only și poate fi importat ca feed separat. În profilul curent `NewsBlurSyncFeedsAndFoldersAtStartup=false` și `NewsBlurAutoSyncEnabled=false`, deci oglindirea structurală nu se declanșează automat la pornire și nici periodic; sincronizarea articolelor/stărilor la pornire rămâne separată.
- Rezultat și limită: problema nu este doar URL-ul vechi din profil; NewsBlur îl reatașează intern chiar după dezabonare. Următoarea schimbare ar atinge traseul central de oglindire și poate afecta raportarea succesului, importul abonamentelor remote și deduplicarea. Nicio modificare de cod nu s-a făcut încă; necesită avertizare și plan de experiment izolat. Fără build, distribuție sau test JAWS. Documentele active au fost actualizate; API-ul oficial descrie `/reader/add_url` drept adăugarea URL-ului dat, dar comportamentul observat diferă de rezultatul așteptat ([documentația NewsBlur API](https://www.newsblur.com/api)).

## 2026-10-01 — A02: experiment izolat pentru verificarea adreselor NewsBlur

- În copia `Orizont RSS - experiment NewsBlur alias guard`, oglindirea se oprește fără modificări dacă un feed local-only și unul NewsBlur-only au nume normalizate identice, dar URL-uri diferite; la sincronizarea manuală apare un dialog cu perechea de nume/adrese. `AddFeedAsync` citește indexul înainte și după `/reader/add_url`, nu raportează succes decât după confirmarea adresei solicitate, iar un alias nou poate fi eliminat numai dacă este identificat prin ID nou și nume unic exact. Revenirea este confirmată separat în index și OPML, care trebuie să rămână concordante; candidații ambigui nu sunt șterși automat.
- Profilul copiei experimentale este separat la `%LOCALAPPDATA%\OrizontRSS-NewsBlurAliasGuard-Experiment`; datele feedurilor/setărilor, WebView2, diagnosticele, exportul implicit, fișierele vocale temporare și mutexul nu ating profilul instalat. Nu s-a lansat aplicația, nu s-a folosit profilul personal sau contul NewsBlur live și nu s-a schimbat abonament remote.
- `tools/verify-source.ps1 -Mode Quick -NoRestore` a trecut: Release build 0 erori (NU1900 neblocant pentru indexul online de audit NuGet); CoreSmoke 140/140; WorkflowSmoke 148/148; RulesSmoke 42/42; ShortcutsSmoke 95/95; AiProviderSmoke 47/47; LocalizationSmoke 1.425 resurse/1.300 șiruri în opt limbi; eSpeak și validatorii Quick trecuți. Quick nu include ScaleSmoke, installerul sau validarea paginilor publice.
- Executabil de test: `Orizont RSS - experiment NewsBlur alias guard/bin/Release/net8.0-windows10.0.17763.0/Orizont.exe`, cu profil izolat și dependent de .NET 8 Desktop Runtime. Nu este distribuție. Confirmarea reală cu JAWS/NewsBlur rămâne deschisă; codul nu a fost transferat în sursele principale. Executabilul stabil principal nu a fost reconstruit sau modificat.

## 2026-10-01 — A02: promovarea protecției aliasurilor în sursa de lucru

- Promovată din experiment în sursa principală verificarea perechilor local-only/NewsBlur-only cu nume normalizat unic și URL diferit; o pereche suspectă oprește oglindirea înaintea oricărei mutații și, în sincronizarea manuală, anunță dialogul localizat cu numele și ambele adrese.
- `AddFeedAsync` citește indexul NewsBlur înainte și după `/reader/add_url`; succesul și asocierea locală se fac numai după confirmarea URL-ului cerut. Dacă după POST apare un feed greșit nou, codul încearcă revenirea numai când ID-ul este nou și numele normalizat exact este unic; apoi verifică dispariția ID-ului din index, dispariția URL-ului din OPML și concordanța snapshoturilor. Dacă lipsește oricare dovadă sau există ambiguitate, operația eșuează fără ștergere automată suplimentară.
- Adăugate opt verificări CoreSmoke pentru perechi identice/ambigue, echivalența `www`, identificarea aliasului nou, ID preexistent, titluri multiple, titlu apropiat și prioritatea URL-ului exact. Cele șase mesaje noi sunt traduse în toate cele opt fișiere UiStrings.
- `tools/verify-source.ps1 -Mode Quick` a trecut pe sursa principală: Release build 0 erori; CoreSmoke 140; WorkflowSmoke 148; RulesSmoke 42; ShortcutsSmoke 95; AiProviderSmoke 47; LocalizationSmoke 1.425 resurse și 1.300 șiruri UI în opt limbi; eSpeak și validatorii Quick au trecut. NU1900 rămâne avertismentul accesului la indexul vulnerabilităților NuGet; buildul și testele au reușit. `git diff --check` nu a raportat erori de whitespace; avertismentele LF/CRLF sunt conversii de final de linie deja cunoscute.
- Executabilul de test este buildul principal din `bin/Release/net8.0-windows10.0.17763.0/Orizont.exe`; apphost hash-ul rămâne `E4AE310314FB669677F394E3B271AE5EC9EC44CF5F61B0856B93CF7B52D3211C`, iar DLL-ul cu implementarea nouă are SHA-256 `5C9FB0E1240385CDE3379CE876AEC729B24886601C3FB8383AD4C3D4E92F173C`. Nu s-a creat distribuție, installer, release, commit sau push; nu s-a apelat profilul personal ori NewsBlur live și nu s-a folosit JAWS. A02 rămâne deschis pentru verificarea practică și al doilea calculator.

## 2026-10-01 — A08: verificări mailto/WhatsApp și texte lungi

- Păstrate comportamentele de distribuire existente; schimbarea de azi extinde exclusiv testele, fără modificarea codului aplicației sau a limitelor sale.
- Adăugate cinci verificări CoreSmoke pentru encoding/decoding subiectului și corpului mailto, corpului WhatsApp, diacriticelor și caracterelor rezervate URI, normalizarea liniilor și trunchierea articolelor lungi la limitele celor două servicii cu footerul complet păstrat.
- `dotnet run --project tests/CoreSmoke/CoreSmoke.csproj -c Release --no-restore`: **145/145 passed**. Buildul aplicației nu a fost refăcut fiindcă niciun fișier al aplicației nu s-a schimbat; executabilul de test din pasul A02 rămâne identic. Nu s-au lansat aplicații externe, nu s-a folosit profilul personal și nu s-a rulat JAWS. A08 rămâne deschis pentru acceptarea practică.
- Checklist actualizat cu un singur scenariu manual țintit (E9) pentru JAWS 2026 în fereastra principală și Cititor Orizont; nu este necesară trimiterea efectivă a mesajelor.

## 2026-10-01 — eliminarea copiilor locale pre-v1.6.0 și clarificarea stării publicării

- La cererea utilizatorului, eliminate din arborele de lucru notele de versiune 1.5.2, 1.5.3 și 1.5.4 și cele opt manifeste WinGet din directoarele 1.5.3 și 1.5.4; directoarele rămase goale au fost eliminate după verificarea că nu mai conțineau fișiere. Notele și manifestele v1.6.0, sursele ulterioare, tagurile Git și release-urile GitHub au fost păstrate.
- Rescrise README.md, CHANGELOG.md și PUBLICATION.md pentru a distinge release-ul public v1.6.0 de munca ulterioară locală, încă nepublicată; precizat că executabilul local poate păstra FileVersion 1.6.0.0 fără a fi același cu binarul public. Adăugat docs/RELEASE-STATUS.json drept reper canonic și două avertismente vizibile în PROJECT-STATUS.md și ROADMAP.md.
- Adăugat tools/verify-release-consistency.ps1 în verificarea Quick/Full și două verificări în testul runnerului, astfel încât versiunea, linkurile publice, notele, manifeste și eticheta lucrărilor locale nepublicate să fie controlate automat. Validatorul paginilor folosește aceeași versiune canonică din docs/RELEASE-STATUS.json, nu un număr duplicat hardcodat.
- Verificări: validatorul de release consistency trecut; paginile publice 8/8 trecute; ghidurile utilizatorului trecute structural în opt limbi; verify-text-encoding trecut; test-validation-runner 30/30; git diff --check exit 0. Au rămas numai avertismentele cunoscute LF/CRLF. Nu s-a rulat buildul și nu s-a recreat executabilul, fiind o intervenție de documentație/curățare locală; copia de test standard rămâne neschimbată la hash-ul consemnat în intrarea A02 de mai sus. Fără commit, push, distribuție sau release.

## 2026-10-01 — A12: centralizarea acceptărilor și încheierea documentării

- Utilizatorul a confirmat că scenariile cu traduceri și texte lungi au fost verificate în repetate rânduri de-a lungul lucrului la proiect. A08 este acceptat funcțional retrospectiv; nu i se cere reluarea testelor. Nu se atribuie confirmarea de azi unui cititor de ecran, unei date anterioare sau unei combinații exacte de ferestre/acțiuni care nu a fost specificată.
- Registrul de acceptare marchează A08 și A12 închise local și rezumă **8/12 puncte închise**: A10, A01, A03, A05, A04, A06, A08, A12. Rămân deschise A02, A09, A07 și A11, fiecare cu limita/proba restantă specificată. Închiderea A12 este închiderea centralizării documentare, nu certificarea tuturor funcțiilor ori a distribuției publice.
- Aliniate `docs/ROADMAP.md`, `docs/ACCEPTANCE-STATUS.md`, `docs/PROJECT-STATUS.md` și `docs/MANUAL-REGRESSION-CHECKLIST.md`; E9 rămâne procedură de regresie viitoare, nu sarcină curentă.
- Dovezi automate păstrate distinct: CoreSmoke 145/145 după cele cinci verificări A08. Full-ul complet a trecut anterior într-un worktree separat; Quick a trecut ulterior pe sursa principală cu CoreSmoke 140. Full nu a fost repetat după ultimele schimbări. Nu s-au modificat sursele aplicației, profilul sau executabilul și nu s-a făcut build/distribuție. Curățarea Git prin normalizarea `.gitattributes` rămâne necesară, separată și fără termen stabilit.

## 2026-10-02 — Corectarea executabilului local de test pentru A09

- Linkul oferit anterior indica accidental buildul framework-dependent: `Orizont.runtimeconfig.json` cerea `Microsoft.NETCore.App` și `Microsoft.WindowsDesktop.App` instalate. Acel fișier nu era potrivit pentru testul utilizatorului; utilizatorul a fost instruit să nu instaleze runtime-ul solicitat de acel prompt.
- Refăcută publicarea locală autonomă, fără installer/arhivă/distribuție, în locația standard: `dotnet publish CititorRSS.Jaws.csproj -c Release -r win-x64 --self-contained true -o bin\Release\net8.0-windows10.0.17763.0`. Configurația rezultată conține `includedFrameworks` pentru .NET 8.0.31 și WindowsDesktop 8.0.31, iar `coreclr.dll` și `hostfxr.dll` sunt prezente lângă executabil. Publicarea a reușit; NU1900 avertizează separat că indexul online de audit NuGet nu a putut fi accesat în această rulare.
- Executabilul autonom local de test: `bin\Release\net8.0-windows10.0.17763.0\Orizont.exe`. La verificarea artefactului, agentul nu a lansat aplicația, nu a folosit profilul utilizatorului și nu a apelat Google Translate; proba practică ulterioară a utilizatorului este consemnată separat mai jos.

## 2026-10-02 — A09: confirmare practică parțială

- Utilizatorul a confirmat că executabilul autonom local pornește fără solicitarea de runtime .NET. La încercarea de traducere a unui articol, serviciul Google a răspuns că a limitat cererile.
- Rezultatul nu stabilește comportamentul unei a doua cereri simultane și nu confirmă fluxul refuz/reîncercare sau anularea la închiderea ferestrei. Nu se recomandă repetarea cererilor acceptate până la ridicarea limitării serviciului. A09 rămâne deschis.
- Actualizate `docs/ACCEPTANCE-STATUS.md` și hash-ul bibliotecii buildului autonom. Fără schimbări de cod, fără utilizarea profilului local de către agent, fără distribuție, commit sau push.

## 2026-10-02 — Fereastra rezultatului Google Translate

- Utilizatorul a confirmat că o încercare ulterioară a tradus articolul după mesajul temporar de limitare Google; o cerere individuală a reușit, dar testul A09 pentru duplicate/refuz/anulare rămâne incomplet.
- Inspecția țintită a `Views/ArticleTranslationWindow.xaml` și `.xaml.cs` a confirmat că fereastra rezultatului conține titlul, TextBox-ul read-only și butoanele de distribuire/închidere, dar nu are control `StatusBar` sau status text live. Anunțul de finalizare este în ferestrele părinte, nu în fereastra rezultatului; nu este doar o problemă de citire JAWS a unui status bar existent.
- La acel moment nu s-a modificat codul; utilizatorul a aprobat ulterior adăugarea barei și implementarea este consemnată separat mai jos.

## 2026-10-02 — Bară de stare accesibilă în fereastra rezultatului traducerii

- În urma aprobării utilizatorului, adăugat în `Views/ArticleTranslationWindow.xaml` un StatusBar vizibil și live-region. La deschiderea rezultatului, textul localizat anunță finalizarea traducerii, furnizorul și limba rezultatului prin `StatusAnnouncer`; focusul inițial rămâne în TextBox-ul tradus, iar bara nu intră în ordinea Tab.
- Mesajul a fost adăugat în cele opt resurse (`Resources/UiStrings*.resx`). `WorkflowSmoke` verifică mesajul, furnizorul, limba, valorile LiveSetting și faptul că bara nu ia focus. Checklistul manual C9 cere confirmarea vocală JAWS la deschidere și focusul rămas în text; această probă manuală nu a fost încă efectuată.
- Verificări: WorkflowSmoke **150/150**; LocalizationSmoke **1.426 resurse și 1.301 șiruri UI** în opt limbi; `verify-localization.ps1 -RequireComplete` a raportat zero chei lipsă, erori de formatare, mojibake sau diferențe structurale; `verify-text-encoding.ps1` a raportat zero mojibake; `git diff --check` fără erori (rămân avertismentele cunoscute LF/CRLF). Inițial, o publicare peste ieșirea mixtă a păstrat din greșeală runtimeconfig-ul framework-dependent; executabilul nu a fost predat. După curățarea ieșirii generate Release și republicarea explicită, configurația verificată conține `includedFrameworks` .NET 8.0.31 și WindowsDesktop 8.0.31, iar `coreclr.dll`/`hostfxr.dll` sunt prezente. Publicarea a reușit; avertismentul NU1900 indică doar indisponibilitatea indexului online de audit NuGet.
- Executabil autonom de test în locația standard: `bin\Release\net8.0-windows10.0.17763.0\Orizont.exe`, apphost SHA-256 `E4AE310314FB669677F394E3B271AE5EC9EC44CF5F61B0856B93CF7B52D3211C`, `Orizont.dll` SHA-256 `031A6FA0A0889CA859E94220E1B9F60F1DF94418D1AE73369744B778884A8706`. Buildul nu a fost lansat de agent; confirmarea practică JAWS 2026 a barei noi rămâne necesară. Fără installer, arhivă, distribuție, commit sau push.

## 2026-10-02 — Confirmarea JAWS pentru statusul Google Translate

- Utilizatorul confirmă că fereastra rezultatului are bara de stare și că aceasta anunță în JAWS 2026 toate informațiile prevăzute pentru rezultatul Google Translate: finalizarea, furnizorul și limba rezultatului.
- Dovada este limitată la anunțul barei în rezultatul Google Translate. Nu se deduce confirmarea focusului inițial, a ordinii Tab, a rezultatului DeepL sau a testelor pentru cereri simultane, refuz/reîncercare și anulare la închidere. A09 rămâne deschis.
- Actualizate `docs/ACCEPTANCE-STATUS.md`, `docs/PROJECT-STATUS.md`, `docs/ROADMAP.md` și `docs/MANUAL-REGRESSION-CHECKLIST.md`. Doar documentație modificată; fără build nou, distribuție, installer, arhivă, commit sau push.

## 2026-10-03 — Confirmare înainte de închidere în timpul sincronizării

- La Alt+F4/închiderea ferestrei, dacă rulează actualizarea RSS, oglindirea feedurilor/folderelor NewsBlur sau sincronizarea articolelor/stărilor, apare un dialog accesibil care explică efectele. Opțiunea implicită și Escape păstrează aplicația deschisă și lasă sincronizarea să continue. Alegerea explicită „Oprește sincronizarea și închide” anulează tokenurile disponibile, așteaptă terminarea operațiilor și salvarea rezultatelor locale, apoi închide aplicația.
- Cererile NewsBlur care au fost deja acceptate pe server nu pot fi retrase; acest lucru este precizat înainte de confirmare, iar următoarea oglindire va reconcilia starea. Cererile de feeduri/foldere acceptă acum tokenul de anulare; oprirea sincronizării nu inițiază operații compensatorii remote.
- Modificate `MainWindow.xaml.cs`, cele opt resurse `Resources/UiStrings*.resx`, `docs/PROJECT-STATUS.md` și scenariul E6 din `docs/MANUAL-REGRESSION-CHECKLIST.md`. În timpul compilării a fost găsit și eliminat un `catch` preexistent, invalid și fără legătură cu cererea, din `SaveArticleWithFormat`: folosea un `cancellationToken` inexistent și bloca orice build. Tratarea normală a erorilor salvării articolului a rămas intactă.
- Verificări: `CoreSmoke` **145**, `WorkflowSmoke` **150/150**, `LocalizationSmoke` **1.434 resurse și 1.307 șiruri UI** în opt limbi; `verify-localization.ps1 -RequireComplete` fără chei lipsă, duplicat, erori de format sau traduceri românești rămase; `verify-text-encoding.ps1` fără mojibake; `git diff --check` fără erori (doar avertismentele existente LF/CRLF). Publicarea locală autonomă a reușit cu .NET/Windows Desktop 8.0.31 incluse; avertismentul NU1900 indică doar că indexul de audit online NuGet nu a putut fi accesat.
- Executabil autonom de test: `bin\Release\net8.0-windows10.0.17763.0\Orizont.exe`; `Orizont.dll` SHA-256 `88D1908ABD7283E945AEECEC5608E1AF5218566A78479DC86B707E4177DA4D83`. JAWS 2026 nu a fost folosit în această verificare; rămâne proba practică a citirii dialogului, a opțiunii implicite/Escape și a așteptării efective înainte de închidere. Nu s-au pornit sincronizări reale, nu s-a accesat profilul utilizatorului, nu s-a creat installer, arhivă, distribuție, commit sau push.

### Confirmarea practică ulterioară

- La 3 octombrie 2026, utilizatorul a confirmat că funcționalitatea testată de închidere în timpul sincronizării se comportă conform așteptărilor, după verificarea practică solicitată cu JAWS 2026. Marcajul „proba practică rămâne necesară” din înregistrarea inițială este astfel închis pentru scenariul testat.
- Confirmarea nu reprezintă un test al sincronizării reale cu NewsBlur și nu schimbă avertismentul că operațiile deja acceptate de server nu pot fi retrase. Nu s-a recompilat și nu s-a creat o distribuție; s-au actualizat doar documentele.

## 2026-10-08 — Actualizarea PR-ului WinGet la 1.6.1

- Actualizat PR-ul existent [microsoft/winget-pkgs#431971](https://github.com/microsoft/winget-pkgs/pull/431971), fără fuziune: titlul și descrierea indică acum 1.6.1.
- Pe ramura `grifnas:submission/orizont-rss-1.5.3` au fost adăugate cele patru manifeste 1.6.1 (`version`, `installer`, `locale.en-US`, `locale.ro-RO`) în `manifests/g/Grifnas/OrizontRSS/1.6.1/`; folderul 1.6.0 din ramura PR-ului a fost eliminat pentru a păstra o singură versiune în propunere. Manifeste 1.6.1 indică arhiva portabilă x64 publicată și hashul SHA-256 consemnat în release.
- Confirmare GitHub după corecția finală: PR-ul este `open`, `merged: false`, `head_sha: 1a06f15a203c5d82149c8094bd790a364d21b0f8`, cu patru fișiere schimbate. Nu s-a executat fuziunea și nu am activat auto-merge. GitHub a dezactivat automat auto-merge după împingerile anterioare; conversația verificată nu arată o reactivare ulterioară.
- Verificarea automată GitHub pentru commitul final este în curs: CLA a trecut, `01. Pull Request Validation` este în progres, iar verificările `02`–`10` sunt în coadă. La trecerea temporară prin starea cu 1.6.0 și 1.6.1, validatorul a lăsat comentarii/eticheta `Validation-Guide`; folderul final 1.6.0 a fost eliminat, iar manifestul de versiune 1.6.1 a fost verificat și corectat fără spații inițiale. Diferența finală conține numai cele patru manifeste 1.6.1 în același director de versiune. Aprobarea automată Microsoft rămâne în așteptare.
- Intervenția a fost exclusiv în PR-ul remote și în acest registru local; nu s-au recompilat aplicația, creat distribuții, modificat fișierele manifest din sursa locală sau făcut commit/push în repo-ul Orizont RSS.

## 2026-10-09 — Confirmare practică a actualizării 1.6.0 → 1.6.1

- Utilizatorul confirmă că actualizarea instalării existente de la 1.6.0 la 1.6.1 funcționează bine.
- Aceasta confirmă practic traseul real de upgrade și completează dovezile A04. Nu se extinde la instalarea prin WinGet, la instalare curată sau la dezinstalare.
- Numai documentația a fost actualizată: `docs/PROJECT-STATUS.md`, `docs/ACCEPTANCE-STATUS.md` și `WORKLOG.md`. Nu s-au modificat codul, pachetele, instalarea, release-ul sau PR-ul WinGet; nu este necesară recompilarea.

## 2026-10-09 — Stabilirea țintei de pregătire v1.6.2

- Decizia utilizatorului: toate modificările și îmbunătățirile noi ale aplicației se vor versiona și urmări ca parte a pregătirii v1.6.2; v1.6.1 rămâne baseline-ul public.
- Decizia nu autorizează publicarea sau crearea de distribuții, taguri ori release pentru v1.6.2. Follow-up-urile strict necesare pentru publicarea v1.6.1 rămân consemnate separat.
- Actualizate regula permanentă în `AGENTS.md`, direcția din `docs/ROADMAP.md` și starea curentă din `docs/PROJECT-STATUS.md`. Doar documentație; fără schimbări de cod, build, distribuție, tag, release, commit sau push.

## 2026-10-13 — Păstrarea articolelor ieșite din fluxul RSS (pregătire v1.6.2)

- Scop: remedierea problemei 1 din auditul din 13 octombrie 2026 (raport în `C:\Users\grigo\Documents\Claude\Audit Orizont RSS 2026-10-13.md`). `RefreshFeedsViaRssAsync` înlocuia `feed.Articles` cu fereastra curentă a fluxului RSS, așa că articolele ieșite din flux se pierdeau, inclusiv favoritele, „Mai târziu”, etichetele și notițele AI. Erau protejate numai articolele NewsBlur și, cu regula de păstrare activă, favoritele mai vechi decât limita.
- Comportamente protejate, stabilite înainte de modificare: preluarea stării locale (citit, favorit, Mai târziu, etichete, notițe AI, text integral, toate bazele NewsBlur și marcajele automate) în versiunea descărcată; ignorarea articolelor obișnuite expirate când regula de păstrare este activă și numărarea lor în mesaj; păstrarea articolelor NewsBlur; aplicarea regulilor automate numai articolelor nevăzute; numărătoarea „articole noi”; curățarea `ArticleRetention.RemoveExpired` după actualizare; mesajele, sunetele și salvarea neschimbate.
- Fișiere: nou `Services/Rss/ArticleRefreshMerge.cs` (îmbinare testabilă); `MainWindow.xaml.cs` (blocul de îmbinare din `RefreshFeedsViaRssAsync` apelează noua clasă, fără alte schimbări); `tests/CoreSmoke/Program.cs` (12 verificări noi); `CHANGELOG.md`; `docs/PROJECT-STATUS.md`; acest jurnal.
- Teste: pe o copie temporară a sursei, testul nou eșuează pe vechiul comportament (`Eșec: fără regulă de păstrare, favoritul ieșit din fluxul RSS rămâne local`) și trece pe cel nou. Pe sursa principală, `verify-source.ps1 -Mode Quick -NoRestore` a trecut: CoreSmoke 157, WorkflowSmoke 157/157, RulesSmoke 42, ShortcutsSmoke 95, AiProviderSmoke 47, LocalizationSmoke 1.435 resurse și 1.308 șiruri, eSpeak NG 132 voci și 104 variante, plus validatorii Quick. `NU1900` rămâne limitarea cunoscută a auditului online NuGet.
- Executabil de test refăcut autonom cu comanda din `BUILDING.md`: `C:\Users\grigo\Documents\ChatGPT\New project\Orizont RSS\bin\Release\net8.0-windows10.0.17763.0\Orizont.exe`, FileVersion 1.6.1.0, runtime inclus. `Orizont.dll` SHA-256 `343AAF85D088237E82C9C4730B92172D0A242B0A157511BE328EBE8B47656830`; `Orizont.exe` (apphost) are același hash ca înainte, fiindcă codul aplicației este în DLL.
- Pornire verificată pe profilul utilizatorului: titlul „Orizont RSS 1.6.1”, sincronizarea de pornire NewsBlur și RSS s-a desfășurat (54/57 feeduri prin NewsBlur la momentul observat). La prima cerere de închidere a apărut dialogul „Sincronizare în curs”; s-a ales „Rămâi în aplicație și continuă”, iar după terminarea sincronizării aplicația s-a închis normal, cu salvare.
- Efect de urmărit: cu regula de păstrare dezactivată, care este implicită, feedurile acumulează acum tot istoricul primit. Articolele vechi se elimină numai prin regula de păstrare sau prin ștergere manuală. Un feed care își schimbă identificatorii articolelor poate produce dubluri, tratate de comanda existentă de curățare a duplicatelor.
- Rămân de făcut: verificare practică cu JAWS 2026 (lista Articole după actualizare, mesajul final, focalizarea) și observarea pe câteva zile a unui feed fără NewsBlur, cu un articol favorit ieșit din flux. Nu s-a creat distribuție, tag sau release; nu s-a făcut commit sau push.
## 2026-10-13 — Convergența stărilor NewsBlur nu mai este conflict (pregătire v1.6.2)

- Scop: problema 2 din auditul din 13 octombrie 2026. `NewsBlurReadStatePolicy.Decide` raporta conflict și atunci când ambele părți ajunseseră la aceeași valoare (citit pe telefon și în Orizont). Bazele nu se actualizau, deci conflictul se repeta la fiecare sincronizare. O schimbare ulterioară de pe telefon („necitit”) era interpretată drept schimbare locală și retrimisă ca „citit”. Aceeași logică era aplicată favoritelor/Saved Stories și etichetelor. `CoreSmoke` linia 209 verifica explicit acest comportament.
- Comportamente protejate: trimiterea schimbărilor doar locale și actualizarea bazelor numai după confirmarea NewsBlur; preluarea schimbărilor doar remote; amânarea etichetelor pentru articolele nesalvate; trimiterea etichetelor prin star pentru articolele salvate; conflictele reale (valori diferite) păstrate neschimbate și numărate; maparea Saved Stories după `NewsBlurSavedStoryMode`; crearea bazelor pentru articolele fără bază; mesajul final și ordinea comenzilor către NewsBlur.
- Fișiere: `Services/NewsBlur/NewsBlurConnection.cs` (valoarea `AlreadyAligned` și decizia pentru valori egale); nou `Services/NewsBlur/NewsBlurArticleStateReconciler.cs` (blocul de decizie pe articol, mutat din `RunNewsBlurStateSyncAsync` cu aceeași logică, plus convergența pentru citit/favorit/etichete); `MainWindow.xaml.cs` (blocul înlocuit de un apel, `SameTags` mutat în clasa nouă); `tests/CoreSmoke/Program.cs` (testul de la linia 209 corectat, plus un conflict real și 11 verificări noi); `CHANGELOG.md`; `docs/PROJECT-STATUS.md`; acest jurnal.
- Teste: pe o copie temporară, cu vechea regulă testul eșuează la „aceeași schimbare pe ambele părți nu este conflict”. Cu regula corectată doar pentru citit, eșuează la „favoritul pe ambele părți nu raportează conflict”. Cu codul complet trece. Pe sursa principală, `verify-source.ps1 -Mode Quick -NoRestore` a trecut: CoreSmoke 169, WorkflowSmoke 157/157, RulesSmoke 42, ShortcutsSmoke 95, AiProviderSmoke 47, LocalizationSmoke 1.435/1.308, eSpeak NG 132/104 și validatorii Quick. `git diff --check` fără erori.
- Executabil de test refăcut autonom: `C:\Users\grigo\Documents\ChatGPT\New project\Orizont RSS\bin\Release\net8.0-windows10.0.17763.0\Orizont.exe`, FileVersion 1.6.1.0. `Orizont.dll` SHA-256 `4D86CA4C08C79C15B2D8C4091346B36CB0B6E59555812DC829D9F0DF78DC08FB`.
- Aplicația nu a fost pornită după modificare, deoarece pornirea pe profilul utilizatorului declanșează sincronizarea reală NewsBlur. Articolele blocate în „conflict” de vechea regulă se vor debloca la prima sincronizare dacă valorile coincid. Cele deja retrimise greșit nu pot fi corectate retroactiv.
- Rămâne proba practică cu JAWS 2026 și NewsBlur: un articol marcat citit pe ambele părți nu mai apare în numărul de conflicte; apoi, marcat necitit pe telefon, devine necitit în Orizont după sincronizare. Fără distribuție, tag, release, commit sau push.
## 2026-10-13 — Curățarea textului nu mai șterge cuvinte din articole (pregătire v1.6.2)

- Scop: problema 3 din auditul din 13 octombrie 2026. `RssReader.ExtractReadableText` aplica etichetele de reclamă (`InlineAdLabels`) și comentarii (`CommentLabels`) oriunde în text, deci ștergea cuvinte din fraze („La industria de la publicidad...”, „ogni commento”, „Der Kommentar”). `RelatedArticleBlocks` și filtrul „O campanie editorială” tăiau articolul până la final la prima apariție a expresiei, inclusiv în frază. Efectul apare în Cititor Orizont și în sursa trimisă la traducere (`ArticleTranslationSource`).
- Comportamente protejate, reconstituite din jurnalul din 15 septembrie 2026 (GSMArena, marcatori în opt limbi) și transformate în teste, fiindcă testele inițiale de curățare nu mai existau în CoreSmoke: eticheta de reclamă pe linie proprie în cele opt limbi; marcajul `PUBLICITATE` cu majuscule în rând; etichetele de comentarii pe linie proprie; „Comments (N)”; tăierea de la „Related articles” și „Reader comments” (inclusiv după un element inline); oferta afiliată; „Add as a preferred source on Google”; subsolul „O campanie editorială”; contorul de galerie „1 / 5”; codul `googletag` rămas ca text.
- Modificare în `Services/Rss/RssReader.cs`: `AdLabelLines` și `CommentLabels` se aplică numai liniilor care conțin doar eticheta (cu „:” sau „.” opțional); `UppercaseAdLabels` elimină marcajele de reclamă scrise integral cu majuscule și în rând; `RelatedArticleBlocks` taie numai de la un titlu de secțiune aflat singur pe linie, acceptând „Total ...” și „: N” (antetul GSMArena `Total reader comments: 2`); filtrul „O campanie editorială” cere începutul liniei; titlurile `<h1>`–`<h6>` încep pe linie nouă. Celelalte filtre (afiliat, sursă preferată, navigare, `Source (...)`, contor, googletag) sunt neschimbate.
- Teste: 33 de verificări noi în `tests/CoreSmoke/Program.cs` (`RunReadableCleanupSmoke`). Pe codul vechi, toate cazurile de curățare au trecut. Au eșuat cele 10 fraze obișnuite și „Postați comentariul dvs.”, din care vechea regulă lăsa „dvs.”. Pe codul nou trec toate. `verify-source.ps1 -Mode Quick -NoRestore`: CoreSmoke 202, WorkflowSmoke 157/157, RulesSmoke 42, ShortcutsSmoke 95, AiProviderSmoke 47, LocalizationSmoke 1.435/1.308, eSpeak NG 132/104, validatorii Quick; `git diff --check` fără erori.
- Comparație pe pagini reale (copie temporară, fără profil): 12 articole descărcate din fluxurile publice GSMArena, HotNews, El País și Der Spiegel, curățate cu vechiul și noul extractor. HotNews, Der Spiegel și două pagini GSMArena au texte identice. A treia pagină GSMArena pierde doar cuvântul orfan „Total”. La El País rămân întregi două butoane „Ir a los comentarios” în locul fragmentului „Ir a los”. Prima variantă a regulii nu tăia antetul GSMArena „Total reader comments: 2”; regula a fost extinsă și testată înainte de integrare.
- Executabil de test refăcut autonom: `C:\Users\grigo\Documents\ChatGPT\New project\Orizont RSS\bin\Release\net8.0-windows10.0.17763.0\Orizont.exe`, FileVersion 1.6.1.0. `Orizont.dll` SHA-256 `184249F164D2E2D5B120162CB895ED1A7A77C0F79CBE33E9DF4C7C83A125BB37`. Aplicația nu a fost pornită pe profilul utilizatorului.
- Rămâne verificarea practică cu JAWS 2026: un articol GSMArena în Cititor Orizont (fără reclame, comentarii, ofertă afiliată) și un articol în spaniolă sau italiană cu „publicidad”/„commento” în text. Fără distribuție, tag, release, commit sau push.
## 2026-10-13 — Cod mort NewsBlur eliminat; localizarea poziției și a folderului implicit (pregătire v1.6.2)

- Problema 4 din audit: la verificarea dinaintea remedierii s-a constatat că `NewsBlurFeedSnapshotPolicy.FindRemoteForPendingDeletion`, cu potrivire parțială după nume, nu era apelată nicăieri. Dezabonarea reală (`RunNewsBlurFeedSyncAsync`) caută feedul remote numai după ID și adresă exactă, deci riscul descris nu se producea. Constatarea a fost corectată în raportul de audit. La cererea utilizatorului (varianta 1), funcția a fost ștearsă; nicio altă funcție sau test nu depindea de ea.
- Problema 5 din audit: în interfețele străine, `Article.PositionSummary` producea „3 din 50”, iar folderul implicit era afișat ca „Neorganizate” în listă, filtru și dialoguri. Exportul OPML crea un folder „Neorganizate”. Pe parcurs s-a găsit că resursa „Toate folderele” avea valorile trunchiate „A” (en-US, de-DE, pt-BR) și „T” (es-ES, fr-FR): primul element al filtrului de foldere se citea „A”.
- Comportamente protejate: cheia internă „Neorganizate” în date, setări, backup și maparea NewsBlur (`NewsBlurFolderMapping`); afișarea în română neschimbată; navigarea cu litere în filtrul de foldere, pe numele afișat; selecția folderului în dialogul de feed; importul OPML, care pune feedurile de la rădăcină în „Neorganizate”.
- Fișiere: `Services/NewsBlur/NewsBlurConnection.cs` (funcția moartă eliminată; nou `NewsBlurFolderMapping.DisplayName`); `Models/Models.cs` (poziție prin `UiText.Format`; folder afișat tradus în `DisplayName` și `VisualDetails`); `MainWindow.xaml.cs` (filtrul de foldere cu nume tradus și sortat după numele afișat, mesajul de feed duplicat, exportul OPML prin `OpmlExport`); `Views/FeedDialog.xaml.cs` (folder afișat tradus); nou `Services/Rss/OpmlExport.cs`; cele opt `Resources/UiStrings*.resx` (cheile „{0} din {1}” și „Neorganizate”, valorile „Toate folderele” corectate); `tests/CoreSmoke/Program.cs` (15 verificări noi, rulate ultimele pentru că schimbă limba interfeței); `CHANGELOG.md`; `docs/PROJECT-STATUS.md`; acest jurnal.
- Dovada comportamentului vechi: proba pe codul compilat din audit („Unread. Test. 3 din 50”, „folder: Neorganizate” în en-US) și citirea la runtime a resursei „Toate folderele” („A” în en-US și de-DE, „T” în es-ES). Testul OPML nu poate rula pe codul vechi, unde exportul nu era o funcție separată.
- Teste: `verify-source.ps1 -Mode Quick -NoRestore` a trecut: CoreSmoke 217, WorkflowSmoke 157/157, RulesSmoke 42, ShortcutsSmoke 95, AiProviderSmoke 47, LocalizationSmoke 1.437 resurse și 1.310 șiruri, eSpeak NG 132/104; `verify-localization` fără chei lipsă. `git diff --check` fără erori.
- Executabil de test refăcut autonom: `C:\Users\grigo\Documents\ChatGPT\New project\Orizont RSS\bin\Release\net8.0-windows10.0.17763.0\Orizont.exe`, FileVersion 1.6.1.0. `Orizont.dll` SHA-256 `368FC580C176D08A060E8AD8C212A61D9BF85CD3AF2FFFBB9052283B53FF8058`. Aplicația nu a fost pornită pe profilul utilizatorului.
- Rămâne verificarea practică cu JAWS 2026 în interfața engleză: primul element al filtrului („All folders”), folderul „Unorganized”, poziția „N of M” în lista Articole și un export OPML. Traducerile noi nu au revizie de vorbitor nativ (A07 rămâne deschis). Fără distribuție, tag, release, commit sau push.
## 2026-10-13 — eSpeak NG din foldere cu diacritice (pregătire v1.6.2)

- Scop: problema 7 din auditul din 13 octombrie 2026. `espeak_Initialize` primește calea datelor prin marshalling ANSI (`CharSet.Ansi`). Instalatorul pune aplicația în `%LOCALAPPDATA%\Programs`, deci calea conține numele utilizatorului Windows.
- Reproducere înainte de modificare: build-ul EspeakSmoke copiat în trei foldere temporare. „fara-diacritice”: trecut. „cu î”: eșec, eSpeak a raportat `Illegal byte sequence` pentru `...\cu ?\SpeechEngines\eSpeakNG/espeak-ng-data\phontab`. „Frișan ț”: proces oprit cu eroarea 0xC0000005 (exit -1073741819). Codul de pagină ANSI al sistemului de test este 1252. Riscul nu se limitează la ș/ț: orice caracter non-ASCII strică inițializarea.
- Comportamente protejate: căile ASCII sunt transmise neschimbate; vocile, variantele, parametrii, sinteza și redarea nu se schimbă; când motorul nu poate fi inițializat, rămâne traseul existent „indisponibil” (`IsAvailable` fals).
- Fișiere: nou `Services/Speech/NativePath.cs` (`ForAnsiNativeApi`: ASCII neschimbat, altfel numele scurt prin `GetShortPathNameW` dacă este ASCII, altfel `null`); `Services/Speech/EspeakSpeechEngine.cs` (`EnsureNativeInitialized` folosește calea rezolvată și nu apelează motorul pentru `null`); `tests/EspeakSmoke/EspeakSmoke.csproj` și `Program.cs` (aceeași rezolvare, inclusă prin link); `tests/CoreSmoke/Program.cs` (3 verificări noi); `CHANGELOG.md`; `docs/PROJECT-STATUS.md`; acest jurnal.
- Teste: după modificare, EspeakSmoke a trecut în toate cele trei foldere, inclusiv „Frișan ț” (nume scurt `FRIAN~1`). `verify-source.ps1 -Mode Quick -NoRestore`: CoreSmoke 220, WorkflowSmoke 157/157, RulesSmoke 42, ShortcutsSmoke 95, AiProviderSmoke 47, LocalizationSmoke 1.437/1.310, eSpeak NG 132/104 și validatorii Quick. `git diff --check` fără erori.
- Executabil de test refăcut autonom: `C:\Users\grigo\Documents\ChatGPT\New project\Orizont RSS\bin\Release\net8.0-windows10.0.17763.0\Orizont.exe`, FileVersion 1.6.1.0. `Orizont.dll` SHA-256 `78C194DFEE50C50D569A6322DF95D2F109285DA0372DEC5EBC8847AD0193381C`. Aplicația nu a fost pornită pe profilul utilizatorului.
- Limitare: dacă numele 8.3 sunt dezactivate pe volum, eSpeak rămâne indisponibil într-o cale non-ASCII, dar aplicația nu se mai oprește. O soluție completă ar cere activarea codării UTF-8 pentru proces (manifest `activeCodePage`), cu efect asupra întregii aplicații; nu s-a făcut fără acordul utilizatorului.
- Rămâne verificarea practică cu JAWS 2026: citirea cu eSpeak din locația obișnuită (regresie) și, dacă este posibil, dintr-o copie portabilă într-un folder cu diacritice. Fără distribuție, tag, release, commit sau push.
## 2026-10-13 — Volum eSpeak NG mai mare (pregătire v1.6.2)

- Cerere: utilizatorul raportează că vocea eSpeak are un volum destul de scăzut.
- Cauză: setarea „Volum” (0–100) era transmisă direct ca `espeakVOLUME`, al cărui interval este 0–200, cu 100 ca nivel „normal”. Redarea WAV folosea `MediaPlayer.Volume = 1`, fără amplificare. Maximul aplicației era deci nivelul normal eSpeak, mai încet decât vocile SAPI.
- Măsurătoare (vocea `ro`, aceeași frază, aceeași bibliotecă inclusă): eSpeak 100 → vârf 29.843/32.767 (91%), RMS 2.923, 0 eșantioane peste 32.000. 125 → RMS 3.613, 0,01%. 150 → RMS 4.299, 0,03%. 175 → RMS 4.954, 0,07%. 200 → RMS 5.491, 0,10%. Vârfurile sunt limitate intern la circa 32.750, fără tăiere dură. Normalizarea vârfului nu ar fi ajutat, pentru că vârful era deja la 91%.
- Modificare: nou `Services/Speech/EspeakVolume.cs` (`FromSetting`: 0–100 → 0–200, cu limitare); `Services/Speech/EspeakSpeechEngine.cs` folosește maparea la `espeak_SetParameter(2, ...)`. Setările salvate nu se schimbă; la aceeași valoare, vocea eSpeak este de circa două ori mai puternică. Comportamente protejate: SAPI5 și Gemini folosesc în continuare 0–100 direct; viteza, înălțimea, intonația, vocile și variantele eSpeak nu se schimbă.
- Teste: `tests/CoreSmoke/Program.cs` (2 verificări noi pentru mapare și limite). `verify-source.ps1 -Mode Quick -NoRestore`: CoreSmoke 222, WorkflowSmoke 157/157, RulesSmoke 42, ShortcutsSmoke 95, AiProviderSmoke 47, LocalizationSmoke 1.437/1.310, eSpeak NG 132/104 și validatorii Quick. `git diff --check` fără erori.
- Executabil de test refăcut autonom: `C:\Users\grigo\Documents\ChatGPT\New project\Orizont RSS\bin\Release\net8.0-windows10.0.17763.0\Orizont.exe`, FileVersion 1.6.1.0. `Orizont.dll` SHA-256 `93B57345023842E9FBF55997010AC3AF2FC627D2A76B471D9DD4174B202E685D`.
- Rămâne confirmarea auditivă a utilizatorului cu eSpeak, la volumul obișnuit și la un volum redus, inclusiv absența distorsiunilor la variantele Ian/Mike2/Reed. Fără distribuție, tag, release, commit sau push.
- Confirmare practică (13 octombrie 2026): utilizatorul confirmă că vocea eSpeak este acum vizibil mai puternică. Variantele Ian/Mike2/Reed nu au fost confirmate separat.

## 2026-10-13 — Gemini: limită, motivul opririi, model pe sesiune; oprirea cererii AI cu Escape (pregătire v1.6.2)

- Scop: problema 6 din auditul din 13 octombrie 2026. În `Services/Ai/GeminiConnection.cs`: `maxOutputTokens = 2048` (modelele Gemini 2.5 și mai noi consumă din această limită și pentru gândire); `finishReason` nu era citit, iar un răspuns gol era raportat ca „posibil filtrat de regulile de siguranță”; lista modelelor se cerea înaintea fiecărei întrebări; `GenerateAsync` nu accepta anulare; fiecare apel crea un `HttpClient` nou.
- Comportamente protejate: cheia API în antetul `x-goog-api-key`, niciodată în URL; ordinea de preferință a modelelor; temperatura 0,3; testul cheii din Setări (8 secunde, aceleași mesaje); mesajele existente pentru 401/403/429 și pentru lipsa rețelei sau expirarea de 45 de secunde; ceilalți furnizori (OpenAI, Mistral, DeepSeek) cu aceleași cereri; fereastra de răspuns AI, notițele și citirea vocală.
- Modificări: `GeminiConnection` cu client comun injectabil (ca la ceilalți furnizori), `MaximumOutputTokens = 8192`, model păstrat pe sesiune pentru aceeași cheie (se reține doar amprenta SHA-256), alegere nouă o singură dată la 404, `ReadResponseText` public cu explicații pentru `MAX_TOKENS` (textul rămâne, cu notă), filtre de siguranță/`promptFeedback.blockReason` (cu motivul) și `RECITATION`, excluderea părților `thought`, ascunderea cheii din detaliile erorilor, `CancellationToken`. `AiProviderService.GenerateAsync` transmite anularea tuturor furnizorilor. `MainWindow.AskAiAsync` folosește `_aiCancellation`. Escape fără modificatori oprește cererea în curs, după oprirea actualizării feedurilor și înaintea opririi vocii. O a doua cerere în timpul celei curente este refuzată cu anunț. Anularea anunță „Cererea AI a fost oprită”, distinct de expirarea de 45 de secunde. Mesajul de așteptare include „apasă Escape pentru a opri”. Zece chei noi în toate cele opt `Resources/UiStrings*.resx`.
- Fișiere: `Services/Ai/GeminiConnection.cs`, `Services/Ai/AiProviderService.cs`, `MainWindow.xaml.cs`, cele opt resurse, `tests/OpenAiSmoke/Program.cs` (verificări Gemini cu HTTP simulat), `CHANGELOG.md`, `docs/PROJECT-STATUS.md`, acest jurnal.
- Teste: `verify-source.ps1 -Mode Quick -NoRestore`: CoreSmoke 222, WorkflowSmoke 157/157, RulesSmoke 42, ShortcutsSmoke 95, AiProviderSmoke 76 (anterior 47), LocalizationSmoke 1.447 resurse/1.318 șiruri, eSpeak NG 132/104 și validatorii Quick. `git diff --check` fără erori. Testele Gemini nu pot fi rulate pe codul vechi, care nu permitea injectarea clientului HTTP; comportamentul vechi este documentat din cod în raportul de audit.
- Executabil de test refăcut autonom: `C:\Users\grigo\Documents\ChatGPT\New project\Orizont RSS\bin\Release\net8.0-windows10.0.17763.0\Orizont.exe`, FileVersion 1.6.1.0. `Orizont.dll` SHA-256 `9EADA6B9E9DDC5398041FF5B9728205AD3D77EFD96D4DB3AEC3DAB5CFCCC8672`. Nu s-a folosit cheia Gemini a utilizatorului și nu s-a trimis nicio cerere reală.
- Neacoperite în acest pas: oprirea cu Escape în Cititor Orizont și pentru întrebările de continuare din fereastra de răspuns AI, care au propriile taste Escape confirmate anterior. Limita OpenAI (`max_output_tokens = 2048`) nu a fost schimbată.
- Rămâne verificarea practică cu JAWS 2026: o întrebare Gemini reală pe un articol lung; Escape în timpul așteptării, cu anunțul opririi și lista Articole neschimbată; Escape fără cerere AI în curs (comportamentul anterior). Fără distribuție, tag, release, commit sau push.
## 2026-10-13 — Textul integral extras cu SmartReader 0.9.6 (pregătire v1.6.2)

- Cerere: utilizatorul a ales din propunerile auditului extragerea textului integral cu o bibliotecă specializată. Conform regulii 13, înaintea integrării s-a făcut un prototip separat (în afara proiectului), iar riscul dependențelor a fost explicat. Utilizatorul a ales varianta recomandată, SmartReader 0.9.6, cu posibilitatea trecerii ulterioare la o versiune nouă.
- Prototip: 24 de articole reale descărcate din fluxurile publice GSMArena, HotNews, Digi24, Adevărul, G4Media, El País, Der Spiegel, heise, BBC, ANSA, Index.hu și g1 (Le Monde a refuzat accesul, HTTP 402). S-au comparat extractorul existent, SmartReader 0.11.1 și SmartReader 0.9.6. SmartReader elimină meniurile, listele „cele mai citite”, rândurile de autor și butoanele de distribuire. Pe Digi24 extractorul vechi tăia articolul (133 de cuvinte față de 397), iar pe g1 dădea 0 cuvinte (SmartReader: 370 și 900). Frazele reale semnalate ca lipsă la HotNews, BBC, El País și Index.hu au fost căutate individual și sunt prezente. 0.9.6 și 0.11.1 diferă doar prin rânduri goale, cu excepția heise, nerecunoscut de 0.9.6. Varianta „SmartReader plus formatarea HTML existentă” a fost respinsă, pentru că pierdea paragrafele și, pe g1, tot textul.
- Dependențe: 0.11.1 aduce System.Text.Json 10.0.10, care ar fi înlocuit pentru toată aplicația biblioteca JSON a runtime-ului .NET 8, folosită la salvarea feedurilor și setărilor. 0.9.6 aduce System.Text.Json 8.0.5, mai vechi decât runtime-ul. Build-ul autonom conține System.Text.Json 8.0.31, al runtime-ului, deci salvarea datelor nu se schimbă.
- Modificare în `Services/Rss/RssReader.cs`: `LoadReadableContentAsync` folosește URL-ul final și noua metodă `ExtractReadableArticle`. Aceasta încearcă SmartReader pe același text HTML decodat ca până acum (fără schimbare de codare). Acceptă rezultatul numai dacă pagina e lizibilă și are cel puțin 300 de caractere. Textul are un paragraf pe linie, este codat HTML și trece prin `CleanReadableContent` existent. Altfel se folosește extractorul existent, neschimbat. Conținutul fluxurilor RSS nu este atins.
- Alte fișiere: `CititorRSS.Jaws.csproj` (PackageReference SmartReader 0.9.6, cu AngleSharp 1.1.2 tranzitiv); `Licenses/SmartReader/LICENSE` (Apache-2.0) și `Licenses/AngleSharp/LICENSE` (MIT); `THIRD-PARTY-NOTICES.md`; `tools/verify-distribution.ps1` (cere `SmartReader.dll`, `AngleSharp.dll` și cele două licențe); `tests/CoreSmoke/Program.cs` (5 verificări noi); `CHANGELOG.md`; `docs/PROJECT-STATUS.md`; acest jurnal.
- Teste: regresia pe cele 24 de pagini cu codul integrat (`ExtractReadableArticle` față de build-ul anterior) reproduce prototipul; index.hu și heise au text identic cu cel de dinainte, prin rezervă. `dotnet restore -r win-x64` a reușit. `verify-source.ps1 -Mode Quick -NoRestore`: build 0 avertismente/0 erori, CoreSmoke 227, WorkflowSmoke 157/157, RulesSmoke 42, ShortcutsSmoke 95, AiProviderSmoke 76, LocalizationSmoke 1.447/1.318, eSpeak NG 132/104 și validatorii Quick. `git diff --check` fără erori.
- Executabil de test refăcut autonom: `C:\Users\grigo\Documents\ChatGPT\New project\Orizont RSS\bin\Release\net8.0-windows10.0.17763.0\Orizont.exe`, FileVersion 1.6.1.0, cu `SmartReader.dll`, `AngleSharp.dll` și licențele. `Orizont.dll` SHA-256 `5BC12D524C5E7A9D8EADFD0375DDF54A70B9DAB91C5BADF6F0EC6872D773137C`. Aplicația nu a fost pornită pe profilul utilizatorului.
- Observație separată: `THIRD-PARTY-NOTICES.md` nu menționează Microsoft WebView2, folosit deja de WebReader. Nu a fost modificat în acest pas.
- Rămâne proba practică cu JAWS 2026: comanda de aducere a textului complet și Cititor Orizont pe articole Digi24, G4Media și GSMArena; navigarea pe paragrafe; un articol de pe un site cu știri live, unde trebuie folosită rezerva. Fără distribuție, tag, release, commit sau push.
## 2026-10-13 — WebView2 în lista componentelor terțe

- Cerere: utilizatorul a aprobat completarea `THIRD-PARTY-NOTICES.md` cu Microsoft Edge WebView2, observată ca lipsă la integrarea SmartReader.
- Modificări: secțiune nouă pentru Microsoft Edge WebView2 SDK 1.0.2903.40 (bibliotecile SDK și `WebView2Loader.dll` incluse; WebView2 Runtime nu este redistribuit, se folosește cel din Windows); `Licenses/WebView2/LICENSE.txt` și `Licenses/WebView2/NOTICE.txt` copiate din pachetul NuGet folosit de proiect; `tools/verify-distribution.ps1` cere cele două fișiere; `CHANGELOG.md`.
- Verificări: build autonom refăcut în locația standard; fișierele de licență și notificările actualizate sunt prezente în folderul aplicației. `verify-text-encoding` și `verify-release-consistency` au trecut; `git diff --check` fără erori. Fără schimbări de cod.
- Observație: folderul standard de build conține și un subfolder `win-x64` cu copii ale bibliotecilor WebView2, probabil rămas de la o compilare mai veche. Nu a fost șters fără cererea utilizatorului.
## 2026-10-13 — Actualizare paralelă și condiționată a feedurilor (pregătire v1.6.2)

- Cerere: actualizarea mai rapidă a feedurilor, propusă în audit. Conform regulii 15, s-a măsurat înainte de modificare, pe o copie temporară, cu `RssReader.LoadAsync` al aplicației și 39 de fluxuri publice (catalogul demonstrativ și 9 site-uri folosite la testele zilei), fără profilul utilizatorului. Rezultate: succesiv 32–36 s, cu un singur site care nu răspundea (`mindcraftstories.ro`, 21 s); fără acel site, 10,5–10,9 s succesiv și 2,6–2,8 s cu 6 descărcări simultane. 21 din 39 de fluxuri trimit ETag/Last-Modified, iar 19 au răspuns cu 304 la a doua cerere.
- Riscuri explicate și acceptate înainte de implementare (regula 13): mesajele de progres și lista „primele feeduri cu eroare” urmează ordinea terminării; un articol șters local, dar încă publicat în flux, reapare abia când fluxul se schimbă; un feed cu adresă schimbată se descarcă integral.
- Modificări: nou `Services/Rss/FeedDownloadScheduler.cs` (maximum 6 descărcări simultane, 2 pe site; întâi locul pentru site, apoi cel general; erorile păstrate cu `ExceptionDispatchInfo`). `Services/Rss/RssReader.cs`: `LoadIfChangedAsync` trimite `If-None-Match`/`If-Modified-Since`, întoarce `NotModified` la 304 și citește XML-ul cu `ConfigureAwait(false)`, în afara firului interfeței; `LoadAsync` rămâne, ca înveliș; un constructor cu `HttpMessageHandler`, pentru teste. Limita de 30 de secunde acoperă, ca înainte, și conținutul. `Models/Models.cs`: `Feed.RssETag` și `Feed.RssLastModified`; fișierele vechi se încarcă fără ele. `MainWindow.xaml.cs`, în `RefreshFeedsViaRssAsync`: descărcările pornesc în paralel, iar fiecare feed se prelucrează pe firul interfeței în ordinea terminării, cu aceeași îmbinare (`ArticleRefreshMerge`), aceleași reguli, contoare, erori, anulare cu Escape și mesaje. La 304, feedul este marcat reușit fără schimbarea articolelor. Versiunea se reține numai după îmbinarea reușită și se trimite numai dacă feedul are articole. `Edit_Click` șterge versiunea la schimbarea adresei și o restaurează dacă salvarea eșuează.
- Teste: `tests/CoreSmoke/Program.cs` (11 verificări noi: limite generală și pe site, viteză față de succesiv, feed lent prelucrat ultimul, eroare păstrată, anulare, prima descărcare cu versiune, fără antete condiționate fără versiune, 304, antetele trimise, `LoadAsync` neschimbat). `verify-source.ps1 -Mode Quick -NoRestore`: CoreSmoke 238, WorkflowSmoke 157/157, RulesSmoke 42, ShortcutsSmoke 95, AiProviderSmoke 76, LocalizationSmoke 1.447/1.318, eSpeak NG 132/104 și validatorii Quick. ScaleSmoke: 20 verificări, 50.000 de articole sintetice. `git diff --check` fără erori.
- Măsurare cu codul integrat pe 38 de fluxuri reale: vechi succesiv 12,0 s; nou 1,4 s la prima actualizare și 1,0 s la a doua (17 răspunsuri „nimic nou”). Cu site-ul care nu răspunde, totalul este limitat de acel site (21 s), fără să blocheze celelalte.
- Executabil de test refăcut autonom după `dotnet restore -r win-x64` (rularea ScaleSmoke refăcuse restaurarea fără RID, iar prima publicare eșuase cu NETSDK1047): `C:\Users\grigo\Documents\ChatGPT\New project\Orizont RSS\bin\Release\net8.0-windows10.0.17763.0\Orizont.exe`, FileVersion 1.6.1.0, runtime inclus, System.Text.Json 8.0.31. `Orizont.dll` SHA-256 `75AFAFDBB289106E4CEEF650A08CFB97B6B97CA63A489B351EFEC125E96BB20F`. Aplicația nu a fost pornită pe profilul utilizatorului.
- Rămâne verificarea practică cu JAWS 2026: actualizarea tuturor feedurilor (durata, anunțurile de progres, mesajul final), Escape în timpul actualizării, o a doua actualizare imediată, cu durată foarte scurtă, și reacția interfeței în timpul actualizării. Fără distribuție, tag, release, commit sau push.
## 2026-10-13 — Analiză: durata sincronizării NewsBlur (fără modificări)

- Context: utilizatorul actualizează în principal prin NewsBlur; accelerarea RSS ajută doar feedurile trimise la rezerva RSS și utilizatorii fără NewsBlur.
- Constatări din cod (`RunNewsBlurStateSyncAsync`, `NewsBlurConnection.GetStoriesAsync`): feedurile sunt sincronizate succesiv; fiecare apel `GetStoriesAsync` creează un `HttpClientHandler`/`HttpClient` nou, deci o conexiune TLS nouă pentru fiecare feed; paginile cu conținut complet se cer până la cel mai vechi articol local (maximum 5 pe feed, cu 80 ms între pagini), deci, cu istoric păstrat, practic 5 pagini pe feed (până la circa 285 de cereri pentru 57 de feeduri).
- Opțiuni propuse: (1) durata în mesajul final, pentru măsurare; (2) o singură conexiune pentru toată sincronizarea; (3) 2–3 feeduri simultan, cu tratarea limitării NewsBlur; (4) mai puține pagini (schimbă ce stări vechi se sincronizează). Măsurarea directă nu s-a făcut, pentru a nu folosi sesiunea NewsBlur a utilizatorului.
- Decizie (13 octombrie 2026): utilizatorul preferă să lase sincronizarea NewsBlur neschimbată deocamdată. Opțiunile rămân disponibile pentru o etapă ulterioară. Nicio modificare de cod.
## 2026-10-13 — Verificare automată extinsă a traducerilor (LocalizationSmoke)

- Cerere: verificarea localizărilor în toate limbile interfeței, cu teste. Testele existente (inventar, chei, formatare, termeni protejați, mojibake, valori românești identice cu diacritice) nu prinseseră „3 din 50”, „Neorganizate” și „Toate folderele” tradus „A”/„T”.
- Explorare (copie temporară, fără profil): (1) catalog: trunchiere, cuvinte românești rămase, combinații de taste. După eliminarea alarmelor false („Frișan”; „este” comun cu pt/es; numele locale ale tastei Shift/Ctrl), cataloagele curente sunt curate în toate cele șapte limbi; pe resursele `main` (1.6.1) sunt prinse exact cele cinci valori trunchiate. (2) ferestre: toate cele 24 de tipuri `Window` construite cu date de probă (pictograma pusă la adresa `pack://application` a testului, delegați goi, liste cu un element), traduse cu `UiLocalizer.Apply`, cu colectarea titlurilor, antetelor, conținutului, textelor, numelor și ajutorului accesibil, tooltipurilor, elementelor de listă și meniurilor contextuale. Literele â/î au fost excluse din detecție, fiind comune cu franceza/portugheza. Singurul rezultat a fost „Romanian (Română)”, numele limbii în lista limbilor (excepție intenționată).
- Teste permanente în `tests/LocalizationSmoke/Program.cs`: `RunCatalogQualityChecks`, `RunWindowLanguageScan` (fir STA, plus `DisplayName`/`VisualDetails`/`StatusTitlePosition`/`VisualState` ale feedurilor și articolelor în fiecare limbă), `HasRomanianLeftover`, `CollectWindowTexts`, `CreateSample`. `LocalizationSmoke.csproj`: `UseWPF` și pictograma ca resursă legată. Au fost adăugate `using System.IO` și `using System.Net.Http`, eliminate din usings implicite de WPF.
- Validare: cu „Toate folderele” = „A” și „Adaugă feed” lăsat în română în en-US (modificare temporară, restaurată cu `git checkout`), testul a eșuat cu 6 constatări: trunchiere, cuvânt românesc în catalog, titlul FeedDialog și două meniuri MainWindow. Pe sursa curentă testul trece: 10.129 de valori de catalog și 24 de ferestre, cu 5.607 texte în 7 limbi.
- `verify-source.ps1 -Mode Quick -NoRestore` a trecut integral (CoreSmoke 238, WorkflowSmoke 157/157, RulesSmoke 42, ShortcutsSmoke 95, AiProviderSmoke 76, LocalizationSmoke cu verificările noi, eSpeak NG 132/104, validatorii). Codul aplicației nu s-a schimbat. Executabilul autonom a fost republicat după `dotnet restore -r win-x64`, cu același `Orizont.dll` SHA-256 `75AFAFDBB289106E4CEEF650A08CFB97B6B97CA63A489B351EFEC125E96BB20F`.
- Observație minoră, nemodificată: lista limbilor pentru traducere (`GoogleTranslateConnection.SupportedLanguages`) afișează numele în engleză, cu numele nativ, în toate interfețele.
- Documente: `docs/ACCEPTANCE-STATUS.md` (A07 rămâne deschis: proba JAWS în engleză și revizia umană), `docs/PROJECT-STATUS.md`, acest jurnal. Fără distribuție, tag, release, commit sau push.
## 2026-10-13 — Numele limbilor Google Translate traduse în limba interfeței

- Cerere: utilizatorul a cerut traducerea numelor din lista limbilor Google Translate, observată la verificarea localizării; până acum apăreau în engleză în toate interfețele.
- Modificări: `GoogleTranslateLanguage` are acum `Name` (numele românesc, cheie de traducere) și `NativeName`; `DisplayName` este numele tradus urmat de numele nativ între paranteze, fără paranteze când sunt identice („English” în engleză, „Română” în română, „Français” în franceză). Codurile limbilor și setările salvate nu se schimbă. 37 de chei noi în cele opt `Resources/UiStrings*.resx`; „Română” exista deja și a fost refolosită. `tests/LocalizationSmoke/Program.cs`: verificări pentru toate cele 38 de nume în fiecare limbă, plus exemplele „Arabic (العربية)”, „English”, „Arabă (العربية)” și „Română”.
- Teste: `verify-source.ps1 -Mode Quick -NoRestore` a trecut (CoreSmoke 238, WorkflowSmoke 157/157, RulesSmoke 42, ShortcutsSmoke 95, AiProviderSmoke 76, LocalizationSmoke 1.484 resurse/1.318 șiruri, 10.388 de valori de catalog și 24 de ferestre verificate, eSpeak NG 132/104, validatorii). Traducerile numelor de limbi nu au revizie de vorbitor nativ.
- Executabil de test refăcut autonom: `C:\Users\grigo\Documents\ChatGPT\New project\Orizont RSS\bin\Release\net8.0-windows10.0.17763.0\Orizont.exe`. `Orizont.dll` SHA-256 `4690F9B65FFDD0F1AE8867D9DFAE92CE426F99BB30307E0623CF3208CF5E5C32`. Rămâne verificarea practică cu JAWS 2026 a listelor din Setări → Aplicație → Google Translate. Fără distribuție, tag, release sau push.
## 2026-10-14 — Găsirea feedurilor pe un site, etapa 1 (pregătire v1.6.2)

- Cerere: un studiu pentru o căutare mai bună și mai fiabilă a fluxurilor RSS, apoi implementarea recomandării. Studiul este în `C:\Users\grigo\Documents\Claude\Studiu cautare RSS 2026-10-14.md`.
- Constatări (fără modificări): `TopicFeedSearchService.SearchLiveAsync` trimitea termenul ca `url=` la feedsearch.dev (400 pentru „tehnologie”, eroare ascunsă; pentru o adresă, date greșite: alt site, diacritice stricate). `RssReader.DiscoverAsync` folosea expresii regulate, doar tipurile RSS/Atom, și adăuga mereu 8 adrese ghicite, neverificate. Filtrul „Toate categoriile” compara textul românesc cu textul tradus. Pe 26 de adrese reale (știri românești și străine, WordPress, Blogger, YouTube, Reddit, GitHub, Mastodon, Substack, articol, adresă de feed, adresă fără „https://”): metoda veche avea un feed funcțional pentru 21 de adrese, cu 4–9 propuneri moarte fiecare; prototipul, pentru 24.
- Comportamente protejate: aceleași butoane, taste și flux de adăugare (`SelectedFeed`, `DialogResult`) în `DiscoverSiteWindow`; butonul „Verifică feedul selectat” rămâne; `DiscoverTopicWindow` neschimbată, cu excepția filtrului de categorii; adăugarea feedului în fereastra principală nu se schimbă.
- Modificări: nou `Services/Rss/FeedDiscoveryService.cs` (descoperire și verificare automată, descrise în `docs/PROJECT-STATUS.md`); `Services/Rss/RssReader.cs` (`LoadPreviewAsync` și `RssFeedPreview`, cu titlul fluxului; `ParseFeedAsync` întoarce și titlul; `DiscoverAsync` și `Attribute` eliminate); `Models/DiscoveredFeed.cs` (`LatestArticle`, `IsComments`, starea afișată); `Views/DiscoverSiteWindow.xaml(.cs)` (serviciul nou, buton dezactivat în timpul căutării, anulare la închidere, primul rezultat selectat și focalizat, texte noi); `Views/DiscoverTopicWindow.xaml.cs` și `Services/Rss/TopicFeedSearchService.cs` (filtru după cheia categoriei, categorii traduse); 14 chei noi în cele opt resurse (inclusiv cele 6 categorii). În es/fr/de/pt, mesajul a fost aliniat cu numele traduse ale butonului „Adaugă feed verificat”.
- Teste: `tests/CoreSmoke/Program.cs`, 13 verificări noi cu server simulat (feed declarat cu titlu, articole și dată; numai feeduri funcționale; comentarii la final; dublură cu bară finală; adresă de feed; articol; YouTube; Reddit; pagină-listă; adrese uzuale ca rezervă; adresă nevalidă; filtru de categorii). Pe cele 26 de adrese reale, cu serviciul integrat: 24 cu feeduri verificate, de obicei sub 2 secunde, cu numele reale. `verify-source.ps1 -Mode Quick -NoRestore` a trecut (CoreSmoke 251, WorkflowSmoke 157/157, RulesSmoke 42, ShortcutsSmoke 95, AiProviderSmoke 76; LocalizationSmoke: 1.498 resurse, 10.486 de valori și 24 de ferestre verificate; eSpeak NG 132/104; validatorii). `git diff --check` fără erori.
- Executabil de test refăcut autonom: `C:\Users\grigo\Documents\ChatGPT\New project\Orizont RSS\bin\Release\net8.0-windows10.0.17763.0\Orizont.exe`. `Orizont.dll` SHA-256 `B7FE445AC242EF7134A38BDDAF0DA182D43C0BD74606655E5290A1046C8F0E86`. Aplicația nu a fost pornită pe profilul utilizatorului.
- Rămân: verificarea practică cu JAWS 2026 (fereastra „Găsește feeduri pe un site”: anunțul de stare, focalizarea pe primul rezultat, citirea elementelor, adăugarea; filtrul de categorii în altă limbă) și decizia pentru etapa 2 (Feedly). Căutarea după subiect pe internet rămâne nefuncțională până la etapa 2. Fără distribuție, tag, release, commit sau push.
## 2026-10-14 — Căutarea după subiect prin Feedly, etapa 2 (pregătire v1.6.2)

- Cerere: utilizatorul a aprobat etapa 2 din studiul căutării RSS: căutarea după subiect prin Feedly, cu anunț de confidențialitate.
- Comportamente protejate: catalogul local, căutarea în catalog (Enter în câmpul de cuvinte-cheie) și filtrul de categorii; butoanele, tastele și fluxul de adăugare din `DiscoverTopicWindow`; nicio cerere către Feedly fără apăsarea butonului „Caută pe internet”.
- Modificări: `Services/Rss/FeedDiscoveryService.cs`, metoda `SearchTopicAsync`: cererea `https://cloud.feedly.com/v3/search/feeds?query=…&count=20&locale=<limba interfeței>`; sunt folosite numai rezultatele `feed/<adresă http(s)>`; verificare paralelă prin `VerifyAsync`; titlul din Feedly; ordinea relevanței; un domeniu (fără spații, cu punct) trece și prin `DiscoverAsync`, cu feedul site-ului primul; 429 și alte erori HTTP au mesaje clare. `Views/DiscoverTopicWindow.xaml(.cs)`: noul serviciu, anunțul Feedly (prezentare, ajutor buton, stare), primul rezultat selectat și focalizat, anulare la închidere, erorile afișate. `Services/Rss/TopicFeedSearchService.cs`: eliminate `SearchLiveAsync` (feedsearch.dev) și clientul HTTP. `THIRD-PARTY-NOTICES.md`: secțiunea Feedly. Șapte chei noi în cele opt resurse; mesajul de rezultat folosește numele traduse exact ale butonului „Adaugă feed verificat”.
- Teste: `tests/CoreSmoke/Program.cs`, 5 verificări noi cu server simulat (ordine și titluri Feedly, rezultate nefuncționale eliminate, domeniu combinat fără dubluri, 429 explicat, căutare goală respinsă). Probă reală (fără profil): „tehnologie” 6 verificate din 20 propuse (iDevice.ro, Realitatea, Cronica), „astronomie” 15, „jazz” 20, heise.de 15, bbc.co.uk 1 (feed secundar), 2–7 secunde. `verify-source.ps1 -Mode Quick -NoRestore` a trecut (CoreSmoke 256, WorkflowSmoke 157/157, RulesSmoke 42, ShortcutsSmoke 95, AiProviderSmoke 76, LocalizationSmoke 1.505 resurse și 24 de ferestre verificate, eSpeak NG 132/104, validatorii). `git diff --check` fără erori.
- Executabil de test refăcut autonom: `C:\Users\grigo\Documents\ChatGPT\New project\Orizont RSS\bin\Release\net8.0-windows10.0.17763.0\Orizont.exe`. `Orizont.dll` SHA-256 `3C7992D41A46B61382DB871FFBF776C48E3AAE3786892E5DFAE44F3645DAC03A`. Aplicația nu a fost pornită pe profilul utilizatorului.
- Limite: căutarea Feedly fără cont nu este documentată oficial ca API public și se poate schimba sau limita; aplicația afișează atunci eroarea, iar catalogul și descoperirea pe site rămân disponibile. Ghidurile de utilizare în opt limbi nu au fost actualizate în acest pas.
- Rămâne verificarea practică cu JAWS 2026: căutarea pe internet după un subiect și după un domeniu, anunțurile, focalizarea pe primul rezultat și adăugarea. Fără distribuție, tag, release, commit sau push.
## 2026-10-14 — Ghidurile utilizatorului în cele opt limbi (pregătire v1.6.2)

- Cerere: actualizarea ghidurilor utilizatorului în cele opt limbi.
- Constrângere: `tools/verify-user-guides.ps1` cere aceeași structură în toate limbile (ancore, linkuri, taste `<kbd>`, număr de secțiuni și titluri). De aceea au fost modificate numai paragrafe existente, aceleași în fiecare limbă (verificat înainte: aceleași numere de paragrafe în secțiunile atinse).
- Modificări în cele opt fișiere `docs/user-guides/Ghid-utilizator-Orizont-RSS*.html`: secțiunea `feeduri`, paragraful „Descoperirea unor surse noi”, rescris (găsirea pe site, căutarea prin Feedly cu anunțul de confidențialitate, rezultate verificate, focalizarea pe primul rezultat). Completări: `articole` (Cititor Orizont: text fără meniuri, liste laterale și comentarii, cu rezervă); `voce` (volumul eSpeak NG); `ai` (`<kbd>Escape</kbd>` oprește cererea AI, răspuns Gemini tăiat); `date` (export OPML; articolele rămân după ce ies din flux); `stare` (descărcare paralelă și feeduri nemodificate). Numele comenzilor sunt preluate din resursele traduse (de exemplu „Find feeds on a website”, „Buscar fuentes en un sitio web”). Fișierele sunt UTF-8 fără BOM, ca înainte.
- Verificări: `verify-user-guides.ps1` (structură pass în cele șapte limbi traduse, 0 marcaje), `verify-text-encoding.ps1` și `verify-source.ps1 -Mode Quick -NoRestore` au trecut. Fiecare ghid conține textele noi în aceeași măsură. Executabilul autonom a fost republicat; ghidurile actualizate sunt în `bin\Release\net8.0-windows10.0.17763.0\docs\user-guides`.
- Neschimbat intenționat: versiunea „1.6.0” din antetul și subsolul ghidurilor (de actualizat la publicare). Fără revizie de vorbitor nativ. Fără distribuție, tag, release, commit sau push.
## 2026-10-14 — Semnarea digitală: alternative prezentate, propunere aprobată, lucrare amânată

- Cerere: prezentarea alternativelor pentru semnarea digitală a instalatorului (punctul 8 din audit).
- Informații verificate online la 14 octombrie 2026: SignPath Foundation (gratuit pentru proiecte open source; condiții pe signpath.org/terms; editor „SignPath Foundation”; build automat în CI, aprobare manuală, autentificare în doi pași, pagina „Code signing policy”). Certum Open Source Code Signing in the Cloud (49 €, SimplySign; certificatele de semnare valabile cel mult 459 de zile din 27 februarie 2026). Microsoft Store (înregistrare gratuită pentru persoane fizice din 2025; Microsoft semnează pachetele MSIX). Azure Artifact Signing (9,99 $/lună; pentru persoane fizice doar în SUA și Canada). Certificatele OV/EV obișnuite: mai scumpe; EV nu mai oferă reputație SmartScreen imediată.
- Decizia utilizatorului: agreează recomandarea (SignPath; rezervă Certum, după verificarea accesibilității SimplySign cu JAWS; Microsoft Store opțional și separat) și amână lucrarea pentru o dată ulterioară. Nu se începe fără o nouă cerere expresă.
- Consemnat în `docs/ROADMAP.md` (lucrare aprobată și amânată, cu pașii de reluare) și `docs/PROJECT-STATUS.md`. Doar documentație; fără cod, build, distribuție, commit sau push.
## 2026-10-14 — AngleSharp actualizat la 1.7.1, avertisment de securitate (pregătire v1.6.2)

- Cerere: verificarea și, dacă e nevoie, corectarea dependenței AngleSharp, semnalată la construirea altui proiect al utilizatorului.
- Constatare: `dotnet list package --vulnerable --include-transitive` raporta AngleSharp 1.1.2 (adus de SmartReader 0.9.6) cu avertismentul GHSA-pgww-w46g-26qg / CVE-2026-54570, severitate moderată, corectat în 1.5.0. Problema privește HTML-ul serializat de AngleSharp și reinterpretat de un browser (mXSS). Orizont folosește AngleSharp doar pentru citire: SmartReader (`RssReader.ExtractReadableArticle` folosește `TextContent`, apoi îl codifică) și `FeedDiscoveryService` (linkuri spre feeduri); nu afișează HTML serializat de AngleSharp. Riscul practic era mic, dar avertismentul era real.
- Comportamente protejate: extragerea textului integral (SmartReader și extractorul de rezervă) și găsirea feedurilor pe un site.
- Modificări: `CititorRSS.Jaws.csproj`, referință directă `AngleSharp` 1.7.1 (versiunea folosită cu SmartReader 0.9.6 și într-un alt proiect verificat în aceeași zi). `Licenses/AngleSharp/LICENSE` și `THIRD-PARTY-NOTICES.md`: versiunea și anii de copyright (2013 - 2026), conform pachetului; licența rămâne MIT.
- Teste: după restaurarea proiectelor de test (aveau încă 1.1.2 în `project.assets.json`), `verify-source.ps1 -Mode Quick -NoRestore` a trecut (CoreSmoke 256, WorkflowSmoke 157/157, AiProviderSmoke 76, LocalizationSmoke 1.505 resurse, eSpeak NG 132/104, validatorii), 0 avertismente. `dotnet list package --vulnerable` nu mai raportează nimic. `git diff --check` fără erori.
- Executabil de test refăcut autonom: `C:\Users\grigo\Documents\ChatGPT\New project\Orizont RSS\bin\Release\net8.0-windows10.0.17763.0\Orizont.exe`; conține `AngleSharp.dll` 1.7.1.0. `Orizont.dll` SHA-256 `B17CA173C4359D77781458E006AD12658D70EEF07EA3B196C95027182631429C`. Aplicația nu a fost pornită pe profilul utilizatorului.
- Rămâne verificarea practică: textul integral al unui articol în Cititor Orizont și găsirea feedurilor pe un site. Fără distribuție, tag, release, commit sau push.

## 2026-10-15 — Autentificarea în doi pași pe GitHub: consemnată ca îndeplinită

- Cerere: utilizatorul a confirmat că 2FA pentru contul `grifnas` este activat și a cerut consemnarea.
- Modificări: `docs/ROADMAP.md`, secțiunea „Cerință de securitate GitHub” devine „îndeplinită”; `docs/PROJECT-STATUS.md`, intrare nouă; această intrare.
- Cod: neschimbat. Nu s-a verificat contul GitHub din aplicație; confirmarea vine de la utilizator.
- Commituri rămase: la verificare, arborele de lucru era curat și toate cele șapte commituri ale pregătirii v1.6.2 existau deja. Nu a fost nevoie de commituri noi de cod.
- Fără distribuție, tag, release, commit de cod sau push.

## 2026-10-19 — Tasta Application în Cititor Orizont (după publicarea 1.6.2)

- Problemă raportată: în modul text al Cititorului Orizont, tasta Application nu mai deschide meniul contextual.
- Cauză probabilă (din codul, neconfirmată în aplicație): din 3a176e9, `ArticleText_PreviewKeyDown` lăsa tasta Application pe seama ContextMenuService din WPF; Shift+F10 folosea handler-ul explicit.
- Modificare: `Views/ArticleReaderWindow.xaml.cs`: tasta Application trece prin același handler ca Shift+F10 și deschide `ReaderContextMenu`.
- Verificare: `verify-source.ps1 -Mode Quick` a trecut. Executabil de test: `bin\Release\Orizont.exe`, DLL SHA-256 `534C904567F1272B7E369CBB066688B22B97625DF74AB89B21167819CFDE5F51`.
- Rămâne de verificat cu JAWS 2026: tasta Application și Shift+F10 în modul text și în WebReader.
- Commit local, neîmpins; nu este inclus în v1.6.2.

## 2026-10-19 — F9 după traducerea DeepL în Cititor Orizont

- Problemă raportată: după traducere, F9 nu mai pornește citirea vocală.
- Cauză probabilă (din cod, neconfirmată în aplicație): dacă o citire rula deja pe textul original, F9 o întrerupe sau o continuă, în loc să citească textul tradus. Traducerea înlocuia textul fără să oprească citirea.
- Modificare: `Views/ArticleReaderWindow.xaml.cs`: la traducerea DeepL, citirea în curs se oprește înainte de înlocuirea textului.
- Verificare: `verify-source.ps1 -Mode Quick` a trecut. Executabil de test: `bin\Release\Orizont.exe`, DLL SHA-256 `1B2262E7FFBAAD1A0E025A1E7CD5D69AC20EE5B3B47547E87F8E45A01B984D4E`.
- Rămâne de verificat cu JAWS 2026: F9 după traducere, cu și fără o citire în curs.
- Commit local, neîmpins.

## 2026-10-19 — Meniul contextual din Cititorul Orizont (modul text)

- Diagnostic: jurnal temporar (neinclus în commit). În modul text, tasta Application ajungea la aplicație și deschidea meniul, dar meniul se închidea imediat, pentru că meniul nativ al casetei de text îl pornește în paralel. În WebReader, tastele ajung la WebView2, care are propriul meniu.
- Modificare: caseta de text nu mai are `ContextMenu` nativ; meniul se deschide explicit la clic dreapta (`PreviewMouseRightButtonDown`) și la tastele Application și Shift+F10 (`ArticleText_PreviewKeyDown`).
- Test: `WorkflowSmoke` verifică acum deschiderea explicită în locul atașării native; cerința veche a fost înlocuită în mod conștient, cu acordul utilizatorului.
- Verificare: `verify-source.ps1 -Mode Quick` a trecut. Executabil: `bin\Release\Orizont.exe`, DLL SHA-256 `9D8BB7EB679E4024F924F5EA2BF50D2771503436C6CAE8169001631FBCBE99E4`.
- Rămâne de verificat cu JAWS 2026: Application și Shift+F10 în modul text, clic dreapta, și în WebReader.
- Commit local, neîmpins.

## 2026-10-19 — SmartReader reparat și WebReader structurat

- Cerere: WebReader să afișeze articolul structurat de SmartReader (varianta 2, aleasă de utilizator), nu doar paragrafe din text simplu.
- Constatare: SmartReader 0.9.6 arunca intern `MissingMethodException` (`IHtmlCollection.get_Item`) cu AngleSharp 1.7.1, adăugat pe 15 octombrie pentru GHSA-pgww-w46g-26qg. Eroarea era prinsă, deci aplicația folosea în tăcere extractorul vechi, inclusiv în release-ul v1.6.2. Testul existent nu detecta asta, pentru că trecea și prin extractorul vechi.
- Modificări: `CititorRSS.Jaws.csproj` (SmartReader 0.11.1, compilat pentru AngleSharp 1.5.2; AngleSharp rămâne 1.7.1); `Services/Content/ReaderHtmlSanitizer.cs` (nou: păstrează titluri, paragrafe, liste, citate, tabele, linkuri http/https; elimină scripturi, stiluri, imagini, cadre, formulare, atribute); `Services/Rss/RssReader.cs` (`LoadReadableHtmlAsync`, `ExtractReadableHtml`); `Views/ArticleReaderWindow.xaml.cs` (WebReader încarcă o dată articolul structurat; traducerea și paginile nerecunoscute rămân în paragrafe; reîncărcarea golește memoria; stiluri pentru titluri, liste, citate, tabele); `MainWindow.ArticleCommands.cs` (legătura); `THIRD-PARTY-NOTICES.md`; `CHANGELOG.md`; `tests/CoreSmoke/Program.cs` (articol structurat real prin SmartReader, filtrul de siguranță, linkuri relative și javascript).
- Teste: `verify-source.ps1 -Mode Quick` a trecut (CoreSmoke 275, WorkflowSmoke 157/157, LocalizationSmoke 1523). `dotnet list package --vulnerable`: niciun pachet vulnerabil. Executabil: `bin\Release\Orizont.exe`, `SmartReader.dll` 0.11.1.0, `AngleSharp.dll` 1.7.1.0, DLL SHA-256 `FAD215098315DB8C76448E72554B337A17A64315B4EC56C7CD197AB59FE04865`.
- Rămâne de verificat cu JAWS 2026: WebReader pe câteva articole reale (H pentru subtitluri, L pentru liste, Tab pentru linkuri) și textul integral în modul text.
- Commit local, neîmpins. Corecția SmartReader merită un release 1.6.3, pentru că v1.6.2 publicată are aceeași problemă.

## 2026-10-19 — Eroare la pornire după actualizarea SmartReader

- Raport: „unexpected error” la pornire. Jurnalul aplicației (`%LOCALAPPDATA%\CititorRSS-JAWS\diagnostic\eroare-2026-10-19-194918.txt`): `FileNotFoundException` pentru `System.Text.Json, Version=10.0.0.0`, în `FeedStore.LoadUiLanguageForStartup`.
- Cauză: SmartReader 0.11.1 aduce System.Text.Json 10.0.10 (și System.Text.Encodings.Web, System.Text.Encoding.CodePages 10). Publicarea în folderul standard `bin\Release` copiază fișierele numai dacă sursa este mai nouă, așa că au rămas versiunile 8.0 din buildurile anterioare, deși `Orizont.deps.json` cerea 10.0.
- Verificare: publicarea într-un folder curat conține versiunile corecte. După copierea celor trei biblioteci și a `CHANGELOG.md`, folderul standard este identic, fișier cu fișier, cu publicarea curată. Codul nu s-a schimbat.
- Pentru distribuții: folderele `final-*` se publică întotdeauna curate, deci nu sunt afectate; la 1.6.3 trebuie verificat la fel.
- Aplicația nu a fost pornită de agent pe profilul utilizatorului; pornirea rămâne de confirmat de utilizator.

## 2026-10-19 — Meniul contextual în WebReader: săgețile nu parcurgeau elementele

- Raport: în WebReader, Application și Shift+F10 anunță „Comenzi cititor”, dar săgețile rămân pe meniu, fără să treacă la elemente. În modul text ambele merg.
- Cauză probabilă (confirmată parțial de jurnalul de diagnostic anterior: în WebReader, focusul era pe `ContextMenu`, iar săgețile nu erau tratate): meniul era deschis cu ținta în controlul WebView2, care are propria fereastră Win32, și niciun element nu primea focusul.
- Modificare: `Views/ArticleReaderWindow.xaml.cs`: în WebReader, ținta meniului este fereastra WPF, iar după deschidere primul element activ primește focusul. Modul text nu se schimbă.
- Verificare: `verify-source.ps1 -Mode Quick` a trecut. Executabilul de test a fost publicat curat și sincronizat cu folderul standard (0 diferențe). DLL SHA-256 `500F567D60CA029B89D9ACE38D99DBEF9CD7F6213901C04620C4E4CA8432A050`.
- Rămâne de verificat cu JAWS 2026: Application și Shift+F10 în WebReader, apoi săgețile și Enter pe o comandă.
- Commit local, neîmpins.

## 2026-10-19 — Meniul din WebReader: săgețile și Enter

- Raport: după focusarea primului element, meniul din WebReader anunță elementul, dar numai Escape funcționează.
- Cauză probabilă: focusul Win32 rămâne în fereastra WebView2, care trimite către WPF doar tastele-accelerator (Escape, F-uri, combinații cu Ctrl). Săgețile și Enter rămân în WebView2 și nu ajung la meniu.
- Modificare: `Views/ArticleReaderWindow.xaml.cs`: în WebReader, înainte de deschiderea meniului, focusul Win32 trece la fereastra Cititorului (`SetFocus`); după închiderea meniului revine în WebView2, dacă fereastra este activă.
- Verificare: `verify-source.ps1 -Mode Quick` a trecut; executabilul publicat curat și sincronizat (0 diferențe). DLL SHA-256 `EF8D8C109D2805EC57F0AF128476AF45D11E2DA9FBB4CAC5EE7A7336651F98E8`.
- Rămâne de verificat cu JAWS 2026: săgețile, Enter, Escape și revenirea în articol după închiderea meniului.
- Commit local, neîmpins.

## 2026-10-19 — Meniul din WebReader: meniu nativ WebView2

- Constatare: cele două încercări anterioare (focus pe primul element, apoi `SetFocus` pe fereastră) nu au schimbat comportamentul; Alt în WebReader deschide meniul de sistem al ferestrei, deci tastele nu ajung deloc la WPF când focusul este în WebView2.
- Modificare: `Views/ArticleReaderWindow.xaml.cs`: încercările neconfirmate au fost eliminate; meniul WPF din WebReader rămâne doar pentru cazul în care focusul este în fereastra WPF. Când WebView2 cere meniul contextual (Application, Shift+F10, clic dreapta), afișează propriul meniu nativ, construit din aceleași comenzi, cu aceleași submeniuri și separatoare; alegerea unei comenzi declanșează comanda WPF corespunzătoare. Meniul implicit WebView2 este activ, dar elementele lui sunt înlocuite.
- Verificare: `verify-source.ps1 -Mode Quick` a trecut; executabil publicat curat și sincronizat (0 diferențe). DLL SHA-256 `CACABFA19292A9A304A8AD9F8B9CD491FBC3F2F6E71438F0A090149751A14FBF`.
- Rămâne de verificat cu JAWS 2026: Application și Shift+F10 în WebReader, săgețile, submeniurile, Enter pe o comandă și Escape.
- Commit local, neîmpins.

## 2026-10-19 — WebReader: Shift+F10 deschidea tot meniul WPF

- Raport: JAWS anunță „Comenzi cititor” (numele meniului WPF), iar săgețile și Enter nu fac nimic; merg Escape, Tab și tastele F.
- Cauză: WebView2 trimite tastele-accelerator (Shift+F10, F-uri, Escape) și către fereastra WPF; handler-ul ferestrei deschidea meniul WPF și marca tasta ca tratată, deci meniul nativ WebView2 nu mai apărea.
- Modificare: `Views/ArticleReaderWindow.xaml.cs`: în WebReader, cu focusul în articol, Application și Shift+F10 sunt lăsate motorului web, care deschide meniul nativ cu comenzile Cititorului.
- Verificare: `verify-source.ps1 -Mode Quick` a trecut; executabil publicat curat și sincronizat. DLL SHA-256 `DF0A71E8CA1EF2DAE4891E504AAA0E7AE5866CE551F400CF83DC41E0BD81F909`.
- Rămâne de verificat cu JAWS 2026.
- Commit local, neîmpins.
- Confirmare de la utilizator (JAWS 2026): în WebReader, Application și Shift+F10 deschid meniul nativ; săgețile, submeniurile și comenzile funcționează. Verificarea nu a fost făcută de agent.

## 2026-10-19 — Publicarea v1.6.3

- Cerere: publicarea completă a versiunii 1.6.3, cu pagina de prezentare și WinGet, cu autorizarea utilizatorului de a face toate operațiile fără aprobări repetate.
- Conținut: SmartReader 0.11.1 (reparat față de 1.6.2), WebReader structurat, meniul contextual al Cititorului în modul text și în WebReader (meniu nativ WebView2), citirea vocală după traducerea DeepL. Ghidurile în opt limbi au un paragraf nou despre WebReader și meniu.
- Tag `v1.6.3` pe `154b446093b2e3c2102ce07b714d2b39f2686828`; release GitHub cu trei pachete și fișierele `.sha256`; digesturile GitHub corespund hash-urilor locale:
  - `OrizontSetup-1.6.3.exe`, 251.714.584 bytes, SHA-256 `1ca3e20805a6bd934ac0909ac3b30dc6db1e00d7a58de14c29f54b40eb9d0d7b`.
  - `Orizont-RSS-1.6.3-win-x64.zip`, 89.920.276 bytes, SHA-256 `ab8c1c79311a0938826e483135456413971e8062b38018262b7e2a60ac74ffa6`.
  - `Orizont-RSS-1.6.3-source.zip`, 13.754.762 bytes, SHA-256 `e30bf12fb70ccbaf8afa76fc6ce49bb96d1dc02b6421b84fa956da2776559c81`.
- Verificări: `verify-all.ps1` complet în worktree izolat (Full + distribuție, versiune 1.6.3.0; folderul distribuției publicat curat, cu System.Text.Json 10 și SmartReader 0.11.1); auditul NuGet fără pachete vulnerabile. După publicare: consistența release-ului, paginile publice, ghidurile și codarea au trecut.
- Documente după tag: `docs/RELEASE-STATUS.json`, `README.md`, `PUBLICATION.md`, `CHANGELOG.md` (1.6.3 publicat, 1.6.2 anterior), paginile `docs/index*.html` la 1.6.3; eliminate `RELEASE-NOTES-1.6.2.md` și manifestele WinGet 1.6.2 din arbore (rămân în istoricul Git și pe GitHub).
- Probele A02, A09, A07, A11 rămân deschise. Instalatorul nu este semnat digital.
- WinGet: PR microsoft/winget-pkgs#431971 mutat la 1.6.3 (manifestele 1.6.3 adăugate, cele 1.6.2 șterse pe `grifnas:submission/orizont-rss-1.5.3`; titlul „Update: Grifnas.OrizontRSS to 1.6.3”). Validarea și fuziunea depind de echipa WinGet.
- Verificare live: pagina de prezentare afișează „Versiunea 1.6.3”; linkul `releases/latest/download/OrizontSetup-1.6.3.exe` răspunde cu 200.
- Executabilul de test standard (`bin\Release\Orizont.exe`) este sincronizat cu distribuția 1.6.3 (0 diferențe), versiunea 1.6.3.
- Incident: în timpul publicării, ramura de la distanță `pregatire-1.6.2` a fost ștearsă din greșeală (comandă necerută); a fost refăcută imediat, la același commit `db2c539`. Nimic nu s-a pierdut.

## 2026-10-21 — Teme sonore

- Cerere: pachete de teme sonore în aplicație, din care utilizatorul alege, cu posibilitatea de a dezactiva sunetele.
- Surse: trei pachete CC0 descărcate cu acordul utilizatorului de pe OpenGameArt (Kenney „Interface Sounds”, Robin Lamb „UI Sound Effects”, HaelDB „UI Sounds”) și sunete proprii sintetizate. Sunetele proprii generate pe 19 octombrie cu un script PowerShell aveau un defect (sunau doar parțial); au fost refăcute corect cu un generator C#.
- Teme: Sunetele Windows (implicită, comportamentul de până acum), Interfață (Kenney), Clopoței (Robin Lamb; „sync-done” de la HaelDB), Orizont (proprii). Zece evenimente: articole noi, actualizare încheiată, eroare, folder schimbat, capăt de listă, favorit adăugat, favorit eliminat, articol șters, răspuns AI sau traducere, sincronizare NewsBlur. Tema Windows nu are sunete pentru evenimentele noi.
- Modificări: `Models/AppSettings.cs` (`SoundTheme`, `SoundThemeIds`); `Services/Speech/SoundAlertService.cs` (teme, `Configure`, `Play`, `Preview`); `Assets/Sounds/themes/**` (30 de fișiere WAV, copiate în `Sounds\` la build); `Views/SettingsWindow.xaml(.cs)` (lista „Temă sonoră”; „Testează sunetul” redă tema aleasă); `MainWindow.xaml.cs` și `Views/ArticleReaderWindow.xaml.cs` (aplicarea temei și sunetele noi); `Storage/BackupPolicy.cs`; cele opt resurse; `Licenses/Sounds/README.md`; `THIRD-PARTY-NOTICES.md`; ghidurile în opt limbi (paragraf în secțiunea 2); `CHANGELOG.md`; `tools/verify-distribution.ps1` (cere sunetele temelor); `tests/CoreSmoke/Program.cs` (tema implicită, normalizare, toate cele 30 de fișiere valide și scurte).
- Schimbare de comportament: „Activează alertele sonore” oprește acum și sunetul de la capătul listei, care înainte se auzea mereu.
- Verificare: `verify-source.ps1 -Mode Quick` a trecut (CoreSmoke 280); publicare curată verificată cu `verify-distribution.ps1`; executabil de test sincronizat (0 diferențe), DLL SHA-256 `276F5BC2FFEA9166CF4632F923C95DE2A3F8240C92500331B5EA1F90A11BD5C9`.
- Rămâne de verificat de utilizator: ascultarea temelor și alegerea sunetelor; JAWS 2026 pentru lista din Setări.
- Folderul de ascultare `Assets/Sounds/propuneri-internet` nu este inclus în commit. Commit local, neîmpins.

## 2026-10-21 — Bare de stare în toate ferestrele

- Raport: fereastra de traducere nu are bară de stare, sau JAWS nu o citește. Verificare: toate ferestrele aplicației.
- Constatare: fereastra de traducere avea o `StatusBar` cu `TranslationStatus`, dar nu are nume de accesibilitate; mesajul este setat la încărcare. Nu am putut reproduce citirea din JAWS; de confirmat de utilizator.
- Modificare: 17 ferestre și dialoguri fără bară de stare au acum o `StatusBar` jos (`WindowStatusBar` cu `WindowStatus`), prin `DockPanel`, cu anunț la deschidere: titlul ferestrei și „Folosește Tab pentru a parcurge comenzile.”. Ferestrele cu bară existentă (principală, Cititor, răspuns AI, autentificare NewsBlur, traducere) nu s-au schimbat. Helper nou: `Common/WindowStatusAnnouncer.cs`.
- Localizare: cheia nouă „Folosește Tab pentru a parcurge comenzile.” în cele opt resurse.
- Verificare: build fără erori; `verify-source.ps1 -Mode Quick` a trecut (CoreSmoke 280, WorkflowSmoke 157/157, LocalizationSmoke 1529); `verify-localization -RequireComplete` a trecut. Executabil de test sincronizat (0 diferențe).
- Rămâne de verificat cu JAWS 2026: Insert+Page Down în fereastra de traducere și într-o fereastră nouă din cele 17.
- Commit local, neîmpins.

## 2026-10-21 — Precizare în ghiduri: bara de stare și WebReader

- Concluzie: în WebReader focusul rămâne în motorul web, iar bara de stare WPF nu este accesibilă cititorului. Zona de sub titlu, încercată ca alternativă, nu a fost anunțată și a fost anulată (`e7e1ff3`, revert de `3fe85b1`).
- Modificare: în ghidurile celor opt limbi, paragraful despre WebReader spune că mesajele de stare se citesc în modul text.
- Verificare: `verify-user-guides.ps1` a trecut. Commit local, neîmpins.

## 2026-10-23 — Publicarea v1.6.4

- Tag `v1.6.4` pe `c1ca351`; release GitHub cu trei pachete și `.sha256`; digesturile GitHub corespund cu cele locale.
- Pachete: `OrizontSetup-1.6.4.exe` (252.541.976 bytes, SHA-256 `2a9efba4…aac`), `Orizont-RSS-1.6.4-win-x64.zip` (90.748.275 bytes, SHA-256 `626dbcc1…727`), `Orizont-RSS-1.6.4-source.zip` (14.591.374 bytes, SHA-256 `0113317e…45bb`).
- Verificare completă înainte de publicare: `verify-all.ps1` cu distribuția, în worktree izolat.
- După tag: registru, README, PUBLICATION, CHANGELOG, pagini (1.6.4), ghiduri (1.6.4), eliminate notele și manifestele 1.6.3 din arbore. `main` împins (`52f5b99`).
- WinGet: PR microsoft/winget-pkgs#431971 mutat la 1.6.4 pe `grifnas:submission/orizont-rss-1.5.3`; titlul „Update: Grifnas.OrizontRSS to 1.6.4”.
- Probele A02, A09, A07, A11 rămân deschise. Instalatorul nu este semnat digital.

## 2026-10-23 — Podcasturi în Cititorul Orizont (confirmat de utilizator)

- Utilizatorul confirmă că toate funcțiile solicitate merg: redare în modul text, Z X C V B, S (viteză 0,5–2), P (ton 0,5–1,5), D (descărcare).
- Ghidurile în opt limbi au un paragraf despre podcasturi, în secțiunea despre citire. Validare: `verify-user-guides.ps1` a trecut.
- Commituri locale neîmpinse: `be1bacd`, `dc30ac0` și actualizarea ghidurilor. Nimic publicat.

## Istoric mutat din CHANGELOG.md (2 noiembrie 2026)

Secțiunile de mai jos au fost scoase din CHANGELOG.md, care păstrează acum numai ultima versiune publicată și lucrările nepublicate. Conținutul este neschimbat.

## Versiunea publicată v1.6.4 — 23 octombrie 2026

Release-ul public v1.6.4 este disponibil pe [GitHub Releases](https://github.com/grifnas/OrizontRSS/releases/tag/v1.6.4). Notele complete sunt în [notele versiunii 1.6.4](https://github.com/grifnas/OrizontRSS/releases/tag/v1.6.4).


Detalii și limitele verificărilor: [notele versiunii 1.6.4](https://github.com/grifnas/OrizontRSS/releases/tag/v1.6.4).

- Teme sonore în Setări (Sunetele Windows, Interfață, Clopoței, Orizont), cu sunete pentru zece evenimente. „Activează alertele sonore” oprește toate sunetele aplicației.
- Bare de stare în 17 ferestre și dialoguri care nu aveau; anunț la deschidere.
- Cititorul Orizont, modul text: Application și Shift+F10 deschid meniul de fiecare dată.
- Cititorul Orizont, WebReader: Application și Shift+F10 deschid meniul nativ, cu comenzile Cititorului.
- Traducerea DeepL în Cititor: citirea vocală în curs se oprește la înlocuirea textului; bara de stare repetă rezultatul.
- Ghidurile precizează că în WebReader mesajele de stare nu sunt anunțate.

## Versiunea anterioară v1.6.3 — 19 octombrie 2026

Release-ul v1.6.3 este disponibil pe [GitHub Releases](https://github.com/grifnas/OrizontRSS/releases/tag/v1.6.3).


Release-ul public v1.6.3 este disponibil pe [GitHub Releases](https://github.com/grifnas/OrizontRSS/releases/tag/v1.6.3). Notele complete, inclusiv limitele verificărilor, sunt în [RELEASE-NOTES-1.6.3.md](RELEASE-NOTES-1.6.3.md).

- Corectat: SmartReader 0.9.6 nu mai funcționa după actualizarea AngleSharp la 1.7.1 (avertismentul de securitate din 15 octombrie 2026). Textul integral era extras doar cu extractorul vechi, inclusiv în v1.6.2. SmartReader a fost actualizat la 0.11.1, compatibil cu AngleSharp 1.7.1.
- WebReader afișează articolul structurat de SmartReader: subtitluri, liste, citate, tabele și linkuri, navigabile cu tastele JAWS (H, L, Tab). Scripturile, imaginile, formularele și atributele sunt eliminate. Textul tradus și paginile nerecunoscute rămân în paragrafe.
- Cititorul Orizont: tastele Application și Shift+F10 deschid meniul contextual în modul text fără să se închidă imediat; citirea vocală în curs se oprește înainte de înlocuirea textului cu traducerea DeepL.

Probele practice A02, A09, A07 și A11 rămân deschise, conform registrului de acceptare.

## Versiunea anterioară v1.6.2 — 19 octombrie 2026

Release-ul public v1.6.2 este disponibil pe [GitHub Releases](https://github.com/grifnas/OrizontRSS/releases/tag/v1.6.2). Notele complete sunt pe pagina release-ului.

Noutăți față de 1.6.1:


- Mod Citire al browserului, în fereastră externă: opțiune nouă la feed și în Setări („La deschiderea articolului” și „Deschiderea implicită a articolelor”). Articolul se marchează citit.
- Verificarea soldului DeepSeek și a cotei de caractere DeepL, în Setări.
- Limba țintă pentru DeepL, în Setări; implicit, limba interfeței. Corectat: interfața în maghiară sau italiană traducea în engleză.
- Instrucțiunea implicită pentru AI se afișează în limba interfeței.
- Creditul pentru Claude (Anthropic), alături de Grigore Frișan și OpenAI Codex, în aplicație, pe pagina de prezentare, în ghiduri și în documentele de mulțumiri.

Probele practice A02, A09, A07 și A11 rămân deschise, conform registrului de acceptare; auditul NuGet nu a raportat pachete vulnerabile.

### Alte modificări incluse în v1.6.2

- Actualizarea prin RSS nu mai șterge articolele care au ieșit din fluxul site-ului. Favoritele, articolele „Mai târziu”, etichetele și notițele AI rămân; ștergerea după vechime se face numai prin regula de păstrare, care protejează în continuare favoritele și „Mai târziu”.
- Sincronizarea NewsBlur nu mai raportează conflict când aceeași schimbare (citit/necitit, favorit sau etichete) a fost făcută pe ambele părți. Bazele de comparație se actualizează, așa că o schimbare ulterioară de pe alt dispozitiv, de exemplu marcarea ca necitit pe telefon, este preluată, nu anulată.
- Curățarea textului articolelor (Cititor Orizont și sursa pentru traducere) nu mai șterge cuvinte obișnuite precum „publicidad”, „commento” sau „Kommentar” din fraze și nu mai taie articolul la expresii ca „Articole înrudite” sau „o campanie editorială” aflate în text. Etichetele de reclamă și comentarii se elimină când stau singure pe linie sau, pentru marcajele de reclamă, când sunt scrise cu majuscule. Secțiunile de final (articole înrudite, comentariile cititorilor) se taie de la titlul lor.
- În limbile străine ale interfeței, poziția articolului se citește tradus (de exemplu „3 of 50”), iar folderul implicit apare tradus („Unorganized”, „No organizado” etc.); intern rămâne „Neorganizate”, deci datele și sincronizarea NewsBlur nu se schimbă. „Toate folderele” nu mai apare trunchiat („A” sau „T”) în engleză, spaniolă, franceză, germană și portugheză.
- Vocea eSpeak NG funcționează și când aplicația este instalată într-un folder cu diacritice, de exemplu sub un utilizator Windows „Frișan” sau „Ionuț”. Înainte, eSpeak nu pornea dintr-un astfel de folder, iar cu „ș”/„ț” putea închide brusc aplicația.
- Vocea eSpeak NG este mai puternică: setarea „Volum” acoperă acum întreaga gamă a motorului, iar la 100 vocea are o sonoritate medie de circa 1,9 ori mai mare decât înainte. Volumul se poate reduce din aceeași setare. SAPI5 și Gemini nu sunt afectate.
- Gemini: limită de răspuns mai mare (8.192 în loc de 2.048), ca modelele care „gândesc” să nu mai întoarcă răspunsuri goale la articole lungi. Mesaje clare după motivul opririi: răspuns tăiat la limită (textul rămâne, cu o notă), blocare de siguranță cu motivul, text protejat. Lista modelelor se cere o singură dată pe sesiune, iar cheia API este ascunsă din detaliile erorilor.
- În fereastra principală, o cerere AI în curs se poate opri cu Escape; mesajul de așteptare anunță această posibilitate.
- Textul integral al articolelor (comanda de aducere a textului complet, reîncărcarea din Cititor Orizont și textul pentru traducere) este extras cu SmartReader 0.9.6, adaptarea .NET a algoritmului Readability. Rezultatul conține articolul fără meniuri, liste „cele mai citite” sau butoane de distribuire. Paginile care nu sunt recunoscute ca articol, de exemplu cele cu știri live, folosesc extractorul anterior. Sunt incluse licențele SmartReader (Apache-2.0) și AngleSharp (MIT).
- `THIRD-PARTY-NOTICES.md` menționează acum și Microsoft Edge WebView2 SDK, folosit de WebReader; licența și notificările pachetului sunt incluse în `Licenses/WebView2`.
- Actualizarea feedurilor este mult mai rapidă: până la 6 feeduri se descarcă simultan (cel mult 2 de pe același site), un site lent nu mai blochează restul listei, iar feedurile nemodificate de la ultima actualizare nu se mai descarcă (răspunsul „nimic nou”, HTTP 304). Fluxurile sunt citite în afara firului ferestrei. Pe 38 de fluxuri publice: 12 secunde înainte, 1,4 secunde la prima actualizare și 1 secundă la următoarea.
- Lista limbilor pentru Google Translate din Setări afișează numele limbilor în limba interfeței (de exemplu „Arabă (العربية)” în română și „Arabic (العربية)” în engleză), nu mai mereu în engleză.
- Testele de localizare verifică acum, în toate limbile, traducerile trunchiate, cuvintele românești rămase, combinațiile de taste și textele vizibile sau accesibile din toate ferestrele.
- Găsirea feedurilor pe un site este mai fiabilă. Acceptă și adresa unui articol, a unui canal YouTube, a unui subreddit, a unui proiect GitHub sau a unui profil Mastodon. Citește pagina cu un analizor HTML (AngleSharp) și urmează paginile-listă de fluxuri ale site-ului. Toate rezultatele sunt verificate automat: lista arată numai feedurile funcționale, cu numele real, numărul de articole și data ultimului articol; feedurile de comentarii sunt marcate și puse la final. Pe 26 de adrese reale: 24 cu feeduri găsite, față de 21 înainte, fără adresele ghicite nefuncționale.
- Căutarea după subiect pe internet funcționează din nou. Butonul „Caută pe internet” folosește căutarea Feedly, iar fereastra anunță că cuvintele căutate sunt trimise la Feedly. Fiecare rezultat este verificat înainte de afișare, iar pentru un domeniu (de exemplu heise.de) se caută și direct pe site. Erorile serviciului sunt afișate, nu ascunse. Serviciul anterior (feedsearch.dev), care nu accepta cuvinte de căutare, a fost eliminat.
- În căutarea după subiect, filtrul „Toate categoriile” funcționează și în celelalte limbi ale interfeței, iar numele categoriilor sunt traduse.
- Ghidurile utilizatorului în cele opt limbi descriu noile funcții: găsirea feedurilor pe un site și căutarea după subiect prin Feedly, textul integral fără meniuri și liste laterale, volumul eSpeak NG, oprirea cererilor AI cu Escape, exportul OPML, păstrarea articolelor ieșite din flux și actualizarea paralelă.
- Exportul OPML pune feedurile neorganizate la rădăcina fișierului, ca în celelalte cititoare RSS, în loc de un folder „Neorganizate”.
- Biblioteca AngleSharp, folosită la extragerea textului integral și la găsirea feedurilor, a fost actualizată de la 1.1.2 la 1.7.1, pentru avertismentul de securitate GHSA-pgww-w46g-26qg (severitate moderată). Orizont doar citea pagini cu ea, deci riscul practic era mic.


## Modificări nepublicate după tagul v1.6.4

După crearea tagului și a pachetelor release-ului, ramura `main` primește actualizări de documentație și de publicare, inclusiv pagina GitHub Pages și urmărirea manifestelor WinGet. Aceste schimbări de întreținere nu modifică pachetele atașate release-ului și nu constituie o nouă versiune a aplicației.
