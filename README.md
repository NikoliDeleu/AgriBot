## 1. Titlul proiectului

Dezvoltarea unei platforme inteligente pentru consultanță și predicții agricole
(Development of an Intelligent Platform for Agricultural Consultation and Predictive Analytics)

Autor: Deleu Nicoleta
Universitatea Tehnică a Moldovei
Facultatea Calculatoare, Informatică și Microelectronică
Specialitatea: Tehnologia Informației

---

## 2. Scopul proiectului

**AgriBot** este o platformă inteligentă destinată fermierilor, care oferă suport decizional prin integrarea:

- unui **Chatbot agricol** bazat pe NLP  
- unui **modul de recomandare strategică a culturilor**   

Scopul principal al sistemului este **reducerea incertitudinii decizionale în agricultură** prin furnizarea de recomandări personalizate bazate pe:

- date climatice  
- caracteristici pedologice  
- obiectivele utilizatorului  
- bugetul disponibil  
- localizarea geografică  

Platforma este concepută pentru **fermierii mici și mijlocii** și urmărește:

- optimizarea resurselor  
- reducerea riscurilor investiționale  
- digitalizarea procesului agricol  
- creșterea eficienței producției  

---

## 3. Tehnologii utilizate

Acest proiect utilizează următoarele tehnologii principale pentru a asigura o arhitectură modernă și eficientă:

- **Frontend:** Angular – pentru crearea unei interfețe interactive și responsive, care permite utilizatorilor să interacționeze ușor cu aplicația.
- **Backend:** .NET – pentru logica de afaceri, gestionarea cererilor HTTP și comunicarea securizată între client și server.
- **Baza de date:** Microsoft SQL Server (MSSQL) – pentru stocarea și gestionarea datelor aplicației într-un mod structurat și fiabil.

Aceste tehnologii lucrează împreună pentru a oferi o experiență coerentă și performantă utilizatorilor aplicației.

---

## 4. Instrucțiuni de rulare

1. Modifică **connection string** în fișierul de configurare pentru a te conecta la baza de date.
2. Actualizează baza de date utilizând **EF Core**.
3. Pornește **.NET API** în Visual Studio.
4. Deschide terminalul **Node.js**, navighează în directorul rădăcină al aplicației **Angular** și rulează comanda: "ng serve"
5. Deschide aplicația în browser la adresa: http://localhost:4200

---

## 5. Arhitectura aplicației AgriBot

AgriBot este construit pe o **arhitectură stratificată și modulară**, care separă clar responsabilitățile fiecărui component și facilitează scalabilitatea, mentenanța și integrarea serviciilor externe.

### 1. Strat prezentare (Frontend)
- Implementat cu **Angular**.  
- Responsabil de interfața utilizatorului, formulare, vizualizarea datelor și interacțiunea cu chatbotul.  
- Gestionarea **routing-ului**, **componentelor UI**, și afișarea rezultatelor generate de backend.  

### 2. Strat logică aplicație (Backend)
- Implementat cu **.NET Web API**.  
- Procesarea cererilor HTTP de la frontend și orchestrarea fluxului de date între module.  
- Gestionarea autentificării, autorizării și securității aplicației.  
- Comunicarea cu modulul NLP și ML pentru generarea recomandărilor.  

### 3. Strat NLP (Procesarea limbajului natural)
- Analizează mesajele utilizatorului prin chatbot.  
- Identifică intenția și extrage entitățile relevante (de exemplu, tipul culturii, localizarea, bugetul).  
- Returnează structuri de date standardizate către backend pentru procesare suplimentară.  

### 4. Strat ML Engine (Recomandări și analiză)
- Primește date de la backend și NLP.  
- Folosește modele de machine learning pentru a genera recomandări personalizate de culturi și strategii agricole.  
- Ia în considerare date climatice, pedologice și obiectivele utilizatorului.  

### 5. Strat date (Baza de date)
- **Microsoft SQL Server (MSSQL)**.  
- Stocarea permanentă a datelor despre utilizatori, parcele, recomandări și istoricul interacțiunilor.  
- Suport pentru operațiuni tranzacționale și interogări complexe.  

---

Această arhitectură stratificată permite:

- **Separarea responsabilităților** între frontend, backend și modulele de analiză.  
- **Scalabilitate** și extindere facilă a sistemului.  
- **Integrare modulară** a serviciilor externe (IoT, GIS, API-uri meteo).  
- **Mentenanță simplificată** și actualizări independente ale fiecărui strat.


