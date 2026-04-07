using Models;

namespace ViewModels
{
    /// <summary>
    /// Fornisce funzionalità per aggiornare e recuperare informazioni sull'applicazione e sulle operazioni recenti,
    /// incapsulando i dati di stato dell'applicazione.
    /// </summary>
    /// <remarks>Questa classe funge da view model per presentare e gestire le informazioni relative
    /// all'applicazione, come nome, versione, autore e dettagli sulle operazioni eseguite. È progettata per essere
    /// utilizzata in scenari in cui è necessario separare la logica di presentazione dai dati di dominio.</remarks>
    public class InfoViewModel
    {
        private readonly AppInfoModel _model;

        /// <summary>
        /// Initializza una nuova istanza della classe InfoViewModel utilizzando il modello di informazioni
        /// dell'applicazione specificato.
        /// </summary>
        /// <param name="model">Il modello contenente le informazioni dell'applicazione da esporre tramite la vista. Non può essere null.</param>
        public InfoViewModel(AppInfoModel model)
        {
            _model = model;
        }

        /// <summary>
        /// Aggiorna le informazioni sull'ultima operazione eseguita e incrementa il contatore delle operazioni.
        /// </summary>
        /// <param name="operazione"></param>
        public void AggiornaOperazione(string operazione)
        {
            _model.UltimaOperazione = operazione;
            _model.NumeroOperazioni++;
        }


        /// <summary>
        /// Restituisce una stringa formattata contenente informazioni dettagliate sull'applicazione e sullo stato
        /// corrente del modello.
        /// </summary>
        /// <remarks>La stringa restituita è destinata principalmente a scopi di visualizzazione o
        /// diagnostica e riflette lo stato attuale delle proprietà del modello associato.</remarks>
        /// <returns>Una stringa che include il nome, la versione, l'autore dell'applicazione, la data corrente, l'ultima
        /// operazione eseguita e il numero totale di operazioni.</returns>
        public string GetInfo()
        {
            return $@"
                    ===== INFORMAZIONI =====
                    Nome: {_model.NomeApp}
                    Versione: {_model.Versione}
                    Autore: {_model.Autore}

                    Data: {_model.DataCorrente}

                    Ultima Operazione: {_model.UltimaOperazione}
                    Numero Operazioni: {_model.NumeroOperazioni}
                    ========================";
        }
    }
}