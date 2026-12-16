<h1 align="center">CorbolSys</h1>

<p align="center"><sub>Prima si chiamava <b>AppSys</b> (fino alla versione 1.0.6): chi ha già installato la versione vecchia riceve CorbolSys con l'aggiornamento automatico, con impostazioni e dati.<br>Formerly <b>AppSys</b> (up to version 1.0.6): existing installations get CorbolSys through the automatic update, keeping settings and data.</sub></p>

<p align="center">
  Monitor del sistema per Windows, in stile <i>conky</i>: CPU, RAM, GPU, dischi, rete, temperatura, batteria e processi,
  con avvisi, analisi approfondita del PC e assistente AI.<br>
  Fratello di <a href="https://github.com/corbolma/CorbolIp">CorbolIp</a>: stessa struttura, stesso assistente AI.<br>
  <a href="#english">English below</a>
</p>

<p align="center">
  <a href="https://github.com/corbolma/CorbolSys/releases/latest"><b>⬇ Scarica l'ultima versione</b></a> ·
  <a href="https://github.com/corbolma/CorbolSys/wiki">Wiki</a> ·
  <a href="https://github.com/corbolma/CorbolSys/issues">Segnala un problema</a>
</p>

---

## Cosa fa

### Widget sul desktop
- **CPU**, **RAM** (usata / totale) e **GPU** con barre e grafico degli ultimi 60 secondi
- **Dischi**: lettura/scrittura, attività e spazio di ogni volume
- **Rete**: download e upload
- **Temperatura** (zone termiche ACPI, se il PC le espone) e **batteria**
- **Processi più pesanti** (raggruppati per nome: CPU e memoria privata)
- Nome del PC, modello della CPU e da quanto è acceso
- Il widget resta **incollato al desktop** (visibile anche con Win+D), si trascina dove vuoi; **doppio clic** apre l'analisi
- Fissata alla barra delle applicazioni (dal menu Start), il tasto destro sull'icona offre *Analisi approfondita*,
  *Mostra in primo piano*, *Sempre in primo piano* ed *Esci* (solo mentre l'app è in esecuzione)
- L'icona nella tray mostra l'**uso della CPU** in tempo reale; il tooltip riassume CPU, RAM e spazio libero

### Spazio su disco
Cartelle e file di un disco ordinati per dimensione, con una barra proporzionale: **doppio clic per entrare** in una
cartella, *Su* per tornare indietro, tasto destro per aprirla in Esplora file o copiarne il percorso. Il calcolo gira
in background e ricorda le cartelle già viste, così la navigazione è immediata. Non segue i collegamenti (junction) e non
conta i file di OneDrive che sono solo nel cloud. Si apre dal menu, dall'analisi o **cliccando un disco nel widget**.

### Pulizia disco
Elimina in sicurezza, senza permessi di amministratore: file temporanei dell'utente (più vecchi di 24 ore), cache di
miniature, shader DirectX e file Internet temporanei, segnalazioni errori e dump dei crash e, se li spunti, la cache dei
browser (non password, cronologia o cookie) e il Cestino. Mostra quanto occupa ogni voce, chiede conferma e salta i file
in uso. Per i file di sistema apre la Pulizia disco di Windows. Cancella solo nella cartella temporanea e in un elenco
chiuso di cartelle di cache, mai seguendo collegamenti.

### Porte aperte
*Porte aperte...* nel menu (o doppio clic sul controllo nell'analisi) elenca le porte TCP e UDP in ascolto: programma,
firma digitale, da dove sono raggiungibili (solo dal PC, da una rete, da tutte), cosa fa il firewall di Windows e una
valutazione con il motivo: *normale*, *da sapere* (es. condivisione file), *da guardare* (controllo remoto, Desktop
remoto, database o server di sviluppo aperti a tutta la rete, programmi senza firma) e *sospetta* (programma senza firma
in una cartella dell'utente, porte tipiche di backdoor). Non è un antivirus: dice cosa il PC espone alla rete. Sola
lettura, senza permessi di amministratore e senza traffico (la firma si verifica senza controlli online).

### Avvisi
Un fumetto quando qualcosa resta al limite: CPU sopra il 90% per 2 minuti, RAM sopra il 92%, PC molto caldo,
disco quasi pieno, batteria quasi scarica. Indica il processo responsabile; cliccandolo si apre l'analisi.

### Cronologia
Ogni minuto CorbolSys salva un riassunto (medie, picchi, processo più pesante): 24 ore in memoria e, se attiva,
7 giorni in `%APPDATA%\CorbolSys\history.csv` (solo sul PC). Serve all'analisi e all'assistente per capire
*quando* il PC è stato lento e *per colpa di chi*.

### Analisi approfondita
18 controlli in sola lettura, senza permessi di amministratore, in 10-40 secondi:

| Controllo | Cosa guarda |
|---|---|
| Sistema | versione di Windows, modello, CPU, RAM, GPU e driver, da quanto è acceso |
| Processore / Memoria | carico attuale e delle ultime ore, memoria impegnata, file di paging, processi più pesanti |
| Spazio su disco | spazio libero di ogni volume (soglie più severe per il disco di sistema) |
| Salute dei dischi | stato SSD/HDD/NVMe; come amministratore anche usura, temperatura, ore di accensione, errori |
| Errori dei dischi | blocchi danneggiati, errori di I/O, reset del controller nel registro eventi |
| Arresti anomali | schermate blu e spegnimenti improvvisi degli ultimi 30 giorni |
| Errori hardware | segnalazioni WHEA (processore, memoria, PCIe) |
| Programmi bloccati | programmi che si chiudono o non rispondono, con il modulo responsabile |
| Temperatura, Batteria | temperatura attuale e massima; salute della batteria e cicli di carica |
| Avvio automatico | programmi che partono con Windows (anche quelli disattivati) |
| Aggiornamenti di Windows | data dell'ultimo aggiornamento, riavvio in sospeso |
| Antivirus | antivirus attivo e aggiornato |
| Porte aperte | porte raggiungibili dalla rete, firewall, programmi da guardare o sospetti |
| Dispositivi e driver | dispositivi con errori in Gestione dispositivi |
| File temporanei | cartella temporanea e Cestino |
| Indice di affidabilità | indice di stabilità di Windows (Monitoraggio affidabilità) |

Il risultato è un **punteggio su 100** con i consigli più importanti. *Copia report* e *Salva report...* producono
un testo da mandare all'assistenza.

### Assistente AI
Lo stesso di CorbolIp, facoltativo (*Assistente AI...* nel menu):
- **Assistente locale** (Qwen3.5 con llama.cpp sul PC): nessuna chiave e i dati non escono. Se CorbolIp o CorbolPad hanno
  già scaricato modello e llama.cpp, CorbolSys usa quei file
- **Claude** con la tua chiave API, **Claude Code** con il tuo abbonamento (solo uso personale), oppure un servizio
  **compatibile OpenAI** (OpenAI, OpenRouter, Ollama, LM Studio)

Al primo avvio CorbolSys **riprende le impostazioni dell'assistente da CorbolIp** (le chiavi restano cifrate con DPAPI per il tuo utente).

Nell'analisi:
- **Spiega con l'AI**: cosa significano i risultati e cosa fare, partendo dal più importante
- **Chiedi**: una conversazione sul PC, per esempio *"perché il PC è lento la mattina?"* o *"cosa occupa spazio sul disco C?"*
- Con Claude e i servizi compatibili OpenAI l'assistente può **fare da sé fino a 8 controlli in sola lettura** per
  approfondire: processi per CPU/memoria/disco, dettagli di un processo sconosciuto (percorso, produttore), registro
  eventi, cronologia delle risorse, cartelle più grandi, servizi automatici fermi, programmi installati di recente,
  programmi all'avvio. Ogni controllo compare nel riquadro mentre viene eseguito
- **Cosa viene inviato** mostra il testo esatto. Di default nome del PC, dominio e nome utente (anche nei percorsi)
  diventano segnaposti, e la risposta torna in chiaro solo sul PC

### Guida e presentazione
- Al primo avvio una **presentazione** in 4 schede (il widget, il menu, l'analisi, lo spazio su disco) spiega le funzioni principali; si riapre da *Benvenuto...* nel menu.
- *Guida* apre la [wiki](https://github.com/corbolma/CorbolSys/wiki) nella lingua dell'app; in Analisi approfondita, Spazio su disco, Pulizia disco e Assistente AI il pulsante **?** o il tasto F1 aprono la pagina giusta.

## Installazione
1. Scarica `CorbolSys-Setup-X.Y.Z.exe` dalle [Releases](https://github.com/corbolma/CorbolSys/releases/latest).
2. Avvialo. **Non servono permessi di amministratore**: installa solo per l'utente corrente in `%LOCALAPPDATA%\Programs\CorbolSys`.
3. Se compare *"Windows ha protetto il PC"*, clicca **Ulteriori informazioni → Esegui comunque** (l'eseguibile non è firmato digitalmente).

Installazione silenziosa (per l'IT): `CorbolSys-Setup-X.Y.Z.exe /silent` · Disinstallazione: Impostazioni → App, oppure
`"%LOCALAPPDATA%\Programs\CorbolSys\Uninstall.exe" /uninstall /silent` (rimuove anche impostazioni, cronologia e file
dell'assistente locale scaricati da CorbolSys; quelli di CorbolIp e CorbolPad restano).

## Aggiornamenti
*Aggiornamenti → Controlla ora* confronta la versione con l'ultima release su GitHub e, se ce n'è una nuova, scarica
l'installer, ne verifica lo SHA-256 e lo avvia. Il controllo automatico (una volta al giorno) è disattivato di default.

## Riga di comando
```bat
CorbolSys.exe                    :: avvia il widget (o lo porta in primo piano)
CorbolSys.exe /analysis          :: apre l'analisi approfondita
CorbolSys.exe /topmost           :: attiva/disattiva "Sempre in primo piano"
CorbolSys.exe /exit              :: chiude CorbolSys
CorbolSys.exe /report file.txt   :: analisi completa salvata su file, senza interfaccia (per l'IT o gli script)
```

## Compilare dal sorgente
Non serve installare nulla: si usa il compilatore C# incluso in Windows (.NET Framework 4.x).
```bat
build.bat                      :: crea CorbolSys.exe (e corbolsys.ico la prima volta)
build-installer.bat            :: crea dist\CorbolSys-Setup-X.Y.Z.exe e stampa il suo SHA-256
build-installer.bat patch      :: incrementa la versione (1.0.0 -> 1.0.1) e crea l'installer
```

**Pubblicare una versione:** crea su GitHub una release con tag `vX.Y.Z`, allega `dist\CorbolSys-Setup-X.Y.Z.exe` e scrivi
nelle note la riga `SHA-256: ...` stampata da `build-installer.bat` (la trovi anche in `dist\CorbolSys-Setup-X.Y.Z.sha256.txt`):
l'aggiornamento automatico la usa per verificare il file scaricato.

## Lingue
Interfaccia in **italiano e inglese**: segue la lingua di Windows e si cambia dal menu *Lingua / Language*. Anche
l'assistente AI risponde nella lingua scelta. Altre lingue si aggiungono con un semplice file di testo, senza
programmare: vedi [lang/README.md](lang/README.md) e la pagina [Lingue e traduzioni](https://github.com/corbolma/CorbolSys/wiki/Lingue-e-traduzioni)
della wiki. `lang-check.ps1` rigenera il modello `lang/_template.txt` e controlla le traduzioni.

## Privacy

**Assistente IA e dati personali.** Verso i servizi in rete (Claude, Claude Code, OpenAI, Mistral...) nome del PC e dell'utente, email, telefoni, IBAN, codici fiscali e chiavi partono come segnaposti e tornano veri solo sul PC. Con **Stesse impostazioni in tutte le app Corbol** servizio, chiavi, modelli e dati personali sono in comune con le altre app (`%APPDATA%\Corbol\ai.txt`, chiavi cifrate); si possono scegliere anche da CorbolSuite, pulsante **Assistente IA**. L'interruttore **Memoria** è comune a tutte le app: per ora la memoria la usa CorbolPrompt.
CorbolSys non raccoglie dati e non fa connessioni di rete per il monitoraggio. Il controllo degli aggiornamenti
(`api.github.com`) parte solo da *Controlla ora* o se attivi quello automatico. Cronologia e impostazioni restano in
`%APPDATA%\CorbolSys`. L'assistente locale scarica modello e llama.cpp da `huggingface.co` e `github.com` solo quando premi
*Scarica*. Un assistente remoto, solo se lo scegli e solo quando premi *Spiega* o *Chiedi*, riceve il report dell'analisi
e i risultati dei controlli che chiede.

---

## English

**CorbolSys** is a small *conky*-style desktop widget and tray icon for Windows 10/11 that shows CPU, RAM, GPU, disk
activity and free space, network speed, temperature, battery and the heaviest processes, with a 60-second graph and the
CPU load in the tray icon. It warns you when something stays at the limit (CPU, memory, heat, full disk, low battery)
and records a per-minute summary (24 hours in memory, optionally 7 days on disk) to tell *when* the PC was slow and *why*.

- **In-depth analysis**: 18 read-only checks without administrator rights (system, CPU, memory, disk space and health,
  disk errors, blue screens and unexpected shutdowns, WHEA hardware errors, crashing programs, temperature, battery
  health, startup programs, Windows Update, antivirus, open ports, devices and drivers, temporary files, reliability
  index), with a score out of 100, plain-language advice and a report to copy or save.
- **Open ports**: the TCP/UDP ports the PC listens on, with program, digital signature, reachability (this PC only,
  one network, all networks), Windows firewall verdict and a rule-based assessment (normal, good to know, to check,
  suspicious). Not an antivirus: it shows what the PC exposes to the network. Read-only, no admin rights, no traffic.
- **AI assistant** (optional, same as CorbolIp): local model (Qwen3.5 via llama.cpp, data stays on the PC; reuses the files
  already downloaded by CorbolIp or CorbolPad), Claude (API key), Claude Code (your own subscription, personal use) or any
  OpenAI-compatible service. *Explain with AI* and a chat about your PC; with Claude and OpenAI-compatible services the
  assistant can run up to 8 read-only checks by itself (processes, process details, event log, resource history, largest
  folders, stopped services, recently installed programs, startup programs). Computer name, domain and user name are
  replaced by placeholders by default, and *What is sent* shows the exact text.
- **Welcome tour and help:** on first start a 4-page tour introduces the main features (reopen it with *Welcome tour...*); *Help* opens the [wiki](https://github.com/corbolma/CorbolSys/wiki), and the **?** button or F1 in each window opens the right page.
- **Install:** download `CorbolSys-Setup-X.Y.Z.exe` from [Releases](https://github.com/corbolma/CorbolSys/releases/latest).
  Per-user install, no admin rights required; silent install with `/silent`. **Updates** from GitHub Releases with
  SHA-256 verification (automatic check off by default).
- **Build:** `build.bat` / `build-installer.bat`, with the C# compiler bundled with Windows (.NET Framework 4.x).
- **Translations are welcome**: the interface is in English and Italian (it follows the Windows display language and can
  be changed from *Lingua / Language*); adding a language is just a text file, no coding required — see [lang/README.md](lang/README.md).
- **Privacy:** no telemetry; monitoring makes no network connections. Data goes out only to the AI service you choose,
  when you press *Explain* or *Ask*, and to `api.github.com` when checking for updates.

## App Corbol / Corbol apps
Le app Corbol installate sullo stesso PC lavorano insieme: si aprono l'una con l'altra file e testi e si mandano comandi ([come funziona](https://github.com/corbolma/CorbolSys/wiki/App-Corbol)).
The Corbol apps installed on the same PC work together: they open files and text in each other and exchange commands ([how it works](https://github.com/corbolma/CorbolSys/wiki/Corbol-apps)).

| App | Italiano | English |
|---|---|---|
| [CorbolImg](https://github.com/corbolma/CorbolImg) | Visualizzatore di immagini con convertitore integrato | Image viewer with a built-in converter |
| [CorbolIp](https://github.com/corbolma/CorbolIp) | Widget della rete: IP, DNS, velocità, Wi-Fi, VPN | Network widget: IP, DNS, speed, Wi-Fi, VPN |
| [CorbolMusic](https://github.com/corbolma/CorbolMusic) | Comporre musica con l'IA: spartito, ascolto, lezioni | Compose music with AI: score, playback, lessons |
| [CorbolPad](https://github.com/corbolma/CorbolPad) | Blocco note a schede, veloce anche con file grandi | Tabbed notepad, fast even with large files |
| [CorbolPrompt](https://github.com/corbolma/CorbolPrompt) | Terminale a schede con assistente IA e Lisp | Tabbed terminal with an AI assistant and Lisp |

## Componenti di terze parti / Third-party components
CorbolSys non include componenti di terze parti. L'assistente locale, solo se lo attivi e premi *Scarica* (e se CorbolIp o
CorbolPad non li hanno già scaricati), scarica sul PC:

| Componente | Licenza | Da dove |
|---|---|---|
| [llama.cpp](https://github.com/ggml-org/llama.cpp) (`llama-server`), di ggml-org | [MIT](https://github.com/ggml-org/llama.cpp/blob/master/LICENSE) | release ufficiali su GitHub |
| Modelli [Qwen3.5](https://huggingface.co/Qwen) 2B o 4B, di Alibaba (quantizzazione GGUF di unsloth) | [Apache 2.0](https://www.apache.org/licenses/LICENSE-2.0) | Hugging Face |

Ogni file è controllato con il suo SHA-256. / Each file is verified with its SHA-256.

## Licenza / License
[MIT](LICENSE) © 2026 Mauro Corboli

### AI assistant and personal data

**AI assistant and personal data.** Towards online services (Claude, Claude Code, OpenAI, Mistral...) the PC and user name, emails, phone numbers, IBANs, tax codes and keys leave as placeholders and come back real only on this PC. With **Same settings in all Corbol apps** service, keys, models and personal data are shared with the other apps (`%APPDATA%\Corbol\ai.txt`, keys encrypted); they can also be chosen from CorbolSuite, **AI assistant** button. The **Memory** switch is shared by all the apps: for now the memory is used by CorbolPrompt.
