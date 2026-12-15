// Assistente AI: i "provider" che generano il testo (ripresi da CorbolPad). Si manda un'istruzione di
// sistema più i messaggi e il testo arriva un pezzo alla volta (streaming).
//   - Claude: API Anthropic (POST /v1/messages), con la chiave dell'utente.
//   - Compatibile OpenAI: POST <url>/chat/completions. Copre OpenAI, Mistral, OpenRouter, Groq, i
//     servizi sul PC come Ollama o LM Studio e l'assistente locale (llama-server, vedi AiLocal.cs).
// Niente SDK (non esistono per .NET Framework/C# 5): HTTP e JSON a mano, con JavaScriptSerializer.
// Compatibile con il compilatore csc di .NET Framework 4.x (C# 5).
using System;
using System.Drawing;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Web.Script.Serialization;
using Corbol;

namespace CorbolSys
{
    // Chiavi API in settings.txt cifrate con DPAPI: le legge solo lo stesso utente Windows sullo stesso PC
    static class Secret
    {
        // Non cambia con il nome dell'app (prima AppSys): con questa sono cifrate le chiavi già salvate
        static readonly byte[] Entropy = Encoding.UTF8.GetBytes("AppSys.ai.v1");

        public static string Protect(string plain)
        {
            if (string.IsNullOrEmpty(plain)) return "";
            return "dpapi:" + Convert.ToBase64String(ProtectedData.Protect(Encoding.UTF8.GetBytes(plain), Entropy, DataProtectionScope.CurrentUser));
        }

        public static string Unprotect(string stored) { return Unprotect(stored, Entropy); }

        // entropy: quella di un'altra app (es. "AppIP.ai.v1" di CorbolIp) per importarne le chiavi
        public static string Unprotect(string stored, byte[] entropy)
        {
            if (string.IsNullOrEmpty(stored) || !stored.StartsWith("dpapi:")) return "";
            try { return Encoding.UTF8.GetString(ProtectedData.Unprotect(Convert.FromBase64String(stored.Substring(6)), entropy, DataProtectionScope.CurrentUser)); }
            catch { return ""; }   // copiata da un altro utente o PC: va reinserita
        }
    }

    // Impostazioni dell'assistente. Quelle dei servizi (servizio scelto, chiavi, modelli, anonimizzazione) stanno
    // nelle impostazioni comuni delle app Corbol (CorbolAi.cs, AiStore) se l'utente le condivide ("ai.shared"),
    // altrimenti in settings.txt (chiavi "ai.*"). Il resto (acceso/spento, modello locale) è sempre qui.
    static class AiSettings
    {
        public const string Local = "local", Claude = "claude", ClaudeCode = "claudecode", OpenAi = "openai";
        public static readonly string[] Efforts = { "low", "medium", "high" };

        // Impostazioni comuni a tutte le app Corbol? Chi aveva già configurato l'assistente tiene le sue finché non sceglie;
        // per chi parte da zero sono comuni.
        public static bool Shared
        {
            get { return Settings.Get("ai.shared", Settings.Get("ai.provider", null) == null); }
            set { Settings.Set("ai.shared", value); }
        }

        static string G(string key, string def) { return Shared && AiStore.IsShared(key) ? AiStore.Get(key, def) : Settings.Get("ai." + key, def); }
        static void S(string key, string v) { if (Shared && AiStore.IsShared(key)) AiStore.Set(key, v); else Settings.Set("ai." + key, v); }
        static string GSecret(string key) { return Shared ? AiStore.GetSecret(key) : Secret.Unprotect(Settings.Get("ai." + key, "")); }
        static void SSecret(string key, string v) { if (Shared) AiStore.SetSecret(key, v); else Settings.Set("ai." + key, Secret.Protect(v)); }

        public static bool Enabled { get { return Settings.Get("ai.enabled", false); } set { Settings.Set("ai.enabled", value); } }
        // Predefinito: l'assistente locale (niente chiave API, i dati non escono dal PC)
        public static string Provider { get { return G("provider", Local); } set { S("provider", value); } }
        // Anonimizzazione dei dati prima dell'invio: livello comune "standard" (predefinito), "max" o "off".
        // Prima era un sì/no di CorbolIp ("ai.anon"): vale ancora finché non si sceglie un livello.
        public static string AnonLevel
        {
            get { return G("anon.level", Settings.Get("ai.anon", true) ? Anonymizer.Standard : Anonymizer.Off); }
            set { S("anon.level", value); }
        }
        public static string AnonWords { get { return G("anon.words", ""); } set { S("anon.words", value); } }
        public static bool Anonymize
        {
            get { return AnonLevel != Anonymizer.Off; }
        }

