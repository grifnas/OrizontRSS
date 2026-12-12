# Foaia de parcurs Orizont RSS

## 2026-12-01 — URL direct în căutarea YouTube

- La linkurile directe de videoclip, titlul este preluat acum prin metadatele publice YouTube, fără API key; în caz de eșec se păstrează numele generic de rezervă. CoreSmoke 374 și validarea rapidă au trecut. Utilizatorul a confirmat cu JAWS 2026 că titlul real se afișează corect.
- Implementat local, fără API key: același câmp acceptă text de căutare sau URL video, playlist și canal. Sunt acceptate și linkurile RSS YouTube; linkurile `@handle` sunt rezolvate la ID-ul canonic al canalului.
- Feedurile directe de canale/playlisturi sunt verificate înainte de abonare; rezultatele neverificate rămân vizibile și se pot reverifica. Un URL necunoscut primește o explicație, iar căutarea text rămâne neschimbată.
- Verificare automată completă reușită; utilizatorul a confirmat că introducerea URL-ului funcționează cu JAWS 2026. Nu s-a creat distribuție; verificarea separată a tuturor formatelor rare de URL nu este pretinsă.

## Opțiuni posibile, nefiind prioritare (noiembrie 2026)

Idei notate pentru mai târziu. Nu sunt în lucru și nu au termen.

### Secvențe din videoclipurile YouTube

- **Varianta A: marcaje cu timp și linkuri.** Utilizatorul introduce secunda de început și de sfârșit; aplicația salvează într-un fișier local titlul, linkul și nota, iar linkul deschide videoclipul la secunda aleasă în browser. Nu se descarcă și nu se copiază nimic din video. Efort mic: câmpuri pentru timp, validare și fișier local.
- **Varianta B: redarea doar a secvenței în playerul oficial.** Playerul din aplicație pornește de la secunda de început și se oprește la cea de sfârșit. Marcajele se păstrează pe videoclip. Nu se descarcă nimic. Efort mai mare: logica de oprire, marcajele și teste, plus texte în cele opt limbi.
- **Exclus:** salvarea pe calculator a unui fișier video sau audio al secvenței, pentru că ar însemna descărcarea fluxului de pe YouTube.

## 2026-11-08 — Versiunea 1.6.7 publicată

- Versiunea publică curentă este 1.6.7 (tag `v1.6.7`, publicată la 8 noiembrie 2026). 1.6.6 este versiunea anterioară. Detalii în docs/PROJECT-STATUS.md.

## 2026-11-08 — Pregătire 1.6.7 (în pregătire locală)

- Candidatul 1.6.7 este în pregătire locală, fără pachete, tag sau release. Ultima versiune publică rămâne 1.6.6. Detalii în docs/PROJECT-STATUS.md.

## 2026-11-06 — Versiunea curentă 1.6.6, publicată

- Versiunea publică curentă este 1.6.6 (tag `v1.6.6`, publicată la 6 noiembrie 2026). 1.6.5 este versiunea anterioară, păstrată în istoric.
- WinGet: PR-ul #462294 este actualizat la 1.6.6. CLA-ul este semnat și verificarea `license/cla` este verde; PR-ul așteaptă aprobarea moderatorului.

## 2026-11-02 — Transcript YouTube confirmat și „Mai multe rezultate” confirmat

- Preluarea automată a transcriptului a fost reparată (Innertube cu client Android, rezervă pagina videoclipului, cookie de consimțământ, parser pentru ambele formate de subtitrare) și confirmată cu JAWS 2026 de utilizator. Constatarea din 31 octombrie despre corpul gol este depășită; rezerva din clipboard rămâne.
- Lista limbilor din fereastra transcriptului se citește curat în JAWS 2026, numai cu numele limbii.
- Căutarea de videoclipuri YouTube: „Mai multe rezultate” încarcă pagina următoare (limită 60 pe pagină), confirmat cu JAWS 2026. Canalele și playlisturile păstrează limita anterioară.
- Confirmat cu JAWS 2026 de utilizator, în seara zilei de 2 noiembrie 2026, după ora 18:00: descărcarea transcriptului, copierea transcriptului și salvarea `.txt` din fereastra transcriptului. Importul explicit din clipboard și deschiderea paginii YouTube din dialog nu au această confirmare.
- Verificări: `verify-source.ps1 -Mode Quick -NoRestore` și `verify-localization.ps1 -RequireComplete` au trecut; CoreSmoke trece cu 317 verificări. Nu înlocuiesc proba JAWS pentru fluxurile YouTube, care este deja confirmată mai sus. Nicio distribuție, tag sau release; versiunea publică rămâne 1.6.5.

## 2026-10-31 — Transcriptul videoclipurilor YouTube

- Implementată local o cale accesibilă cu două variante: încercare automată best-effort și import explicit din clipboard după copierea transcriptului din pagina YouTube. Dialogul oferă și deschiderea directă a videoclipului, navigarea textului cu săgețile, copierea și salvarea `.txt`.
- Limită verificată la data respectivă (depășită la 2 noiembrie 2026, vezi intrarea de mai sus): metoda automată nu a preluat corpul transcriptului; endpointul public a returnat HTTP 200 cu corp gol, iar endpointul intern al paginii HTTP 400 `FAILED_PRECONDITION`. Butonul rămâne util prin fallback, dar nu se afirmă că transcriptul se descarcă automat.
- Pas rămas: acceptare JAWS 2026 a fluxului de copiere din YouTube și importului în Orizont. Gemini poate analiza URL-uri video publice, însă cere API key și produce conținut generat, nu transcript literal; se păstrează ca opțiune separată de discutat, nu ca implementare actuală.
- Nu s-a creat distribuție/publicare; versiunea publică rămâne 1.6.5.

## 2026-10-31 — Păstrarea candidaților YouTube cu RSS neverificat

- Schimbarea este implementată local: canalele și playlisturile găsite rămân vizibile când verificarea fluxului RSS eșuează, cu pagină YouTube și adresă RSS păstrate pentru control. Se poate deschide pagina originală sau relua verificarea.
- Protecție: utilizatorul nu poate adăuga candidatul ca abonament până când fluxul nu trece verificarea. Rezultatele video continuă să fie distincte; abonarea la canal din video folosește numai flux verificat.
- `verify-source.ps1 -Mode Quick -NoRestore` a trecut integral, inclusiv 304 teste CoreSmoke și localizarea în opt limbi. Executabil de test autonom disponibil în folderul standard `bin/Release/net8.0-windows10.0.17763.0/win-x64/publish/`.
- Pasul rămas este verificarea practică a acestui flux cu JAWS 2026. Căutarea rămâne dependentă de pagina publică și de filtrul HTML neoficial YouTube; niciun API key nu este necesar.
- Importul de transcript rămâne ascuns/neacceptat separat. Nu s-a creat distribuție sau publicare; versiunea publicată rămâne 1.6.5.

## 2026-10-31 — Căutarea videoclipurilor YouTube

- Implementată local, cu buton separat din fereastra de descoperire RSS/podcast și o fereastră dedicată de rezultate. Căutarea folosește pagina publică YouTube, fără API key; termenii sunt trimiși la YouTube.
- Titlul și canalul sunt citibile în listă; săgețile navighează rezultatele, iar Enter/dublu clic/butonul deschid videoclipul ales în browserul implicit. Videoclipurile nu sunt fluxuri RSS și nu se salvează ca abonamente.
- Teste: CoreSmoke 300; localizare completă în opt limbi; proba live a parsării paginii a obținut 20 de videoclipuri. Executabilul autonom de test, cu runtime inclus, este `bin/Release/net8.0-windows10.0.17763.0/win-x64/publish/Orizont.exe`.
- Utilizatorul a confirmat manual căutarea și găsirea videoclipurilor funcționează. Nu s-au documentat separat verificarea fiecărui anunț/focus sau cititorul folosit; nu afirmăm o acceptare JAWS nominală dincolo de confirmarea dată. Căutarea depinde de pagina HTML și filtrul YouTube neoficial; poate fi limitată sau schimbată. Sonarpad a fost consultat fără a reutiliza cod; licența lui nu permite opere derivate fără permisiune.
- Nicio distribuție/publicare nu a fost creată; ultima versiune publică rămâne 1.6.5.

## 2026-10-31 — Căutarea playlisturilor YouTube

- Implementată local, lângă căutarea existentă a canalelor: buton separat în fereastra de descoperire RSS/podcast, căutare după cuvinte-cheie pe pagina publică YouTube, fără cheie API.
- Sunt afișate doar playlisturi recunoscute (format YouTube actual și vechi) cu feed RSS accesibil și articole; videoclipurile și feedurile nefuncționale sunt excluse. Adăugarea folosește fluxul RSS standard și mecanismul existent de feed verificat.
- Probă live: pagina de căutare a răspuns HTTP 200 cu 20 rezultate playlist; un flux RSS rezultat a răspuns HTTP 200 cu 14 intrări. CoreSmoke 296, localizare completă în opt limbi, codare fără erori.
- Acceptare practică JAWS 2026 încă necesară. Calea depinde de structura paginii publice și filtrul YouTube neoficial; nu este un API garantat și poate fi limitată sau schimbată.
- Nicio distribuție sau publicare nu a fost creată. Ultima versiune publică rămâne 1.6.5.

## 2026-10-29 — După versiunea publică 1.6.5

### Căutare de canale YouTube după subiect

- Implementată local, fără API key: buton separat în fereastra de descoperire RSS/podcast; termenii sunt trimiși la YouTube. Rezultatele sunt canale, iar fluxurile RSS sunt verificate înainte să apară în listă.
- Risc cunoscut: se folosește pagina publică de căutare și filtrul ei pentru canale, nu un API oficial stabil. O schimbare de structură sau limitarea cererilor poate dezactiva această cale. Introducerea URL-ului unui canal și descoperirea RSS-ului existentă rămân alternativa fără căutare după cuvinte-cheie.
- Verificările automate au trecut, inclusiv toate limbile și rezultatul live NASA (flux RSS HTTP 200, 15 intrări). Acceptare rămasă: test practic cu JAWS 2026 pentru accesul la buton, anunțul că termenul este trimis la YouTube, focusul pe primul rezultat, navigarea cu săgeți, verificarea RSS și adăugarea feedului. Executabilul de test autonom este în locația standard `bin/Release/net8.0-windows10.0.17763.0/Orizont.exe`.
- Nu s-a stabilit versiunea următoare și nu s-a creat candidat, distribuție, tag sau release; 1.6.5 rămâne ultima versiune publică.

## Lucrare aprobată și amânată — semnarea digitală a instalatorului (14 octombrie 2026)

Utilizatorul agreează propunerea de semnare digitală și a decis amânarea ei pentru o dată ulterioară. Nu se începe fără o nouă cerere expresă.

Varianta aprobată, în ordinea preferinței:

