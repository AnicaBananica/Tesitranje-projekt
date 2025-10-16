# PlanIt

## Projektni tim

Ime i prezime | E-mail adresa (FOI) | JMBAG | Github korisničko ime
------------  | ------------------- | ----- | ---------------------
Marina Jendrašić | mjendrasi23@student.foi.hr | 0016167467 | mjendrasi23
Ana Bilić | abilic23@student.foi.hr | 0016167745 | AnaBilic11
Marija Bilić | mbilic23@student.foi.hr | 0016167696 | mbilic23

## Opis domene
<p align="justify">
PlanIt je desktop aplikacija namijenjena jednostavnijem i preglednijem planiranju manjih privatnih događaja poput druženja, proslava, izleta ili sportskih okupljanja. Problem koji aplikacija rješava jest neučinkovita organizacija takvih događaja putem grupnih chatova na aplikacijama poput WhatsAppa, gdje se poruke gube, dogovori postaju nepregledni, a s vremenom nastane velik broj neaktivnih grupa. PlanIt omogućuje korisnicima da na jednom mjestu kreiraju događaj, pozovu sudionike, definiraju vrijeme i mjesto te prate tko sudjeluje i što je dogovoreno. Za razliku od uobičajenih chat aplikacija, razgovori i dogovori u PlanItu automatski se brišu nakon što događaj prođe, čime se održava preglednost i izbjegava gomilanje starih razgovora. Aplikacija će biti povezana s mobilnom aplikacijom, što omogućuje korisnicima da svoje događaje prate, uređuju i dogovaraju i putem mobilnih uređaja. Cilj aplikacije je pojednostaviti dogovore, smanjiti potrebu za beskrajnim chat porukama te osigurati jasan pregled svih podataka o događaju i sudionicima. Sustav koristi centraliziranu bazu podataka i višeslojnu arhitekturu te omogućuje upravljanje korisnicima, događajima i osnovnim izvještajima o aktivnosti korisnika. </p>

## Specifikacija projekta
## 📋 Funkcionalni zahtjevi – Desktop aplikacija *PlanIt*

| Oznaka | Naziv | Kratki opis | Odgovorni član tima |
|--------|--------|--------------|---------------------|
| F01 | Prijava korisnika u sustav | Sustav mora omogućiti prijavu korisnika unosom korisničkog imena i lozinke te provjeru vjerodostojnosti u bazi podataka. | Ana Bilić |
| F02 | Administracija korisnika | Sustav mora omogućiti administratoru pregled, dodavanje, izmjenu i brisanje korisnika u centralnoj bazi podataka. | Ana Bilić |
| F03 | Upravljanje događajima (CRUD) | Sustav mora omogućiti kreiranje, pregled, izmjenu i brisanje događaja uz pohranu osnovnih informacija o događaju poput naziva, opisa, datuma, lokacije i organizatora. | Marina Jendrašić|
| F04 | Generiranje letaka za događaje | Sustav mora omogućiti generiranje promotivnih letaka u PDF formatu s osnovnim informacijama o događaju i pripadajućim QR kodom. | Marija Bilić |
| F05 | Slanje e-mail pozivnica | Sustav mora omogućiti organizatoru slanje e-mail pozivnica korisnicima s osnovnim informacijama o događaju i poveznicom za potvrdu dolaska. | Marija Bilić |
| F06 | Određivanje zaduženja za događaje | Sustav mora omogućiti organizatoru dodjelu zaduženja pojedinim korisnicima uz unos opisa zadatka i statusa izvršenja. | Marina Jendrašić |
| F07 | Prenošenje fotografija s događaja | Sustav mora omogućiti učitavanje i pohranu fotografija vezanih uz pojedini događaj uz spremanje putanje datoteke u bazu podataka. | Ana Bilić |
| F08 | Pregled povratnih informacija za događaj | Sustav mora omogućiti organizatoru pregled povratnih informacija i ocjena koje su sudionici ostavili nakon održanog događaja. | Marina Jendrašić |
| F09 | Generiranje izvještaja o događajima | Sustav mora omogućiti generiranje izvještaja o broju kreiranih, održanih i otkazanih događaja te njihovoj posjećenosti u određenom vremenskom razdoblju. | Marija Bilić |

## Tehnologije i oprema
<p align="justify">
Projekt će biti razvijen korištenjem .NET okvira i WPF (Windows Presentation Foundation) tehnologije u Visual Studio 2022 Community Edition razvojnom okruženju. Programsko rješenje bit će implementirano u C# jeziku, a za verzioniranje koda koristi se Git i GitHub repozitorij. GitHub Wiki služit će za izradu projektne i tehničke dokumentacije, dok će se planiranje i praćenje zadataka provoditi putem GitHub Projects sustava. Za izradu korisničke dokumentacije koristit će se Microsoft Word, a ista će biti integrirana u aplikaciju kao F1 pomoć. Svi korišteni alati i tehnologije su javno dostupni i besplatni za obrazovne svrhe. </p>