        // Una tabella di segnaposti nuova, con il livello e le parole riservate scelte e i valori noti del PC
        public static Anonymizer NewAnonymizer()
        {
            var a = new Anonymizer(AnonLevel == Anonymizer.Off ? Anonymizer.Standard : AnonLevel);
            foreach (var w in AnonWords.Split(new[] { '\n', ';' }, StringSplitOptions.RemoveEmptyEntries))
                if (w.Trim().Length > 1) a.Words.Add(w.Trim());
            a.AddKnown();
            return last = a;
        }

        // La tabella dell'ultima richiesta, da mostrare nelle impostazioni ("Vedi i dati nascosti"); prima di ogni
        // richiesta, o con l'anonimizzazione spenta, i soli dati del PC
        static Anonymizer last;
        public static Anonymizer CurrentAnonymizer()
        {
            if (AnonLevel != Anonymizer.Off) return last ?? NewAnonymizer();
            var a = new Anonymizer(Anonymizer.Off);
            a.AddKnown();
            return a;
        }

        public static string ClaudeKey { get { return GSecret("claude.key"); } set { SSecret("claude.key", value); } }
        public static string ClaudeModel { get { return G("claude.model", ClaudeEngine.DefaultModel); } set { S("claude.model", value); } }
        // Spiegare una diagnosi è un compito semplice: impegno basso di default (risposte rapide ed economiche)
        public static string ClaudeEffort { get { return G("claude.effort", "low"); } set { S("claude.effort", value); } }

        // Claude Code: vuoto = modello predefinito dell'account; altrimenti "opus", "sonnet", "haiku" o un nome completo
        public static string ClaudeCodeModel { get { return G("claudecode.model", ""); } set { S("claudecode.model", value); } }
        // Claude Code: account da usare = cartella di configurazione (CLAUDE_CONFIG_DIR); vuoto = predefinito
        public static string ClaudeCodeConfig { get { return G("claudecode.config", ""); } set { S("claudecode.config", value); } }
        // Claude Code può cercare e leggere siti internet (spento all'inizio)
        public static bool ClaudeCodeWeb { get { return G("claudecode.web", "0") == "1"; } set { S("claudecode.web", value ? "1" : "0"); } }
        // La ricerca su internet è davvero in uso: assistente acceso, con Claude Code e il permesso dato
        public static bool WebActive { get { return Enabled && Provider == ClaudeCode && ClaudeCodeWeb; } }

        public static string OpenAiPreset { get { return G("openai.preset", ""); } set { S("openai.preset", value); } }
        public static string OpenAiUrl { get { return G("openai.url", "https://api.openai.com/v1"); } set { S("openai.url", value); } }
        public static string OpenAiKey { get { return GSecret("openai.key"); } set { SSecret("openai.key", value); } }
        public static string OpenAiModel { get { return G("openai.model", ""); } set { S("openai.model", value); } }

        public static string LocalModel { get { return Settings.Get("ai.local.model", AiCatalog.Recommended().Id); } set { Settings.Set("ai.local.model", value); } }
        // "auto" (predefinito): scheda video con riserva sul processore; "cpu"; "vulkan" (solo GPU)
        public static string LocalVariant { get { return Settings.Get("ai.local.variant", "auto"); } set { Settings.Set("ai.local.variant", value); } }

        // Motore configurato; null se manca qualcosa (chiave, modello, indirizzo). L'assistente locale c'è sempre:
        // se non è ancora scaricato lo dice lui alla richiesta. I dati li anonimizza chi li prepara (BuildAnon).
        public static IAiEngine CurrentProvider()
        {
            if (Provider == Local) return LocalAi.Instance;
            if (Provider == ClaudeCode) return new ClaudeCodeEngine { Model = ClaudeCodeModel, ConfigDir = ClaudeCodeConfig, Web = ClaudeCodeWeb };
            if (Provider == OpenAi)
            {
                if (OpenAiModel.Length == 0 || OpenAiUrl.Length == 0) return null;
                return new OpenAiEngine { BaseUrl = OpenAiUrl, ApiKey = OpenAiKey, Model = OpenAiModel, Local = AiCore.IsLocalUrl(OpenAiUrl) };
            }
            string key = ClaudeKey;
            if (key.Length == 0) return null;
            return new ClaudeEngine { ApiKey = key, Model = ClaudeModel, Effort = ClaudeEffort };
        }