1. **SignPath Foundation** (gratuit, pentru proiecte open source). Editorul afișat va fi „SignPath Foundation”. Condiții: toate componentele open source; versiunile compilate automat în GitHub Actions, din sursa proiectului; aprobare manuală pentru fiecare semnare; autentificare în doi pași pentru toți membrii; secțiunea „Code signing policy” pe pagina proiectului și a descărcărilor, cu rolurile echipei și declarația privind confidențialitatea. Pași tehnici la reluare: compilarea instalatorului și a pachetului portabil mutată în GitHub Actions, integrarea semnării SignPath, pagina „Code signing policy” în cele opt limbi. Pasul utilizatorului: cererea de aderare și aprobarea fiecărei versiuni.
2. **Rezervă: Certum „Open Source Code Signing in the Cloud”** (49 €/an la 14 octombrie 2026, editor „Open Source Developer, Grigore Frișan”, verificarea identității, semnare prin SimplySign; certificat valabil cel mult 459 de zile). Înainte de cumpărare trebuie verificată accesibilitatea SimplySign cu JAWS 2026.
3. **Opțional, separat: Microsoft Store** (înregistrare gratuită pentru persoane fizice, semnare făcută de Microsoft). Necesită împachetare MSIX, actualizări prin Store în locul actualizatorului propriu și verificarea locației datelor; nu semnează instalatorul de pe GitHub.

Nepotrivite la data deciziei: Azure Artifact Signing (pentru persoane fizice doar în SUA și Canada) și certificatele OV/EV obișnuite (cost mai mare, fără avantaj față de Certum Open Source). Un certificat nou nu elimină imediat avertismentul SmartScreen: reputația se acumulează în timp. Condițiile și prețurile trebuie reverificate la reluare.

## Actualizare — 9 octombrie 2026

Versiunea **v1.6.1 a fost publicată pe GitHub**. Ramura `main` și tagul `v1.6.1` indică commitul `161eeff6db6d931130bf79ae6ca3f5e09ea7636b`. Release-ul public conține installerul offline, arhiva portabilă, arhiva sursă și cele trei fișiere SHA-256; numele, dimensiunile și hash-urile sunt consemnate în [registrul de release](RELEASE-STATUS.json). Utilizatorul a confirmat la 9 octombrie că actualizarea instalării existente de la 1.6.0 la 1.6.1 funcționează bine. A02, A09, A07 și A11 rămân deschise și transferate ciclului următor; `NU1900` înseamnă că auditul online al vulnerabilităților NuGet nu a putut fi verificat.

Cele opt pagini GitHub Pages, README și documentele de stare au fost sincronizate local cu v1.6.1 și au trecut validatorii; publicarea live a paginilor nu este certificată prin această înregistrare. PR-ul WinGet existent `microsoft/winget-pkgs#431971` a fost actualizat la 1.6.1, fără fuziune și fără PR duplicat; starea verificărilor și aprobării se urmărește separat ca închidere a publicării 1.6.1.

**Direcția versiunii următoare:** toate modificările și îmbunătățirile noi ale aplicației se acumulează și se consemnează ca pregătire pentru **v1.6.2**; v1.6.1 rămâne versiunea publică de referință. Această decizie nu autorizează crearea unui pachet, tag sau release v1.6.2; distribuția se face numai la cerere expresă. Lucrările rămase strict pentru publicarea 1.6.1 (de exemplu, verificarea paginilor live și finalizarea PR-ului WinGet existent) rămân delimitate ca follow-up al acelei publicări.

Înregistrările istorice de mai jos pot descrie stări anterioare, în care v1.6.0 era ultima versiune publică.

## Baseline de publicare — 1 octombrie 2026

Ultima versiune publicată este **v1.6.0**, din 19 septembrie 2026. Candidatul local are metadate `1.6.1`, însă nu este versiunea publică și nu dovedește că există un pachet lansat. Nu s-a creat distribuție nouă. [Registrul canonic de release](RELEASE-STATUS.json), [istoricul activ al modificărilor](../CHANGELOG.md) și [starea publicării](../PUBLICATION.md) separă explicit versiunea publică de copia locală main. Înregistrările datate de mai jos sunt istorice la data lor.

Pregătire începută la 7 octombrie: candidatul local este `1.6.1`, fără distribuție sau publicare. Următoarea activitate este închiderea verificărilor practice rămase în registrul de acceptare, apoi revizuirea notelor și a celor opt limbi. Nu crea installer/arhive și nu actualiza paginile publice ori manifestele WinGet înaintea cererii exprese de distribuție.

Verificare ulterioară curățării, 30 septembrie: copia autonomă din locația permanentă pornește efectiv, încarcă runtime-ul local și afișează feeduri/articole/status NewsBlur. Procesul răspunde. Nu se închid A11 sau verificările JAWS: controlul tastelor a fost întrerupt de protecția instrumentului la intervenția utilizatorului. Eroarea TLS a auditului NuGet a fost clarificată ulterior: apare în terminalul izolat; verificarea punctuală a pachetelor aplicației a reușit la 1 octombrie în afara izolării, fără vulnerabilități cunoscute raportate.

Curățare efectuată la 30 septembrie: eliminate 11.297 fișiere generate redundante (1.502.296.369 bytes); copia autonomă este unica aplicație locală în locația standard, verificată integral prin SHA-256. Sursele, testele, istoricul Git și datele personale sunt păstrate. Pornirea practică a fost verificată ulterior; navigarea și JAWS rămân de verificat.

Prioritate de recuperare, 30 septembrie: păstrarea stării prin `checkpoint-local-2026-09-30`, menținerea fluxului de compilare conform `RECOVERY-2026-09-30.md` și continuarea verificărilor practice înaintea funcțiilor noi. Pornirea este verificată; validările practice restante rămân deschise.

## Parcurs activ — consolidarea după auditul din 27 septembrie 2026

Actualizare A02, 1 octombrie: protecția validată inițial în copia izolată este integrată acum în sursele principale și compilată în buildul local de test. Oglindirea se oprește înaintea mutațiilor la nume normalizat unic egal/URL diferit; `add_url` este acceptat local numai după confirmarea URL-ului exact. Un alias nou poate fi eliminat numai dacă ID-ul și numele unic îl identifică fără ambiguitate, iar absența se confirmă atât în index, cât și în OPML. Quick a trecut pe sursa principală; profilul personal, NewsBlur live și JAWS nu au fost folosite în această integrare. A02 rămâne deschis pentru acceptarea practică și proba pe al doilea calculator.

Lista de mai jos este registrul curent al lucrărilor rezultate din audit. Secțiunile datate de mai jos rămân istorice. **La 2 octombrie sunt închise local 8/12 puncte: A10, A01, A03, A05, A04, A06, A08 și A12. Utilizatorul a confirmat retrospectiv că verificările traducerilor și textelor lungi au fost făcute de-a lungul timpului; A08 este acceptat funcțional, iar CoreSmoke a trecut 145/145. A12 este închis ca etapă de adunare și documentare, fără a declara închise verificările încă restante. A09 are confirmare parțială: o traducere Google reală a reușit, iar utilizatorul confirmă că JAWS 2026 rostește anunțul barei de stare din rezultatul Google Translate. Nu sunt confirmate aici focusul sau DeepL. Rămân deschise A02 (acceptarea practică JAWS/NewsBlur și al doilea calculator), A09 (cereri simultane, refuz/reîncercare și anulare), A07 (proba practică în engleză și revizia lingvistică umană) și A11 (interfață afișată, focalizare și navigare cu JAWS). Starea NewsBlur, protecțiile integrate, probele și limitele sunt descrise în punctul 3 și în registrul [ACCEPTANCE-STATUS.md](ACCEPTANCE-STATUS.md). Curățarea Git prin normalizarea `.gitattributes` rămâne o lucrare separată, necesară, fără termen stabilit.** Identificatorii A01–A12 trimit la raportul `AUDIT-2026-09-27.md`, păstrat ca document al constatărilor inițiale.

### Ordinea lucrărilor și criteriile de acceptare

