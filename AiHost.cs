// Quel che CorbolSys mette nella finestra comune delle impostazioni dell'assistente (CorbolAiForm.cs, uguale in tutte le
// app Corbol): il testo introduttivo, le sue opzioni, settings.txt e il suo assistente locale.
using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading;
using System.Windows.Forms;
using Corbol;

namespace CorbolSys
{
    static class AiSettingsForm
    {
        public static void ShowOnce(Icon icon, Action changed)
        {
            AiSettingsWindow.ShowOnce(delegate { var h = Host(); h.Icon = icon; h.Changed = changed; return h; });
        }

        static AiFormHost Host()
        {
            var h = new AiFormHost
            {
                App = "CorbolSys",
                Intro = L.T("Spiega i risultati dell'analisi del PC, risponde alle tue domande e può chiedere controlli aggiuntivi. I dati vengono inviati solo quando premi un pulsante.",
                             "Explains the PC analysis, answers your questions and can request extra checks. Data is sent only when you press a button."),
                EnableText = L.T("Usa l'assistente IA nell'analisi del sistema",
                             "Use the AI assistant in the system analysis"),
                DefaultEnabled = false, DefaultProvider = AiSettings.Local, DefaultEffort = "low",
                DefaultAnon = Settings.Get("ai.anon", true) ? Anonymizer.Standard : Anonymizer.Off,   // il vecchio sì/no, finché non si sceglie un livello
                FontPt = UiFont.Pt, TopMost = true,
                Help = f => CorbolSys.Help.Button(f, CorbolSys.Help.Assistant, Point.Empty),
                AnonNote = L.T("Il servizio in rete riceve il segnaposto, mai il valore vero. Ci sono i dati del PC e quelli dell'ultima richiesta fatta da quando hai aperto l'app. La tabella sta solo in memoria: si svuota quando chiudi l'app.",
                               "The online service gets the placeholder, never the real value. Here are the PC's data and those of the last request made since you opened the app. The table is only in memory: it is emptied when you close the app."),
                Get = k => Settings.Get(k, (string)null), Set = (k, v) => Settings.Set(k, v), Remove = Settings.Remove, Save = Settings.Save,
                Protect = Secret.Protect, Unprotect = Secret.Unprotect,
                Anon = AiSettings.CurrentAnonymizer,
                Local = new LocalHost(),
                LocalNote = L.T("Un modello piccolo con llama.cpp (Qwen3.5 o altri), o un tuo file .gguf. Più lento e meno preciso di Claude. Serve un PC con almeno 8 GB di RAM, meglio 16.",
                                "A small model with llama.cpp (Qwen3.5 or others), or your own .gguf file. Slower and less precise than Claude. Needs a PC with at least 8 GB of RAM, better 16.")
            };
            return h;
        }
    }

    // Il catalogo e il llama-server di CorbolSys (AiLocal.cs) visti dalla finestra comune
    sealed class LocalHost : AiLocalHost
    {
        // uno solo per tutta l'app: uno scaricamento fermato deve finire prima che ne parta un altro
        static readonly AiDownloader dl = new AiDownloader();
        static LocalHost current;

        static LocalHost()
        {
            dl.Progress += st =>
            {
                var h = current != null ? current.Progress : null;
                if (h != null) h(new AiLocalProgress { Text = st.Text, Error = st.Error, Done = st.Done, Total = st.Total, Finished = st.Finished });
            };
        }

        public LocalHost()
        {
            current = this;
            DefaultModel = AiCatalog.Recommended().Id;
        }

        static string Variant(bool gpu) { return gpu ? "vulkan" : "cpu"; }

        public override AiLocalModel[] Models()
        {
            var rec = AiCatalog.Recommended();
            return AiCatalog.Models.Select(m => new AiLocalModel
            {
                Id = m.Id, Name = m.Name, Size = m.Size, Info = null, Why = AiCatalog.Unsuitable(m), Recommended = m == rec
            }).ToArray();
        }

        // null per un file .gguf dell'utente: non c'è niente da scaricare
        static AiModel Catalog(string id) { return IsOwnFile(id) ? null : AiCatalog.Find(id); }

        public override long ModelMissing(string id)
        {
            var m = Catalog(id);
            return m == null ? 0 : AiDownloader.ModelPath(m) == null ? m.Size : 0;
        }
        public override bool EngineReady(bool gpu) { return AiDownloader.LlamaReady(Variant(gpu)); }
        public override long EngineSize(bool gpu) { return AiDownloader.LlamaSize(Variant(gpu)); }
        public override string SharedFrom(string id, bool gpu) { return Catalog(id) == null ? null : AiDownloader.FromOtherApp(AiDownloader.ModelPath(Catalog(id))); }
        public override long UsedBytes() { return AiDownloader.UsedBytes(); }
        public override void RemoveAll() { AiDownloader.RemoveAll(); }
        public override bool Busy { get { return dl.Busy; } }
        public override void Start(string id, bool gpu) { dl.Start(Catalog(id), Variant(gpu)); }
        public override void Cancel() { dl.Cancel(); }
        public override IAiEngine Engine { get { return LocalAi.Instance; } }
        public override void Stop() { LocalAi.Instance.Stop(); }
        public override double MeasureSpeed(bool gpu, CancellationToken cancel) { return LocalAi.Instance.MeasureSpeed(gpu, cancel); }
    }
}