        public static bool Ready { get { return Enabled && CurrentProvider() != null; } }
    }

    // Impostazioni dell'assistente: il widget le legge e le riscrive in settings.txt insieme alle sue
    // (righe "ai.*"); Save chiede al widget di salvare il file.
    static class Settings
    {
        public static readonly Dictionary<string, string> Values = new Dictionary<string, string>();
        public static Action SaveHandler;

        public static void Save() { if (SaveHandler != null) SaveHandler(); }

        public static string Get(string key, string def) { string v; return Values.TryGetValue(key, out v) ? v : def; }
        public static void Remove(string key) { Values.Remove(key); }
        public static bool Get(string key, bool def) { string v = Get(key, ""); return v == "1" ? true : v == "0" ? false : def; }
        public static int Get(string key, int def) { int v; return int.TryParse(Get(key, ""), NumberStyles.Integer, CultureInfo.InvariantCulture, out v) ? v : def; }
        public static void Set(string key, int v) { Values[key] = v.ToString(CultureInfo.InvariantCulture); }
        public static void Set(string key, string v) { Values[key] = v ?? ""; }
        public static void Set(string key, bool v) { Values[key] = v ? "1" : "0"; }
    }

    // Ricerca su internet dell'assistente (Claude Code, se l'utente lo permette): pallino verde e note da mostrare
    static class AiWeb
    {
        static Bitmap dot;

        // Pallino verde da mettere dove si apre l'assistente quando la ricerca su internet è attiva
        public static Bitmap Dot(int px)
        {
            if (dot != null && dot.Width == px) return dot;
            var b = new Bitmap(px, px);
            using (var g = Graphics.FromImage(b))
            using (var br = new SolidBrush(Color.FromArgb(34, 197, 94)))
            using (var pen = new Pen(Color.FromArgb(21, 128, 61)))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.FillEllipse(br, 0.5f, 0.5f, px - 1.5f, px - 1.5f);
                g.DrawEllipse(pen, 0.5f, 0.5f, px - 1.5f, px - 1.5f);
            }
            return dot = b;
        }

        // Pallino verde subito dopo il testo di un'etichetta (es. "Servizio: ..."), finché la ricerca su internet è attiva.
        // Si chiama una volta, quando si crea l'etichetta; dopo un cambio di impostazioni basta label.Invalidate().
        public static void Mark(System.Windows.Forms.Label label)
        {
            label.Paint += (s, e) =>
            {
                if (!AiSettings.WebActive || label.Text.Length == 0) return;
                int d = Math.Max(8, (int)Math.Round(label.Font.Height * 0.6));
                int x = System.Windows.Forms.TextRenderer.MeasureText(e.Graphics, label.Text, label.Font).Width + d / 3;
                x = Math.Min(x, label.ClientSize.Width - d - 1);
                var img = Dot(d);
                int y = label.TextAlign == ContentAlignment.MiddleLeft ? (label.ClientSize.Height - d) / 2 : Math.Max(0, (label.Font.Height - d) / 2 + 1);
                e.Graphics.DrawImage(img, x, y, d, d);
            };
        }

        public static string Tip { get { return L.T("Ricerca su internet attiva: l'assistente può cercare e leggere siti", "Internet search on: the assistant can search and read websites"); } }

        public static string Welcome
        {
            get
            {
                return L.T("Ricerca su internet attiva: per rispondere l'assistente può cercare e leggere siti (si cambia nelle impostazioni dell'assistente).",
                           "Internet search is on: to answer, the assistant can search and read websites (change it in the assistant settings).");
            }
        }

        // Nota per una ricerca o una pagina aperta dall'assistente ("search:<cosa>" o "fetch:<indirizzo>", da ClaudeCodeEngine.ToolUse)
        public static string Note(string use)
        {
            bool fetch = use.StartsWith("fetch:");
            string what = use.Substring(use.IndexOf(':') + 1).Trim();
            if (what.Length > 120) what = what.Substring(0, 120) + "…";
            if (fetch) return what.Length == 0 ? L.T("(apre una pagina)", "(opens a page)") : L.F("(apre {0})", "(opens {0})", what);
            return what.Length == 0 ? L.T("(cerca su internet)", "(searches the internet)") : L.F("(cerca su internet: «{0}»)", "(searches the internet: “{0}”)", what);
        }
    }
}