1. [x] **Plasă comună de teste (A10) — infrastructură verificată local.** `tools/verify-source.ps1 -Mode Full` este intrarea comună pentru verificarea locală, CI și validarea unei distribuții existente. Include toate cele opt suite, validatorii și testarea opririi la eroare; Quick este separat și etichetat ca verificare parțială. WorkflowSmoke a demonstrat 26 de eșecuri înaintea corecțiilor și cuprinde acum 148 de verificări. La 1 octombrie 2026, după corectarea așteptării testului, a trecut de trei ori consecutiv în izolare, cu exit code 0. Apoi Full a trecut în întregime într-un worktree Git separat, fără suprascrierea copiei autonome. Configurația CI este actualizată local, nu publicată/rulată pe GitHub în această sesiune. Testele de integrare se extind în continuare cu fiecare remediere ulterioară; acest punct nu certifică funcții încă nereparate.
2. [x] **Păstrarea identității articolului (A01) — verificat automat și confirmat practic de utilizator.** Contextul articolului este păstrat pe durata descărcării, traducerii și reîncărcării cititorului. Confirmare practică la 28 septembrie 2026, după scenariul recomandat cu JAWS: articolul selectat ulterior nu primește textul, sursa sau starea articolului anterior, iar reîncărcarea ferestrei rămâne legată de articolul deschis inițial. Testele automate folosesc răspunsuri întârziate fără rețea reală.
3. [ ] **Respectarea bifelor și protecția sincronizării NewsBlur (A02).** Acceptare: fiecare combinație a bifelor produce numai operațiile cerute; sunt acoperite contul deconectat și inițializarea unui profil nou. Utilizatorul a confirmat oprirea oglindirii când toate opțiunile sunt debifate, transferul citit/necitit în ambele direcții și anunțul final al stărilor; timerul periodic a fost probat la intervalul temporar minim. La 1 octombrie, Descopera a fost normalizat la `https://www.descopera.ro/feed` (ID 533980), plasarea OPML repetată Adevărul a fost eliminată, iar vechiul Mediafax FeedBurner ID 1899064 a fost dezabonat. Reîncercarea fluxului Mediafax actual a primit `result=ok`, dar NewsBlur a reatașat FeedBurner-ul vechi; acesta a fost eliminat din nou. Starea verificată: index și OPML au 55 URL-uri unice identice; local sunt 56 feeduri, 55 comune și Mediafax actual singurul local-only, cu 10 articole; totalul de 674 articole a rămas. Protecția contra aliasurilor este acum integrată în sursa principală: preflight pentru nume egal/URL diferit, verificare exactă după `add_url`, revenire numai pentru alias nou identificat unic și confirmare în index+OPML; cazurile ambigue nu se șterg. Quick a trecut pe sursa principală. În profilul curent, sincronizarea structurală la pornire și periodică sunt dezactivate. Rămân testarea practică JAWS/NewsBlur și verificarea între două calculatoare; ultima integrare nu a apelat contul live.
4. [x] **Protecția profilului între instanțe și ferestre (A03) — verificată automat și confirmată practic cu JAWS 2026.** Aplicația permite o singură instanță per sesiune Windows. A doua pornire a aceleiași copii locale a afișat dialogul în engleză, cu explicația și butonul OK; după închiderea lui, un singur proces a rămas, iar utilizatorul a confirmat că prima fereastră permite navigarea normală prin articole cu JAWS. După închiderea primei instanțe, procesul s-a terminat și aceeași copie a pornit din nou cu listele încărcate. Testele sintetice verifică excluderea concurentă și eliberarea mutexului. Nu s-a făcut comparație exhaustivă a fișierelor profilului și nu se deduce compatibilitatea NVDA din această probă.
5. [x] **Backup fidel și restaurare verificată (A05) — verificat automat.** Backupul păstrează preferințele nesensibile, inclusiv alertele, sincronizarea la pornire și modurile de citire; cheile API și sesiunea NewsBlur sunt excluse. WorkflowSmoke compară proprietățile, testează serializarea JSON/restaurarea sintetică și reaplicarea scurtăturilor, temei și timerului periodic. Nu s-a folosit profil personal; importul prin dialog într-o instalare reală nu a fost testat manual.
6. [x] **Actualizare și oprire sigure (A04) — verificat automat și confirmat funcțional de utilizator în versiunea curentă.** Actualizatorul acceptă numai perechea exactă instalator-versionat/`.sha256` sau perechea canonică `OrizontSetup.exe`/`.sha256`; descarcă întâi suma, verifică dimensiunea, SHA-256 și semnătura PE, apoi pregătește fișierul într-un director temporar unic. Erorile HTTP/descărcare sunt distincte de „aplicație la zi”. Instalatorul nu pornește din fereastra dialogului: Orizont își execută fluxul normal de oprire și salvare, iar numai după salvarea feedurilor și setărilor pornește instalatorul verificat. Dacă salvarea sau pornirea eșuează, aplicația rămâne deschisă; pachetul temporar se curăță. CoreSmoke verifică assetul SHA listat înaintea EXE, lipsa instalatorului, HTTP 403/503, eticheta de versiune absentă, starea „la zi”, SHA/PE corecte, hash greșit, descărcare incompletă, curățarea temporarelor și ordinea salvare–pornire–închidere inclusiv eșecul salvării. Utilizatorul confirmă că funcția merge în versiunea cea mai recentă. Nu s-a făcut instalare reală de probă; aceasta rămâne separată și necesită avertizare și aprobare.
7. [x] **Citire vocală AI consecventă (A06) — verificată automat și confirmată practic de utilizator cu JAWS.** Răspunsul AI deschis din Cititor Orizont primește același `SpeechService` folosit de fereastra principală; fereastra de răspuns respinge explicit lipsa serviciului vocal. `WorkflowSmoke` verifică legătura fără profil, rețea sau fereastră vizibilă. La 27 septembrie 2026, utilizatorul a confirmat că funcționează după verificarea solicitată pe ambele trasee: F9 pornește/pune pe pauză/continuă, iar Escape oprește citirea. Confirmarea nu se extinde automat la NVDA.
8. [x] **Traducere, export și proveniență unitare (A08) — acceptat funcțional de utilizator; confirmat retrospectiv la 1 octombrie 2026.** Contextul comun păstrează textul original și afișat, sursa, furnizorul și limba. DeepL din panoul principal folosește același resolver al textului ca cititorul; revenirea la original elimină furnizorul/limba traducerii. Copierea articolului complet, e-mailul, WhatsApp, exportul TXT/RTF, rezultatul Google și documentul AI folosesc atribuirea și sursa comune; traducerea indică furnizorul și limba, iar trunchierea păstrează footerul. Utilizatorul a confirmat că scenariile cu traduceri și texte lungi au fost verificate de-a lungul timpului, astfel încât nu i se cere reluarea lor pentru audit. Confirmarea de azi este retrospectivă; cititorul de ecran și matricea exactă de ferestre/acțiuni nu au fost specificate și nu li se atribuie aici o acceptare distinctă. CoreSmoke 145/145 acoperă inclusiv encoding/decoding mailto și WhatsApp, diacritice, caractere rezervate, rânduri și păstrarea footerului la trunchiere. Checklistul E9 rămâne pentru regresii viitoare, nu blochează acceptarea curentă.
9. [ ] **Controlul cererilor Google Translate simultane (A09) — implementat local și verificat automat; confirmare practică parțială.** O singură poartă comună acoperă fereastra principală și Cititor Orizont; a doua activare nu pornește alt apel și anunță că traducerea este în curs. Refuzul confirmării eliberează poarta și anunță anularea. Închiderea aplicației anulează tokenul transmis serviciului, iar închiderea Cititorului oprește fluxul și împiedică afișarea rezultatului/erorii după închidere; schimbarea articolului selectat anulează traducerea din fereastra principală. Poarta se eliberează după terminarea apelului, nu cât timp utilizatorul citește dialogul rezultat. `WorkflowSmoke` simulează activări rapide, reluarea după succes/refuz/eroare și anularea la închidere fără rețea sau date de profil. Utilizatorul a confirmat o traducere reală, iar acum a confirmat că JAWS 2026 rostește anunțul statusului în rezultatul Google Translate. Focusul, DeepL, activarea simultană, refuz/reîncercare și anularea la închidere nu sunt validate practic.
10. [ ] **Localizare dincolo de catalog (A07) — implementată local și verificată automat; acceptarea manuală rămâne deschisă.** Au fost localizate textele dinamice din exporturi, validări DeepL, extragerea conținutului, actualizator și instalator; testele acoperă toate cele opt limbi. Acceptare: catalog complet, exporturi și mesaje generate de aplicație în limba aleasă, fără regresii ale formatării sau comenzilor. Verificarea strictă nu raportează chei/formatări/termeni lipsă, dar nu certifică naturalețea traducerilor. Rămân verificarea practică JAWS și, unde se poate, revizia lingvistică umană; detaliile tehnice provenite direct de la Windows/servicii externe pot rămâne în limba lor de origine.
11. [ ] **Performanță măsurată în condiții realiste (A11) — repere sintetice pentru date și lista WPF; reacția interfeței afișate rămâne neverificată.** `ScaleSmoke` măsoară căutarea, serializarea/scrierea unui snapshot și exportul TXT/RTF pentru 24 de articole cu câte 256 KiB atât în `Content`, cât și în `FullContent`; trei eșantioane și mediane, fișiere exclusiv temporare. În ultima rulare din 30 septembrie 2026, medianele au fost: căutare 79,1 ms, serializare JSON 112,0 ms, înlocuire snapshot temporar 12,8 ms pentru 16.205.415 bytes, export TXT 1,9 ms și RTF 4,1 ms; diferențele dintre rulări confirmă că sunt repere locale, nu praguri universale. În aceeași suită, lista Articole și șablonul XAML reale au fost măsurate off-screen cu 1.000 de articole sintetice, inclusiv texte integrale: layoutul inițial a fost 968,9 ms la prima probă și 579,0 ms la rerulare; numai 5 containere din 1.000 au fost materializate, iar `VirtualizingStackPanel` este activ și verificat automat. Fereastra nu a fost afișată, profilul nu a fost încărcat, iar timpul nu reprezintă reacția percepută de utilizator. Nu măsoară salvarea prin profilul real, focalizarea sau latența tastaturii/JAWS. Nu am optimizat codul, deoarece testele nu au demonstrat un blocaj. Acceptare rămasă: probă practică a interfeței afișate, navigării/focusului și textului lung, fără pierderi de date sau blocări; nu se face migrare de stocare nejustificată.
12. [x] **Trasabilitate, documentare și centralizarea acceptărilor (A12) — închis local la 1 octombrie 2026.** [Registrul scurt de acceptare](ACCEPTANCE-STATUS.md), această foaie, [starea proiectului](PROJECT-STATUS.md), checklistul de regresie și [jurnalul](../WORKLOG.md) disting dovezile automate, confirmările utilizatorului și limitele. Totalul curent este 8/12 puncte închise local; A02, A09, A07 și A11 rămân deschise, cu criteriile și pașii rămași enumerați. A12 închis înseamnă că rezultatele și acceptările disponibile au fost centralizate, nu că întregul audit sau distribuția publică sunt certificate. Curățarea Git prin normalizarea `.gitattributes` este necesară, dar separată și fără termen stabilit.

### Cum consemnăm progresul

1 octombrie 2026 — A12 închis local ca etapă de consolidare. Utilizatorul confirmă retrospectiv că verificările traducerilor și textelor lungi au fost făcute în repetate rânduri; A08 este acceptat funcțional, fără a-i cere repetarea. Nu se inventează data, cititorul de ecran sau combinația exactă de scenarii pentru aceste verificări istorice. E9 rămâne pentru regresii viitoare. Registrul și documentația reflectă acum 8/12 puncte închise local; A02, A09, A07 și A11 rămân deschise cu pașii lor concreți. Executabilul nu s-a recompilat, nu s-a creat distribuție. Normalizarea `.gitattributes` rămâne separată, necesară și fără termen stabilit.

1 octombrie 2026 — punctul 4/A03 închis local după proba practică pe executabilul autonom: dialogul celei de-a doua lansări a fost anunțat de JAWS 2026; la închiderea lui a rămas un singur proces, iar utilizatorul a confirmat navigarea normală în prima fereastră. Prima instanță s-a închis normal, apoi aplicația a repornit cu feedurile și articolele afișate. Fără modificări de cod sau distribuție. A02 rămâne următorul punct P1 deschis.

2 octombrie 2026 — A09, confirmarea barei de stare: utilizatorul confirmă că bara apare în fereastra rezultatului traducerii și că JAWS 2026 rostește mesajul așteptat pentru furnizor și limba rezultatului Google Translate. Confirmarea nu stabilește comportamentul focusului și nu acoperă DeepL, cererile simultane, refuz/reîncercare ori anularea la închidere. A09 rămâne deschis pentru aceste probe. Actualizate checklistul manual și registrele de acceptare/stare; fără modificări de cod, build nou sau distribuție.

