using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using GestioneAuleStudio;

namespace GestioneAuleStudio
{
    public class Aula
    {
        public string Nome { get; set; }
        public int CapienzaMassima { get; set; }
        // Dizionario per gestire i posti occupati: Chiave = "Data_FasciaOraria", Valore = PostiOccupati
        public Dictionary<string, int> Occupazione { get; set; } = new Dictionary<string, int>();

        public Aula(string nome, int capienza)
        {
            Nome = nome;
            CapienzaMassima = capienza;
        }

        public int PostiDisponibili(string chiaveDataOra)
        {
            if (!Occupazione.ContainsKey(chiaveDataOra)) return CapienzaMassima;
            return CapienzaMassima - Occupazione[chiaveDataOra];
        }
    }

    public class Prenotazione
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Studente { get; set; }
        public string AulaNome { get; set; }
        public string Giorno { get; set; }
        public string FasciaOraria { get; set; }
        public int PostiPrenotati { get; set; }

        public string GetChiave() => $"{Giorno}_{FasciaOraria}";
    }
}
class Program
    {
        static List<Aula> aule = new List<Aula> { new Aula("centrale", 20), new Aula("succursale", 15) };
        static List<Prenotazione> prenotazioni = new List<Prenotazione>();

        static void Main(string[] args)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== SISTEMA PRENOTAZIONE AULE STUDIO ===");
                Console.WriteLine("1. Studente");
                Console.WriteLine("2. Amministratore");
                Console.WriteLine("0. Esci");
                Console.Write("Seleziona ruolo: ");
                
                string scelta = Console.ReadLine();
                if (scelta == "1") MenuStudente();
                else if (scelta == "2") MenuAdmin();
                else if (scelta == "0") break;
            }
        }

        // --- MENU STUDENTE ---
        static void MenuStudente()
        {
            Console.Write("Inserisci il tuo nome: ");
            string nome = Console.ReadLine();

            while (true)
            {
                Console.WriteLine($"\nBenvenuto {nome}. 1.Prenota | 2.Visualizza | 3.Modifica | 4.Cancella | 0.Indietro");
                string scelta = Console.ReadLine();

                if (scelta == "1") PrenotaAula(nome);
                else if (scelta == "2") MostraPrenotazioni(nome);
                else if (scelta == "3") ModificaPrenotazione(nome);
                else if (scelta == "4") CancellaPrenotazione(nome);
                else if (scelta == "0") break;
            }
        }

        static void PrenotaAula(string nome)
        {
            Console.WriteLine("\nAule disponibili:");
            aule.ForEach(a => Console.WriteLine($"- {a.Nome} (Capienza: {a.CapienzaMassima})"));
            
            Console.Write("Inserisci nome aula: ");
            string nomeAula = Console.ReadLine();
            var aula = aule.FirstOrDefault(a => a.Nome.Equals(nomeAula, StringComparison.OrdinalIgnoreCase));

            if (aula == null) { Console.WriteLine("Aula non trovata!"); return; }

            Console.Write("Giorno (es. 2024-05-20): ");
            string giorno = Console.ReadLine();
            Console.Write("Fascia Oraria (es. 09-11): ");
            string ora = Console.ReadLine();
            Console.Write("Posti da prenotare: ");
            int posti = int.Parse(Console.ReadLine());

            string chiave = $"{giorno}_{ora}";
            if (aula.PostiDisponibili(chiave) >= posti)
            {
                prenotazioni.Add(new Prenotazione { Studente = nome, AulaNome = aula.Nome, Giorno = giorno, FasciaOraria = ora, PostiPrenotati = posti });
                if (!aula.Occupazione.ContainsKey(chiave)) aula.Occupazione[chiave] = 0;
                aula.Occupazione[chiave] += posti;
                Console.WriteLine("Prenotazione effettuata!");
            }
            else
            {
                Console.WriteLine("Posti insufficienti!");
            }
        }

        static void MostraPrenotazioni(string nome)
        {
            var mie = prenotazioni.Where(p => p.Studente == nome).ToList();
            if (!mie.Any()) Console.WriteLine("Nessuna prenotazione trovata.");
            foreach (var p in mie)
                Console.WriteLine($"ID: {p.Id.ToString().Substring(0,5)} | {p.AulaNome} | {p.Giorno} | {p.FasciaOraria} | Posti: {p.PostiPrenotati}");
        }

        static void CancellaPrenotazione(string nome)
        {
            MostraPrenotazioni(nome);
            Console.Write("Inserisci l'inizio dell'ID della prenotazione da cancellare: ");
            string idPart = Console.ReadLine();
            var p = prenotazioni.FirstOrDefault(x => x.Studente == nome && x.Id.ToString().StartsWith(idPart));

            if (p != null)
            {
                var aula = aule.First(a => a.Nome == p.AulaNome);
                aula.Occupazione[p.GetChiave()] -= p.PostiPrenotati;
                prenotazioni.Remove(p);
                Console.WriteLine("Cancellata con successo.");
            }
        }

        static void ModificaPrenotazione(string nome)
        {
            // La modifica è concettualmente una cancellazione seguita da una nuova prenotazione
            MostraPrenotazioni(nome);
            Console.Write("ID da modificare: ");
            string idPart = Console.ReadLine();
            var p = prenotazioni.FirstOrDefault(x => x.Studente == nome && x.Id.ToString().StartsWith(idPart));

            if (p != null)
            {
                Console.WriteLine("Nuovi dati:");
                Console.Write("Nuovo Giorno: "); 
                string giorno = Console.ReadLine();
                Console.Write("Nuova Ora: "); 
                string ora = Console.ReadLine();
                Console.Write("Nuovo numero di posti: ");
                string posti = Console.ReadLine();

                p.Giorno = giorno;
                p.FasciaOraria = ora;
                p.PostiPrenotati = int.Parse(posti);

                // Logica di verifica disponibilità semplificata:
                // Qui dovresti rimuovere temporaneamente la vecchia occupazione per vedere se la nuova è valida
                Console.WriteLine("Funzionalità di aggiornamento dati in corso...");
                
            }
        }

        // --- MENU AMMINISTRATORE ---
        static void MenuAdmin()
        {
            while (true)
            {
                Console.WriteLine("\n--- ADMIN PANEL ---");
                Console.WriteLine("1. Lista Prenotazioni | 2. Aggiungi Aula | 3. Elimina Aula | 4. Aumenta Capienza | 5. Elimina Singola Prenotazione | 0. Esci");
                string scelta = Console.ReadLine();

                if (scelta == "1")
                    {
                    Console.WriteLine("\n--- ELENCO COMPLETO PRENOTAZIONI ---");
                    if (!prenotazioni.Any()) Console.WriteLine("Nessuna prenotazione presente.");
    
                    foreach (var p in prenotazioni)
                        {
                        var aula = aule.First(a => a.Nome == p.AulaNome);
                        // Mostriamo l'ID parziale per facilitare l'eliminazione
                        Console.WriteLine($"ID: {p.Id.ToString().Substring(0, 8)}... | Studente: {p.Studente} | Aula: {p.AulaNome} | Data: {p.Giorno} | Ora: {p.FasciaOraria} | Posti: {p.PostiPrenotati}");
                        }
                    }
                else if (scelta == "2")
                {
                    Console.Write("Nome nuova aula: "); string n = Console.ReadLine();
                    Console.Write("Capienza: "); int c = int.Parse(Console.ReadLine());
                    aule.Add(new Aula(n, c));
                }
                else if (scelta == "3")
                {
                    Console.Write("Nome aula da eliminare: "); string n = Console.ReadLine();
                    aule.RemoveAll(a => a.Nome == n);
                    prenotazioni.RemoveAll(p => p.AulaNome == n);
                    Console.WriteLine("Aula e relative prenotazioni rimosse.");
                }
                else if (scelta == "4")
                {
                    Console.Write("Nome aula: "); string n = Console.ReadLine();
                    var aula = aule.FirstOrDefault(a => a.Nome == n);
                    if (aula != null)
                    {
                        Console.Write($"Capienza attuale {aula.CapienzaMassima}. Nuova capienza: ");
                        int nc = int.Parse(Console.ReadLine());
                        if (nc > aula.CapienzaMassima) aula.CapienzaMassima = nc;
                        else Console.WriteLine("Errore: Puoi solo aumentare la capienza.");
                    }
                }
                 else if (scelta == "5")
                {
                    // MOSTRA LA LISTA PER PERMETTERE DI SCEGLIERE L'ID
                    Console.WriteLine("\nSeleziona l'ID della prenotazione da eliminare:");
                    foreach (var p in prenotazioni)
                    Console.WriteLine($"ID: {p.Id.ToString().Substring(0, 8)} | {p.Studente} - {p.AulaNome}");

                    Console.Write("\nInserisci l'ID (anche solo i primi caratteri): ");
                    string idDaEliminare = Console.ReadLine();

                    // Ricerca della prenotazione
                    var pren = prenotazioni.FirstOrDefault(x => x.Id.ToString().StartsWith(idDaEliminare));

                    if (pren != null)
                    {
                        // 1. Recuperiamo l'aula associata
                        var aula = aule.FirstOrDefault(a => a.Nome == pren.AulaNome);
        
                        if (aula != null)
                        {
                            // 2. Liberiamo i posti nel dizionario Occupazione dell'aula
                            string chiave = pren.GetChiave();
                            aula.Occupazione[chiave] -= pren.PostiPrenotati;
            
                            // 3. Rimuoviamo la prenotazione dalla lista globale
                            prenotazioni.Remove(pren);
            
                            Console.WriteLine($"Prenotazione di {pren.Studente} eliminata con successo. Posti liberati nell'aula {pren.AulaNome}.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Errore: ID non trovato.");
                    }
                }
                else if (scelta == "0") break;
            }
        }
    }