1 octombrie 2026 — A02, transfer local→NewsBlur și timer periodic: corectată inversarea comenzilor de citit/necitit; CoreSmoke 132/132 și WorkflowSmoke 148/148 au trecut, fără publicare. Pe același articol real, marcarea locală citit și apoi necitit a fost sincronizată manual; pentru fiecare transfer, interogarea independentă NewsBlur a confirmat valoarea `read_status` așteptată. În test temporar, automatizarea setată la minimul de 15 minute a pornit la 15:35:51, 4 secunde după intervalul configurat. Oglindire: 2 feeduri trimise, 0 eșuate; articolizare: 58 feeduri NewsBlur verificate, 7 fallback RSS, toate cele 7 reușite/0 erori, 15 articole importate și 16 noi prin RSS. Nicio ștergere remote; rezumatul consemnează 305 articole expirate ignorate local. Setările au fost restaurate și reverificate: automat dezactivat, 30 de minute, sincronizarea feedurilor/folderelor la pornire dezactivată și articolelor/stărilor la pornire activată; căutarea a fost golită și filtrul inițial „De citit mai târziu” restabilit. La sincronizarea de pornire din aceeași sesiune, 244 articole au fost importate din NewsBlur; regula locală existentă de păstrare la o zi a șters local 1 articol obișnuit expirat, păstrând favoritele și Mai târziu; NewsBlur nu a fost modificat prin ștergere. La momentul acelei probe încă nu fusese testată schimbarea remote→local; proba controlată ulterioară este consemnată separat. Testul pe al doilea calculator rămâne deschis.

1 octombrie 2026 — A02, probă live NewsBlur→Orizont: preflight-ul read-only a găsit un articol recent din `adevarul.ro` cu starea necitit concordantă local/remote și repere de bază stabile. Starea remote a fost schimbată temporar la citit; pornirea aplicației cu sincronizarea articolelor/stărilor activă a persistat local `IsRead=true`, `NewsBlurLastRead=true` și `NewsBlurLastLocalRead=true`. Oglindirea feedurilor/folderelor, bifa de actualizare RSS independentă la pornire, auto-sync, curățarea automată și verificarea actualizărilor au fost oprite temporar. Ciclul NewsBlur poate încerca totuși RSS ca fallback pentru feedurile cu erori; accesarea fallback-ului nu a fost măsurată în această probă. La final, starea NewsBlur a fost readusă la necitit, aplicația închisă, iar `feeds.json` și `settings.json` restaurate și verificate identice prin SHA-256 față de backupurile temporare; acestea au fost apoi eliminate. Proba validează tehnic direcția remote→local pe profilul curent, nu anunțurile JAWS și nici sincronizarea între două calculatoare. A02 rămâne deschis pentru cele două erori structurale și testul pe al doilea PC.

1 octombrie 2026 — diagnostic TLS/NuGet: `curl.exe` eșuează cu `SEC_E_NO_CREDENTIALS` către mai multe domenii HTTPS numai în terminalul izolat; către `api.nuget.org` răspunde HTTP 200, cu certificat verificat, în afara izolării. Restaurarea aplicației cu `NuGetAudit=true` și lista vulnerabilităților incluzând dependențele tranzitive au reușit; nu sunt vulnerabilități cunoscute raportate în sursa curentă. Nu schimbăm TLS global și nu dezactivăm auditul în proiect; Full-ul anterior rămâne valid ca test funcțional, dar nu ca audit. Verificarea trebuie repetată periodic într-un mediu cu acces HTTPS normal.

1 octombrie 2026 — A08, partajarea cu e-mail/WhatsApp: extins CoreSmoke de la 140 la 145 verificări. Testele noi verifică encoding/decoding pentru diacritice, caractere rezervate URI și rânduri normalizate, precum și trunchierea corpului lung la limitele e-mail/WhatsApp cu footerul complet (aplicație, furnizor, limbă, sursă). `CoreSmoke` a trecut 145/145; nu s-au lansat aplicații externe și nu s-au modificat sursele aplicației. Confirmarea practică JAWS și utilizarea efectivă a e-mailului/WhatsApp rămân deschise.

1 octombrie 2026 — punctul 12/A12: Full reluat după corectarea `WorkflowSmoke`, într-un checkout Git detașat de la `a870078`, pentru a proteja executabilul autonom. Ambele builduri au avut 0 avertismente/erori; toate cele opt suite și validatorii au trecut, inclusiv WorkflowSmoke 148/148, ScaleSmoke 20/20 și localizarea strictă în opt limbi. `NuGetAudit=false` a evitat blocajul TLS al indexului, deci nu este audit de vulnerabilități. Hashurile copiei principale au rămas identice, folderul de test a fost verificat și eliminat, iar procedura sigură este în `BUILDING.md`. Fără distribuție sau test JAWS nou; A12 rămâne deschis pentru acceptările practice/lingvistice.

1 octombrie 2026 — punctul 12/A12: creat [registrul curent de acceptare](ACCEPTANCE-STATUS.md) pentru toate cele 12 puncte, distinct de cronologia din `PROJECT-STATUS` și `WORKLOG`. Actualizate cele opt ghiduri pentru furnizorii AI, traducere, modurile cititorului, export și conținutul backupului. Validatorul ghidurilor și controlul codării trec; revizia lingvistică umană nu este declarată. Raportul tehnic de eroare scrie textul excepției, deci ghidurile cer verificarea lui înainte de partajare. Full nu a fost rerulat după corectarea `WorkflowSmoke`, fiindcă modul lui implicit ar recompila peste copia autonomă păstrată; este necesar un traseu sigur de verificare. Punctul 12 rămâne deschis până la acea probă și la acceptările practice restante.

28 septembrie 2026 — punctul 2/A01: utilizatorul a confirmat că verificarea practică a păstrării identității articolului funcționează, după scenariul recomandat cu JAWS. Punctul este închis local. Pentru punctul 3/A02, utilizatorul a autorizat testarea pe contul curent. Testarea a confirmat că toate opțiunile NewsBlur oprite suprimă oglindirea; activarea exclusivă a feedurilor/folderelor produce anunțul „56 reușite, 2 cu eroare”; activarea exclusivă a articolelor/stărilor sincronizează articolele, iar rezumatul final cu stări preluate/trimise este acum confirmat de utilizator. Transferul real al unei stări și sincronizarea periodică mai trebuie verificate. Intervalul periodic normal de 30 de minute nu se schimbă.

28 septembrie 2026 — punctul 8/A08: extins `WorkflowSmoke` cu verificări ale contextului de distribuire din fereastra principală și Cititor Orizont, ale textului partajat de fereastra Google și documentelor AI traduse/obișnuite. `WorkflowSmoke` a trecut 131/131; `CoreSmoke` 127/127. Aceste verificări sunt sintetice, fără ferestre vizibile, rețea, profil, clipboard sau lansarea aplicațiilor de e-mail/WhatsApp. Acceptarea manuală JAWS rămâne parțială; scenariile neconfirmate sunt enumerate la punctul 8 și în checklist.

28 septembrie 2026 — punctul 8/A08: utilizatorul a confirmat că subsolul cu linkuri apare în rezultatul verificat din Cititor Orizont. Formatul și modul de citire nu au fost precizate; confirmarea este limitată la prezența linkurilor.

29 septembrie 2026 — punctul 8/A08: utilizatorul a confirmat că ambele variante de salvare din Cititor Orizont, TXT și RTF, se comportă foarte bine și că bara de stare anunță informațiile necesare despre conținutul articolului și alte stări relevante. Accesibilitatea găsirii comenzilor cu tastatura și modurile Text/WebReader nu au fost precizate.

29 septembrie 2026 — convenție de testare: utilizatorul folosește în general JAWS 2026 și foarte rar NVDA. Pentru confirmările practice, se consideră JAWS 2026 implicit dacă utilizatorul nu precizează altfel; verificarea NVDA rămâne separată și nu se deduce automat.

29 septembrie 2026 — punctul 9/A09: implementată poarta comună de cereri, anularea și protecția împotriva rezultatelor după închidere. Quick a trecut, inclusiv `WorkflowSmoke` 148/148. Nu s-a făcut apel real la Google Translate.
30 septembrie 2026 — utilizatorul a decis să amâne confirmarea practică JAWS pentru A09 și să continue cu punctul următor, A07 (localizare dincolo de catalog). A09 rămâne implementat local și verificat automat, dar deschis pentru confirmarea practică ulterioară.

30 septembrie 2026 — punctul 10/A07: scanarea a găsit și corectat mesaje generate de aplicație rămase în română în datele exportate, validarea exportului, erorile de extragere a textului, verificarea/descarcarea actualizării și mesajele instalatorului (inclusiv numele comenzii de dezinstalare). Au fost adăugate verificări pentru toate cele opt culturi. `verify-source.ps1 -Mode Quick -NoRestore` a trecut; LocalizationSmoke: 1.419 resurse/1.294 șiruri UI, iar validatorul strict a raportat zero chei lipsă/suplimentare, erori de format/termeni/structură, română rămasă, marcatori interni sau mojibake în fiecare cultură. CoreSmoke 127/127, WorkflowSmoke 148/148, RulesSmoke 42/42, ShortcutsSmoke 95/95, AiProviderSmoke 47/47, eSpeak 132 voci/104 variante; ScaleSmoke 12/12 cu 50.000 de articole sintetice; paginile publice 8/8. Build Release și buildul proiectului instalatorului au reușit cu 0 erori; NU1900 semnalează doar indisponibilitatea indexului online de vulnerabilități NuGet. A07 rămâne deschis până la verificarea practică JAWS și revizia umană a calității limbii; testele automate nu dovedesc acestea. Fără distribuție, release, commit sau push.

30 septembrie 2026 — punctul 11/A11: `ScaleSmoke` extins cu un reper sintetic pentru text integral mare. Pentru 24 de articole × 262.144 caractere în fiecare dintre `Content` și `FullContent`, prima rulare a dat mediane de 64,1 ms la căutare, 58,1 ms la serializare JSON, 6,6 ms la scriere și înlocuire atomică de snapshot (16.205.414 bytes), 2,2 ms la export TXT și 4,8 ms la export RTF. Rulările ulterioare au variat; ultima a dat 79,1 / 112,0 / 12,8 ms (16.205.415 bytes) / 1,9 / 4,1 ms, fără a stabili praguri de acceptare. Testul verifică potrivirile, round-trip-ul complet și sursa în exporturi, folosind numai un folder temporar unic sub `%TEMP%`. Adăugată și măsurarea off-screen a listei Articole și a șablonului XAML reale: 1.000 de articole sintetice, layout inițial 968,9 ms la prima probă și 579,0 ms la rerulare; 5 containere vizibile materializate din 1.000, cu `VirtualizingStackPanel` verificat automat. Fereastra nu a fost afișată și `Window_Loaded` nu a fost rulat; profilul, feedurile și rețeaua nu au fost accesate. Aceasta dovedește materializarea virtualizată a rândurilor în test, nu reacția interfeței afișate, focalizarea ori comportamentul JAWS. Nu s-au făcut optimizări. Măsurarea prin `FeedStore` cu profil separat și proba practică de interfață rămân deschise; nu se rulează aplicația pe profilul personal.

28 septembrie 2026 — confirmare practică A08: utilizatorul a verificat că „Copiază articolul complet” din Cititor Orizont include linkul către pagina aplicației și adresa sursei. Modul cititorului și cititorul de ecran folosit nu au fost precizate; verificarea acestora rămâne deschisă. Următorul test manual propus: export TXT și confirmarea subsolului în fișier.

28 septembrie 2026 — export TXT/RTF adăugat în Cititor Orizont: comenzile sunt disponibile atât în meniul contextual `Shift+F10`, cât și în meniul de sus „Cititor”, în ambele moduri Text/WebReader. Se folosește folderul de export configurat și contextul curent al articolului, inclusiv textul tradus, furnizorul, limba și footerul comun cu pagina aplicației și sursa. `WorkflowSmoke` 136/136, `CoreSmoke` 127/127, `LocalizationSmoke` 1.390 resurse/1.265 referințe UI; build Release 0 erori, cu avertismentul neblocant NU1900. Confirmarea manuală cu cititorul de ecran și verificarea anunțului de salvare rămân necesare; punctul 8 nu este închis.

Rezultatul primei sesiuni, 27 septembrie 2026: punctul 2 fixează articolul și adresa în callbackuri, ignoră rezultatele depășite după schimbarea selecției/cererii ori închidere și reverifică selecția după salvare. Punctul 3 respectă cele două bife de pornire, păstrează actualizarea RSS separată când sincronizarea articolelor NewsBlur este oprită și configurează sincronizarea periodică după operațiile de pornire. Cele 64 de combinații ale opțiunilor sunt testate fără server. Nu au fost modificate logica de oglindire/dezabonare NewsBlur, meniurile, scurtăturile, vocea, footerul sau datele personale. Confirmarea practică se urmărește în MANUAL-REGRESSION-CHECKLIST; punctele 2 și 3 nu sunt bifate drept închise încă.

27 septembrie 2026 — punctul 8: a fost implementat un context comun de distribuire pentru original/tradus, sursă, furnizor și limbă; DeepL din panoul principal folosește resolverul comun, iar restaurarea originalului curăță atribuirea veche. Copierea documentului, exportul TXT/RTF, traducerea Google, distribuirea articolelor și documentul AI păstrează proveniența și limba; rezultatul Google oferă și copierea documentului cu footer. Quick a trecut cu CoreSmoke 127, WorkflowSmoke 125, RulesSmoke 42, ShortcutsSmoke 95, AiProviderSmoke 47, LocalizationSmoke 1.390 resurse/1.266 șiruri, eSpeak 132/104 și validatorii. Buildul Release are 0 erori și avertismentul NU1900 de verificare online NuGet. Utilizatorul a confirmat ulterior cu JAWS trei trasee: copierea traducerii în panoul principal cu atribuirea completă, revenirea la original fără atribuirea traducerii și copierea articolului cu footer din fereastra rezultatului Google. JAWS/NVDA și serviciile online nu au fost testate automat; celelalte trasee manuale (Cititor Text/WebReader, AI, export și e-mail/WhatsApp, inclusiv trunchierea) rămân deschise.

27 septembrie 2026 — punctul 6: actualizatorul a fost întărit pentru selectarea exactă a instalatorului, verificarea SHA-256/PE/dimensiunii, raportarea explicită a erorilor și pornirea numai după salvarea normală a datelor. CoreSmoke verifică aceste ramuri cu răspunsuri HTTP și executabil sintetic, fără acces la rețea, profil ori installer real. WorkflowSmoke a rămas 117/117, CoreSmoke este 120/120, iar validarea Full a trecut. Sunt actualizate mesajele din toate cele opt limbi. Utilizatorul confirmă că funcția merge în versiunea curentă. Nu s-a efectuat instalare reală de probă.

Sesiunea următoare, 27 septembrie 2026: punctul 5 a fost corectat și verificat automat prin testele sintetice. La aprobarea utilizatorului s-a implementat și punctul 4 cu politică de o singură instanță, iar testul concurenței trece; verificarea manuală a dialogului de a doua pornire rămâne deschisă. Detaliile și limitele sunt consemnate în WORKLOG și PROJECT-STATUS.

- Stări permise: **planificat**, **în lucru**, **implementat și verificat automat**, **așteaptă verificare manuală**, **închis** sau **blocat**, cu motiv. O bifă se marchează numai când criteriile aplicabile sunt îndeplinite; nu doar după compilare.
- ROADMAP păstrează această listă canonică; PROJECT-STATUS indică punctul curent, ce este validat și ce mai lipsește; WORKLOG păstrează fiecare intervenție, fișierele, testele, rezultatele și eventualul executabil.
- Înaintea fiecărei corecții enumerăm comportamentele existente de protejat. Pentru risc semnificativ avertizăm utilizatorul și cerem acord pentru izolare, conform AGENTS.md.
- După schimbările funcționale necesare compilăm în locația permanentă și oferim linkul executabilului. Modificările exclusiv documentare nu cer recompilare. Nicio distribuție nouă fără cerere expresă.
- Următoarea verificare: confirmarea țintită a punctelor 2–4 cu JAWS/NVDA; punctul 4 are nevoie de un test cu două lansări reale, fără importarea sau modificarea profilului. Pentru punctul 6, utilizatorul a confirmat funcționarea actualizatorului în versiunea curentă; instalarea reală de probă nu s-a făcut și rămâne o verificare separată. Punctul 5 este verificat automat; restaurarea prin interfață într-un profil de test rămâne opțională și recomandată.

### După consolidare — idei neangajate în implementare

Backupuri rotative, anularea ștergerilor/coș local, diagnostic accesibil NewsBlur, anulare comună a operațiilor și afișarea provenienței conținutului. Vor primi cerințe și aprobare separat; nu întârzie remedierile de mai sus și nu reintroduc funcțiile retrase de utilizator.

## 27 septembrie 2026 — Consolidare propusă în urma auditului

Auditul cerut de utilizator este în `AUDIT-2026-09-27.md`. La data raportului inițial, constatările A01–A12 erau deschise și nemodificate; textul de mai sus reflectă progresul ulterior. Ordinea inițială recomandată pentru remediere: (1) identitatea articolului, respectarea bifelor NewsBlur, coordonarea stocării și fidelitatea backupului; (2) actualizare/închidere sigură, izolat; (3) paritate cititor/AI/traducere/export și localizarea ieșirilor neacoperite; (4) o singură intrare de verificare cu toate suitele și teste de integrare, construită odată cu remedierile; (5) performanță măsurată, documentație curentă clară și punct de revenire versionat. Nu s-a început o rescriere, distribuție sau publicare.

Funcții viitoare numai ca propuneri: backup rotativ, anulare/coș pentru operații destructive, diagnostic accesibil NewsBlur, anularea cererilor și proveniență unitară a conținutului. Nu se reintroduc funcțiile retrase de utilizator. Normalizarea Git rămâne separată și fără termen fix.

## 27 septembrie 2026 — Corecție închisă: footer pentru distribuirea AI

Răspunsurile AI și traducerile generate de furnizorul AI folosesc acum același footer transparent la copierea documentului, export, e-mail și WhatsApp; traducerea identifică furnizorul, iar sursa articolului rămâne atașată și după scurtarea textului pentru URI. Verificările automate și compilarea locală au trecut, iar utilizatorul a confirmat că footerul funcționează în distribuirea testată. Canalul și cititorul de ecran nu au fost precizate, deci validarea JAWS/NVDA nu se consideră închisă. Nu se creează distribuție nouă fără solicitare expresă.

## 26 septembrie 2026 — Sarcină viitoare: normalizarea Git

Normalizarea liniilor LF/CRLF prin `.gitattributes` rămâne planificată, dar fără termen fix. Se va executa ulterior, numai când arborele este curat, într-un commit separat și revizuit; până atunci nu se rulează `git add --renormalize` și nu se amestecă această operație cu funcționalități sau distribuții.

## 26 septembrie 2026 — Etape ulterioare executate în siguranță

Au fost închise local trei subetape cu risc redus: pregătirea `.gitattributes` fără renormalizare în masă, testarea sintetică la scară și auditul paginilor publice. `ScaleSmoke` acoperă 50.000 de articole în 100 de feeduri și 12 verificări, fără rețea sau date personale. Auditul local confirmă 8 pagini publice localizate, linkuri de instalator/portabil 1.6.0, metadate SEO, capturi, `robots.txt` și sitemap; formularea spaniolă depășită despre alerte după cuvinte-cheie a fost corectată.

Verificarea strictă a localizării a trecut pentru toate culturile după acceptarea denumirilor locale legitime ale modificatorilor de tastatură (`Maj`, `Strg`, `Umschalt`). Build-ul Release, testele automate, encodarea, ghidurile și eSpeak au trecut. Renormalizarea `.gitattributes` rămâne o operație separată, de făcut doar într-un arbore curat și cu revizuire; nu s-a creat distribuție și nu s-a publicat.

Următorul pas pentru candidatul 1.6.1 este să fie verificate practic punctele încă deschise din `ACCEPTANCE-STATUS.md`, apoi să fie revizuite notele și localizările. Normalizarea `.gitattributes` rămâne planificată separat, fără termen. Orice creare de distribuție sau publicare cere în continuare o solicitare expresă.

## 26 septembrie 2026 — Scurtături configurabile promovate în versiunea de lucru

Etapa de configurare a scurtăturilor a fost promovată din copia izolată în versiunea de lucru. Următorul control înainte de orice distribuție este o verificare manuală cu JAWS a configuratorului, a salvării după repornire și a rutării în fereastra principală, lista articolelor, Cititor Orizont și conversația AI. Verificările automate au trecut: ShortcutsSmoke 95, CoreSmoke 103, RulesSmoke 42, LocalizationSmoke 1.320/1.224 și build Release fără erori sau avertismente.

Comenzile vocale rămase sunt F9, Shift+F9 și Escape; Ctrl+Alt+V/P/S nu mai sunt prezentate sau rutate. După confirmarea manuală, se poate evalua o compilare de test locală mai largă; nu se creează distribuție decât la cererea expresă a utilizatorului.

## 26 septembrie 2026 — Etapă închisă: validare JAWS

Utilizatorul a verificat cu JAWS executabilul stabil și a confirmat funcționarea conform așteptărilor. Configuratorul de scurtături, salvarea, rutarea în liste și ferestre, Cititor Orizont, citirea vocală, setările vocale, maximizarea și fereastra AI sunt validate. Următoarea decizie poate fi fie o îmbunătățire nouă, fie pregătirea unei distribuții, dar distribuția necesită cerere expresă.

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

Confirmare din 24 septembrie 2026: ghidul de scurtături cu căutare, deschis prin F1, a fost testat de utilizator și confirmat funcțional. Etapa este închisă pentru utilizarea confirmată; verificarea separată cu alte cititoare de ecran și în toate limbile nu este implicit certificată.

## AI multifurnizor — OpenAI și Mistral confirmate, DeepSeek pregătit pentru test (27 septembrie 2026)

OpenAI a fost transferat din experiment în versiunea de lucru și confirmat de utilizator. Mistral a fost apoi integrat și utilizatorul a confirmat că este în regulă; nu a precizat cititorul de ecran sau fiecare scenariu testat. Gemini rămâne furnizorul implicit, inclusiv pentru profilurile existente. DeepSeek este adăugat acum în selectorul și rutarea AI a buildului local și așteaptă testul utilizatorului cu cheia proprie.

- Setările AI oferă Gemini/OpenAI/Mistral/DeepSeek, alegerea furnizorului implicit, panouri separate, chei API protejate local și modele distincte. DeepSeek are legătură către pagina oficială de chei și test prin GET `/models`, fără articol; generarea și continuarea folosesc POST `/chat/completions`, conform [documentației oficiale pentru modele](https://api-docs.deepseek.com/api/list-models/) și [Chat Completions](https://api-docs.deepseek.com/api/create-chat-completion/).
- Rezumatul, traducerea, explicația, ideile principale, întrebarea liberă și continuarea folosesc furnizorul implicit în lista principală și Cititor Orizont. OpenAI folosește Responses API cu `store=false`; Mistral și DeepSeek folosesc Chat Completions. Textul articolului este transmis numai la o acțiune AI inițiată de utilizator.
- Cheile nu intră în backup. Restaurarea păstrează setările locale ale furnizorilor și cheile protejate ale acestui calculator; testele verifică excluderea credentialelor DeepSeek.
- Verificări: `AiProviderSmoke` 47 (identificatori/setări/backup și HTTP simulat pentru OpenAI, Mistral și DeepSeek), `CoreSmoke` 103, `LocalizationSmoke` 1.382 resurse/1.261 șiruri UI și validator complet pentru opt limbi. Build Release: 0 erori; avertismentele NU1900 provin din inaccesibilitatea indexului online de audit NuGet. Niciun API nu a fost apelat cu o cheie reală.
- De verificat manual: introdu cheia DeepSeek, testează conexiunea și salvează; verifică modelul ales, un răspuns și continuarea conversației din lista principală și Cititor Orizont, apoi confirmă furnizorul implicit și focusul/anunțurile cu JAWS sau NVDA. Testele automate nu substituie verificarea manuală.
- Selector per conversație și Claude sunt în afara acestei etape. Nu se creează distribuție fără cerere expresă.

## Localizare la 23 septembrie 2026 — reparată, validată automat

Feedback ulterior al utilizatorului: engleza pare în regulă în zonele verificate. Celelalte limbi rămân validate automat, fără confirmare manuală pentru această rundă.

Auditul inițial a găsit 255 referințe fără resurse, texte netraduse și codare deteriorată. După corectare, fiecare limbă are 1.250 chei și acoperă toate cele 1.165 referințe UI detectate. Validatorul complet, verificarea tuturor valorilor compilate în opt limbi, CoreSmoke (71/71) și buildul Release trec. Au fost corectate și mesajele NewsBlur în engleză din resursa română. Rămâne confirmarea manuală țintită JAWS/NVDA și, pentru calitatea lingvistică fină, revizia de către vorbitori nativi. Detalii în WORKLOG.md. Nu s-a creat distribuție.

La 19 septembrie 2026 a fost publicată oficial versiunea 1.6.0 pe GitHub (release public `v1.6.0`, codul sursă pe ramura `main`, installerul complet autonom `OrizontSetup-1.6.0.exe` și arhiva portabilă `Orizont-RSS-1.6.0-win-x64.zip`, cu sumele lor SHA-256) și pe pagina GitHub Pages în toate cele 8 limbi. La 20 septembrie 2026, PR-ul oficial WinGet (`microsoft/winget-pkgs#431971`) a fost actualizat direct la versiunea 1.6.0, iar în aplicație au fost adăugate modul de citire WebReader (WebView2, comutare cu `Ctrl+Shift+F8`), restructurarea pe 7 categorii a ferestrei Setări și restaurarea completă a footerului de partajare cu separare clară de rând liber.

La 21 septembrie 2026, comutarea între modul Text și WebReader cu `Ctrl+Shift+F8` a fost confirmată manual de utilizator ca funcțională.

## Situația curentă

La 22 septembrie 2026, funcția de alerte/căutare după cuvinte-cheie pentru articole a fost retrasă complet la cererea utilizatorului. Căutarea locală generală și descoperirea feedurilor după subiect rămân disponibile.

Tot la 22 septembrie 2026 a fost eliminată vizualizarea virtuală redundantă `River of News`, deoarece afișa aceeași listă globală de articole necitite ca `Ctrl+Shift+U`. Comanda `Ctrl+Shift+U` rămâne calea unică și documentată pentru această listă.

Verificarea a trecut: build Release separat fără erori, CoreSmoke 71/71, verificarea codării text și `git diff --check` fără erori. Nu s-a creat distribuție; executabilul local de test este `bin/Release/net8.0-windows10.0.17763.0/Orizont.exe`.

Locația permanentă pentru compilările locale validate este `bin/Release/net8.0-windows10.0.17763.0/`; executabilul testat a fost mutat acolo după verificarea SHA-256, iar folderele temporare de test nu mai sunt folosite.

Folderele temporare de test rămase au fost eliminate controlat; nu s-a creat distribuție.

Utilizatorul a confirmat manual că aplicația funcționează după curățare, din locația permanentă.

La 22 septembrie 2026 a fost efectuată curățenia controlată a artefactelor de build. Au fost păstrate numai fișierele Release necesare executabilului local de test; codul sursă, documentația, resursele, manifestele și istoricul au fost păstrate integral. Restaurarea a avut doar avertismentul neblocant `NU1900` privind indexul de vulnerabilități NuGet, iar CoreSmoke a trecut cu 71/71.

La 22 septembrie 2026, deschiderea articolului în Cititor Orizont marchează automat articolul și copiile duplicate ca citite, actualizează lista și salvează starea înainte de afișarea ferestrei. Dacă nu există conținut valid și nici fallback local, marcarea nu se face prematur.

Confirmare manuală cu JAWS la 22 septembrie 2026: opțiunile per feed pentru modul standard/Cititor Orizont și marcarea automată ca citit sunt funcționale.

La 22 septembrie 2026 a fost adăugată alegerea per feed a destinației pentru comanda „Deschide și citește” și pentru tasta Enter: setarea generală, modul standard sau Cititor Orizont. Preferința este locală și este inclusă în backup; în vizualizările agregate se folosește feedul sursă, iar în lipsa unei asocieri sigure se aplică setarea generală. Buildul Release și CoreSmoke (71/71) au trecut; verificarea manuală JAWS/NVDA rămâne necesară.

La 16 septembrie 2026, au fost aduse îmbunătățiri majore pe canalul de accesibilitate și parsare: bara de stare emite notificări UIA native (`RaiseNotificationEvent`), navigarea pe liste (`Ctrl+1`, `Ctrl+2`, `F6`) poziționează focusul nativ direct pe `ListBoxItem`-ul selectat, iar motorul RSS/Atom acceptă fusuri orare textuale și XML cu caractere speciale.

La 15 septembrie 2026, documentația a fost aliniată la starea reală a proiectului, iar lista fixă de regresie manuală pentru JAWS/NVDA este disponibilă în `docs/MANUAL-REGRESSION-CHECKLIST.md`. Codul aplicației nu a fost modificat în această etapă; nu s-a creat distribuție și nu s-au schimbat date locale sau NewsBlur.

În aceeași rundă, utilizatorul a confirmat cu JAWS 2026 că funcțiile din checklist, cu excepția verificării vizuale a temelor de contrast, funcționează conform așteptărilor. Rămân deschise doar confirmarea vizuală a temelor cu ajutorul unei persoane văzătoare și, dacă va fi necesar, o retestare NVDA.

La 15 septembrie 2026 a fost implementat footerul de atribuire pentru partajarea prin e-mail și WhatsApp. Acesta este localizat, include pagina de prezentare și sursa originală și menționează DeepL sau Google Translate numai când textul distribuit este tradus. Rezultatul Google Translate poate fi partajat direct din fereastra traducerii.

La 13 septembrie 2026, linkul versiunii portabile a fost corectat în toate cele opt limbi pentru descărcarea directă a arhivei ZIP 1.5.4. Commitul `7606912` a fost publicat pe `main`, iar pagina GitHub Pages live a fost verificată; linkul instalatorului a rămas neschimbat.

La 14 septembrie 2026, opțiunea Google Translate a fost adăugată și în meniurile contextuale ale listei de articole și conținutului din fereastra principală; cititorul Orizont avea deja opțiunea. Utilizatorul a confirmat că traducerea din meniul contextual al zonei de conținut funcționează bine. Verificarea din lista de articole și confirmarea specifică JAWS/NVDA a focalizării/anunțurilor rămân deschise.

La 16 septembrie 2026, coada de dezabonare NewsBlur a fost întărită pentru adrese canonice: aliasurile `www` și o potrivire unică a numelui leagă acum feedul local de abonamentul remote echivalent. Căile diferite nu sunt unite automat fără o potrivire sigură, iar feedurile confirmate ca șterse nu mai sunt reimportate.

Ultima versiune descărcabilă publică era 1.6.0 (stare din 20 septembrie 2026; din 26 octombrie 2026 este 1.6.5, vezi PUBLICATION.md). Release-ul `v1.6.0` este public și include installerul autonom `OrizontSetup-1.6.0.exe` (și `OrizontSetup.exe`), arhiva portabilă `Orizont-RSS-1.6.0-win-x64.zip`, arhiva sursă și fișierele lor SHA-256. Toate cele opt pagini GitHub Pages sunt actualizate la versiunea 1.6.0 și publicate pe `main`. În WinGet, PR-ul oficial `#431971` conține setul complet de manifeste pentru 1.6.0. La 20 septembrie 2026, release-ul 1.6.0 înregistrează 23 de descărcări (12 arhiva portabilă, 11 instalatorul), ridicând totalul cumulat pe toate versiunile la 87 de descărcări.

Localizarea este disponibilă în română, engleză, spaniolă, franceză, germană, portugheză, maghiară și italiană. Verificarea completă a tuturor resurselor a trecut pentru cele opt limbi; inventarul curent este de 1.181 de chei și 1.100 de referințe UI.

Traducerea Google Translate fără cheie API este implementată local ca opțiune online de compromis: utilizatorul o alege explicit, confirmă trimiterea textului articolului, iar traducerea apare într-o fereastră separată fără să schimbe originalul. În Setări Inteligență artificială se aleg limba-sursă (autodetectare implicită) și limba-țintă (limba interfeței implicită sau o alegere explicită din 38 de limbi uzuale); preferințele se păstrează și în backup. Lista de limbi este selectată, nu exhaustivă. Endpointul web este neoficial și se poate schimba sau limita. Verificarea manuală JAWS/NVDA rămâne necesară; nu s-a creat o distribuție.

DeepL și Google Translate folosesc acum aceeași rezolvare a sursei: text lizibil extras din pagina articolului când nu există deja conținut complet curățat sau când textul cunoscut conține indicii clare de chrome. Extractorul elimină, în toate cele opt limbi, etichete de navigare/subsol, comentarii, oferte afiliate și blocuri editoriale inline întâlnite la pagini precum GSMArena, iar aceeași curățare se aplică textului local afișat în cititorul Orizont, cu fallback controlat la textul RSS normalizat. Astfel, traducerea și citirea originalului nu ar trebui să includă reclamele și meniurile paginii; dacă pagina nu poate fi reîncărcată, aplicația nu pierde conținutul disponibil local.

La 13 septembrie 2026, auditul exhaustiv a corectat șirurile deteriorate din resursele germane, spaniole, franceze și portugheze, ghidurile localizate și istoricul vechi din `WORKLOG.md`; a eliminat 11 chei vechi/orfane din toate cele opt fișiere de resurse. Inventarul la audit era de 1.149 de chei în fiecare limbă și 1.070 de referințe UI detectate în C#/XAML; după ultimele completări, inventarul curent verificat este de 1.181 de chei și 1.100 de referințe UI. Toate culturile trec verificarea cheilor, a valorilor goale, a formatelor, termenilor protejați, structurii, traducerilor românești rămase și a fragmentelor de codare deteriorată. Smoke testul verifică încărcarea runtime, iar CI compilează și instalatorul. Rezultatele sunt locale; calitatea editorială și validarea efectivă a anunțurilor cu JAWS/NVDA rămân verificări umane.

La 14 septembrie 2026, o revizie a meniurilor și mesajelor Setări a uniformizat denumirea categoriilor aplicație/voce/AI și textele de ghidare Gemini/DeepL pentru limbile în care numele căii nu corespundea meniului. Au fost adăugate aserțiuni automate pentru etichetele de setări în toate cele șapte limbi secundare. Perechea textuală exactă „Configuración/Configuration” nu apare în resursele spaniole/XAML; utilizatorul a confirmat ulterior că forma engleză nu mai apare. Testele și buildul trec. Nu s-a creat distribuție.

La 15 septembrie 2026, mesajul pentru panoul gol „Conținut articol” a primit un nivel vizual explicit peste TextBox-ul read-only, pentru a fi afișat sigur când nu există articol sau text. Comportamentul de actualizare și numele accesibil rămân neschimbate; verificarea manuală cu JAWS/NVDA este necesară.

Confirmarea manuală ulterioară arată că mesajul este anunțat în bara de stare, dar nu este vizibil în fereastra propriu-zisă. Pentru moment, bara de stare este considerată comportamentul accesibil funcțional; afișarea vizuală directă rămâne o îmbunătățire de layout neurgentă.

Evaluarea utilizatorului: bara de stare este bună, însă fereastra propriu-zisă poate fi făcută mai clară într-o etapă ulterioară.

La 12 septembrie 2026 au fost adăugate stări goale accesibile pentru listele Feeduri/Articole și zona Conținut articol. Textele diferențiază lipsa feedurilor, lipsa selecției și rezultatele absente după filtre; dispar când există conținut în panoul respectiv și au resurse pentru toate cele opt limbi. Anunțarea vizuală și UI Automation este implementată; validarea manuală cu JAWS/NVDA rămâne necesară.

La 12 septembrie 2026 s-a corectat și schimbarea din „Citește acum” către un folder: selectarea folderului dezactivează vizualizarea agregată, astfel încât articolele și numărul vocal să provină doar din feedurile folderului.


La 13 septembrie 2026, revizuirea fluxului de închidere a identificat că o sincronizare manuală a articolelor/stărilor NewsBlur nu era urmărită înainte de salvarea datelor locale. Închiderea îi cere acum anularea și așteaptă finalizarea înainte de salvare; operațiile automate noi nu pornesc după începerea închiderii. Utilizatorul confirmă că închiderea obișnuită funcționează; închiderea în timpul sincronizării și anunțul JAWS rămân de verificat.

Distribuția 1.6.0 Windows x64, installerul offline autonom cu biblioteci native incluse și arhiva sursă sunt publicate oficial în release-ul `v1.6.0` pe GitHub, cu hash-urile SHA-256 verificate.

La 12 septembrie 2026, după curățarea reușită a duplicatelor, sincronizarea feedurilor/folderelor NewsBlur pornește automat dacă există o sesiune conectată. Feedurile suprapuse eliminate prin alegere explicită sunt puse în coada de dezabonare, iar adresa păstrată nu este atinsă; o curățare lansată dintr-o sincronizare o face pe aceasta să reia operația cu lista actualizată. Prima inițializare a unui profil nou rămâne unidirecțională și nu dezabonează remote.

## Workflow obligatoriu pentru orice versiune nouă

Pentru ca instalatorul și versiunea portabilă să conțină aceleași modificări, se folosește aceeași stare a sursei și aceeași versiune:

1. Modificarea codului și actualizarea documentației, limbilor și `WORKLOG.md`.
2. Build, smoke tests și verificări manuale țintite cu JAWS/NVDA.
3. Creșterea versiunii (de exemplu `1.6.0` → `1.6.1`).
4. Construirea arhivei portabile Windows x64.
5. Construirea instalatorului autonom din aceeași stare a sursei, cu arhiva și hash-ul SHA-256 încorporate.
6. Verificarea versiunii installerului și a hash-ului înaintea extragerii; installerul autonom include pachetul complet pentru instalare offline.
7. Încărcarea arhivei portabile și a `OrizontSetup.exe` în GitHub numai după o cerere expresă separată de publicare.
8. Actualizarea paginii GitHub Pages numai în cadrul aceleiași publicări aprobate.

Nu se publică un singur pachet izolat. O nouă distribuție se creează numai la cererea expresă și după verificarea tuturor limbilor.

## Următoarea etapă

1. Publicarea modificărilor SEO pe ramura GitHub Pages și verificarea adreselor publice `sitemap.xml` și `robots.txt` — verificată la 9 septembrie 2026.
2. Verificarea manuală cu JAWS/NVDA a comenzilor pentru exemplele RSS: adăugarea locală și navigarea au fost confirmate de utilizator la 12 septembrie 2026, iar utilizatorul confirmă că feedul de test este deja în lista de surse. Testul online a identificat hostul HotNews vechi, care nu se rezolvă DNS; catalogul local folosește acum `https://hotnews.ro/feed`, adresă care răspunde cu tip de conținut RSS. Rămân de confirmat în aplicație actualizarea efectivă a feedului, focalizarea pe primul articol și eliminarea cu confirmare; nu este necesară adăugarea din nou a feedului de test.
3. Verificarea instalatorului public descărcat direct de pe GitHub — utilizatorul confirmă că l-a instalat și verificat pe acest PC și pe celălalt; punctul este închis.
4. Retestarea WinGet prin căutarea, instalarea și dezinstalarea pachetului în regim non-administrator — se va rula după ce PR-ul oficial este aprobat/combinat și pachetul apare indexat în catalog:
   - `winget search OrizontRSS`
   - `winget install Grifnas.OrizontRSS`
   - `winget uninstall Grifnas.OrizontRSS`
5. Admiterea în WinGet pentru `Grifnas.OrizontRSS`: PR-ul [microsoft/winget-pkgs#462294](https://github.com/microsoft/winget-pkgs/pull/462294) este actualizat la 1.6.6. CLA-ul este semnat și `license/cla` este verde; PR-ul așteaptă aprobarea moderatorului voluntar.
6. Promovarea aplicației și paginii publice, conform strategiei consemnate în `docs/PROJECT-STATUS.md`:
   - Listarea Orizont RSS pe AlternativeTo.net ca alternativă accesibilă și curată la cititoarele RSS populare.
   - Promovarea în comunitățile de accesibilitate și nevăzători (România: Pontes, ANR; internațional: Reddit r/Blind, Blind Bargains, The Accessible World, Mastodon a11y).
   - Actualizarea și trimiterea pachetului în depozitul oficial WinGet (`winget-pkgs`).
   - Înscrierea în directoare software curate (Softpedia, MajorGeeks) și liste GitHub `awesome-rss`.
   - Crearea de scurte materiale demonstrative audio/text axate pe rapiditatea navigării cu tastatura, modul WebReader și traducere.
7. Menținerea proiectului Windows fără schimbarea funcțiilor stabile; orice modificare nouă rămâne supusă regulilor din `AGENTS.md`.

## Cerință de securitate GitHub — îndeplinită

- Autentificarea în doi pași (2FA) pentru contul GitHub `grifnas` a fost activată de utilizator, consemnată la 2026-10-15. Termenul de 21 octombrie 2026 nu mai este deschis.
- Cerința nu a cerut modificări în aplicația Orizont RSS, în release-uri sau în GitHub Pages.

## Idei pentru etape ulterioare

- **Curățare tehnică Git:** adăugarea unui fișier `.gitattributes` pentru standardizarea sfârșiturilor de linie (`LF/CRLF`) și reducerea avertismentelor Git; etapă necesară, dar fără urgență și fără impact funcțional.
- îmbunătățiri suplimentare pentru partajare și conversațiile AI;
- navigare alfabetică și ordine stabilă pentru listele de feeduri — implementată local la 16 septembrie 2026;
- extinderea testelor automate pentru scenarii cu colecții mari de articole;
- autoetichetarea articolelor pe baza unor reguli definite de utilizator pentru etichetele existente: cuvinte-cheie sau expresii căutate în titlu, descriere și conținut, cu normalizarea literelor/diacriticelor, activare opțională și previzualizare înainte de aplicare;
- sumar zilnic (Daily Digest): modul interactiv și lectură continuă audio (TTS) pentru parcurgerea rapidă a celor mai importante articole necitite din ultimele 24 de ore (sau interval personalizat), cu grupare pe categorii/foldere, prioritizare după cuvinte-cheie și acțiuni rapide (Enter/Space);
- ghid rapid al scurtăturilor — implementat local la 24 septembrie 2026 prin extinderea ferestrei existente F1 / Ajutor → Ajutor și scurtături. Căutare după combinație, descriere și categorie, termeni multipli fără diacritice, listă accesibilă și număr de rezultate. Ctrl+F revine la căutare, Escape închide. Incluse Ctrl+Shift+F8 și navigarea cu litere/cifre. CoreSmoke 75/75 și localizarea în opt limbi trec; confirmarea manuală JAWS/NVDA este încă necesară;
- mecanism de arhivare locală comprimată: arhivare opțională a articolelor vechi pentru păstrarea performanței instantanee a arhivei active la peste 50.000 de articole.

## Integrare viitoare cu NewsBlur

Decizie din 24 septembrie 2026: predescărcarea automată a textului integral per feed a fost retrasă din plan la cererea utilizatorului, deoarece ar consuma timp și trafic pentru articole care nu vor fi citite. Se păstrează preluarea la cerere și alegerea existentă per feed a modului de deschidere. Propunerea nu se reia fără o cerere nouă.

NewsBlur este adăugat oficial pe roadmap ca furnizor opțional de sincronizare. API-ul oficial este REST, nu cere o cheie API separată, dar necesită autentificarea și consimțământul utilizatorului. Documentația de referință este disponibilă la <https://www.newsblur.com/api>.

Implementarea va fi etapizată și nu începe automat:

1. definirea unui adaptor separat pentru servicii externe, fără modificarea fluxului RSS local;
2. conectare NewsBlur cu autentificare explicită și posibilitate de deconectare/revocare;
3. import inițial al abonamentelor și folderelor — implementat local la 9 septembrie 2026;
4. sincronizare controlată a feedurilor, folderelor, articolelor și a stărilor citit/necitit, favorit și etichete — etapa de import bidirecțional controlat este implementată local la 9 septembrie 2026;
5. limitarea cererilor, reluare prudentă după erori și mesaje accesibile pentru JAWS/NVDA;
6. păstrarea OPML ca metodă de rezervă, astfel încât aplicația să rămână complet funcțională fără NewsBlur.

Integrarea bidirecțională a fost aprobată de utilizator. Modificările rămân etapizate, documentate și fără distribuție implicită.

### Stadiul primei etape

Fereastra locală de autentificare este implementată și testată automat. Ea folosește endpointurile oficiale `/api/login`, `/api/signup` și `/api/logout`, păstrează numai sesiunea protejată pentru utilizatorul Windows curent și oferă o deconectare explicită. Fluxul OAuth cu Google, Facebook sau alți furnizori rămâne blocat până la primirea acreditărilor OAuth de la NewsBlur; nu se folosesc butoane care ar putea colecta parole sau tokenuri în afara fluxului aprobat.

Aceste idei nu sunt angajamente de implementare și nu modifică funcționalitatea curentă.

### Stadiul importului inițial

Importul controlat al abonamentelor și folderelor NewsBlur este implementat local. Comanda este disponibilă în `Feeduri → Servicii externe → Sincronizează abonamentele NewsBlur`. Aplicația citește exportul OPML oficial, elimină duplicatele după adresă și afișează înainte de confirmare numărul de abonamente noi, feeduri actualizate și foldere noi. Operația nu șterge feeduri locale și nu modifică articolele, favoritele, lista „Mai târziu” sau etichetele.

Oglindirea bidirecțională a feedurilor și folderelor este implementată local. Prima conectare a unui profil nou rămâne un import confirmat, unidirecțional, din NewsBlur. După inițializare, structura se oglindește automat la pornire și la intervalul configurat dacă utilizatorul a activat sincronizarea automată; comanda manuală pornește aceeași operație imediat. Feedurile noi, redenumirile, mutările și editarea URL-ului (dezabonare veche + abonare nouă) se propagă în ambele direcții. O ștergere locală deja confirmată se trimite fără o a doua confirmare; dispariția remote este aplicată local și se va propaga celorlalte dispozitive la sincronizarea lor. Înainte de orice mutație, OPML și feed-index trebuie să fie valide și să conțină aceleași adrese normalizate; în lipsa concordanței nu se fac schimbări. Conflictele concurente de metadate nu deschid dialoguri în fundal și rămân amânate pentru rezolvare manuală. Folderele goale nu pot fi reprezentate local; ștergerea unui folder local mută feedurile în Neorganizate și nu apelează endpointul NewsBlur `delete_folder`.

Retenția configurată rămâne o regulă locală Orizont: articolele obișnuite expirate sunt curățate după o încercare de actualizare chiar dacă aceasta a eșuat, iar importul NewsBlur ignoră articolele expirate pentru a nu le readuce în listele locale. Favoritele și articolele „Mai târziu”, inclusiv elementele salvate NewsBlur potrivit mapării alese, rămân protejate. NewsBlur nu primește cereri de ștergere individuală.

Inițializarea pe un profil nou este unidirecțională din NewsBlur spre Orizont. Importul cere confirmare, păstrează feedurile locale care nu există remote și nu trimite date către NewsBlur; feedurile demonstrative sunt excluse. Marcajul reușitei se salvează local pentru contul curent și nu intră în backup, astfel încât un calculator nou să pornească prin import. După finalizare, sincronizările feedurilor/folderelor sunt bidirecționale; o instalare deja asociată este recunoscută pentru a evita reinițializarea după actualizarea aplicației. Sincronizarea stărilor nu pornește înaintea acestui pas.

Ștergerea locală a unui folder mută feedurile în „Neorganizate”; la sincronizare, NewsBlur primește o mutare la nivel superior, nu dezabonare. Ștergerea unui feed din „Neorganizate” folosește în continuare coada explicit confirmată de dezabonare. Nu se apelează endpointul NewsBlur `delete_folder`, care dezabonează feedurile aflate în folder.

### Direcția aprobată pentru extinderea sincronizării NewsBlur

Etapele se abordează pe rând; dacă două etape sunt suficient de independente, pot fi implementate în aceeași sesiune, cu verificări separate:

1. **Colecțiile de articole salvate** — mapare configurabilă între `Saved Stories`/stelele NewsBlur și `Favorite`, `Mai târziu` sau ambele în Orizont RSS — implementat local la 9 septembrie 2026.
2. **Etichete bidirecționale** — sincronizarea etichetelor articolelor și o regulă explicită pentru conflicte — implementat împreună cu etapa 1 la 9 septembrie 2026.
3. **Feeduri și foldere complete** — redenumire și mutare în ambele direcții, cu bază locală și protecție la modificări concurente; implementat local la 9 septembrie 2026, cu ștergerea dezactivată implicit.
4. **Vizualizări speciale** — liste virtuale pentru necitite, Saved Stories și toate articolele NewsBlur; implementate local. Toate articolele necitite sunt disponibile prin `Ctrl+Shift+U`.
5. **Text complet la cerere** — preluarea textului extins NewsBlur numai pentru articolul cerut, cu fallback RSS și feedback accesibil; implementat local la 9 septembrie 2026.
6. **Stări agregate** — marcarea ca citite a folderului selectat sau a tuturor feedurilor NewsBlur; implementat local la 9 septembrie 2026.
7. **Sincronizare automată** — implementată pentru structura feedurilor/folderelor și pentru articole/stări. În Setări există acum bife separate pentru fiecare sincronizare la pornire; pe un profil nou, articolele/stările așteaptă inițializarea feedurilor/folderelor. Sincronizarea periodică completă are propriul comutator și interval configurabil (15/30/60/180 de minute). Comenzile manuale rămân disponibile indiferent de bifele de pornire. Sunt protejate rulările concurente, conflictele de metadate se amână în fundal, iar rezultatul se anunță prin bara de stare. Prima inițializare pe un profil nou rămâne confirmată.
8. **Dezabonări sincronizate** — implementate bidirecțional: ștergerea locală confirmată pune feedul într-o coadă persistentă și se transmite la următoarea sincronizare; ștergerea făcută în NewsBlur elimină feedul și articolele sale locale. Oglindirea se execută și în fundal după inițializare. Ștergerea individuală a articolelor nu este documentată de API și rămâne locală.
9. **Conflicte avansate** — implementate local la 12 septembrie 2026: editările independente de nume și folder se combină; când același câmp a fost schimbat diferit pe ambele părți, dialogul oferă păstrarea valorii locale, preluarea valorii NewsBlur sau amânarea acelui câmp. Amânarea nu schimbă valorile sau baza de sincronizare. Confirmările și conflictele folosesc o fereastră cu focalizare inițială pe textul explicativ, navigare la opțiuni prin Tab și alegere sigură implicită. Lista locală de feeduri duplicate este descrisă într-un dialog separat; curățarea nu începe fără alegere și confirmare distincte. Verificarea manuală JAWS/NVDA rămâne necesară.
10. **Localizare înainte de distribuție** — traducerea și verificarea tuturor mesajelor noi în cele opt limbi; distribuția nu este autorizată prin această foaie de parcurs.
11. **Inițializare și ștergere sigură pe mai multe calculatoare** — implementate la 12 septembrie 2026: profilul nou importă întâi din NewsBlur, apoi trece la bidirecțional; ștergerea unui folder mută feedurile la nivelul superior, iar ștergerea unui feed deja confirmată local se propagă remote.
12. **NewsBlur ca sursă principală pentru articole** — implementat local la 12 septembrie 2026: actualizarea manuală, cea de la pornire și cea automată încearcă mai întâi NewsBlur; RSS direct este fallback doar pentru feedurile absente sau pentru care cererea de articole eșuează. Oglindirea abonamentelor/folderelor are acum verificări complete de snapshot înainte de mutații; noile fluxuri de ștergere și sincronizare automată structurală trebuie testate manual pe două dispozitive. Textele noi trebuie traduse în cele opt limbi înainte de distribuție.

Nu se sincronizează parole, chei API, notițe AI sau setări vocale. Acestea rămân locale. Niciuna dintre etapele de mai sus nu autorizează singură o distribuție publică; fiecare modificare necesită verificare și consemnare în `WORKLOG.md`.

## Capturi pentru pagina publică

Galeria de previzualizări este activă în toate cele opt pagini GitHub Pages. Cele patru imagini PNG din `docs/assets/screenshots/` sunt generate offline din componente WPF, în limba engleză ca limbă internațională comună, și folosesc exclusiv date demonstrative; nu conțin fluxuri personale sau chei API. Textul alternativ și descrierile sunt localizate pentru fiecare limbă.

### Direcția aprobată pentru versiunea 1.6: Productivitate și Feedback Audio

Funcțiile aprobate pentru versiunea 1.6 sunt acum integrate în sursa locală, cu scopul de a crește viteza de navigare și claritatea auditivă fără a adăuga verbiozitate:

2. **Earcons (Navigare Audio Spațială)** — implementate local: semnale sonore la schimbarea folderului și la atingerea capetelor listelor Feeduri și Articole cu săgețile Sus/Jos.

### Aspect și contrast — implementat local la 15 septembrie 2026

Setări aplicație începe acum cu selectorul de temă. Sunt disponibile `Windows automat` (tema implicită, sincronizată cu Contrast themes Windows), negru pe alb, alb pe negru, negru pe galben și galben pe albastru închis. Alegerea este persistentă, inclusă în backup și se aplică imediat după Salvare. Resursele de interfață sunt semantice și dinamice, pentru ca textul, controalele, meniurile, bordurile și focusul să rămână lizibile. Următorul pas este confirmarea manuală cu JAWS/NVDA; nu se creează distribuție fără cerere expresă.
