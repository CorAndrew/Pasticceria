using System;
using System.IO;
using System.Windows.Forms;
using Microsoft.VisualBasic;

namespace Pasticceria
{
    public partial class Form1 : Form
    {
        // Definire gli enum per frolla e marmellata
        enum TipoDiFrolla
        {
            Classica,
            Integrale
        }
        enum Marmellata
        {
            Albicocca,
            Fragola
        }

        // Definire la struttura Crostata
        struct Crostata
        {
            public string nome;
            public TipoDiFrolla frolla;
            public Marmellata marmellata;
            public int tempo;
            public float diametro;
            public bool decorazione;

            public Crostata(string n, TipoDiFrolla f, Marmellata m, int t, float d, bool dec)
            {
                nome = n;
                frolla = f;
                marmellata = m;
                tempo = t;
                diametro = d;
                decorazione = dec;
            }
        }
        Crostata[] ricette = new Crostata[10];
        int pos = 0;
        string path = "ricette.csv";

        public Form1()
        {
            InitializeComponent();
            CaricaDaFile();
        }

        // Leggere il file CSV e riempire l'array
        private void CaricaDaFile()
        {
            if (File.Exists(path))
            {
                using (StreamReader sr = new StreamReader(path))
                {
                    string riga;
                    while ((riga = sr.ReadLine()) != null && pos < ricette.Length)
                    {
                        string[] d = riga.Split(';');
                        if (d.Length == 6)
                        {
                            ricette[pos] = new Crostata(
                                d[0],
                                (TipoDiFrolla)Enum.Parse(typeof(TipoDiFrolla), d[1]),
                                (Marmellata)Enum.Parse(typeof(Marmellata), d[2]),
                                int.Parse(d[3]),
                                float.Parse(d[4]),
                                bool.Parse(d[5])
                            );
                            pos++;
                        }
                    }
                }
                MostraArray();
            }
        }

        // Visualizzare nella ListBox
        private void MostraArray()
        {
            listBox1.Items.Clear();
            for (int i = 0; i < pos; i++)
            {
                // Dichiarare la variabile per la stringa della decorazione
                string dec;

                if (ricette[i].decorazione == true)
                {
                    dec = "Sì";
                }
                else
                {
                    dec = "No";
                }

                listBox1.Items.Add($"{ricette[i].nome.ToUpper()} - {ricette[i].marmellata} ({ricette[i].tempo} min) - Decorazione: {dec}");
            }
        }

        private void btnSalva_Click(object sender, EventArgs e)
        {
            // Verificare che ci sia spazio nell'array
            if (pos >= ricette.Length)
            {
                MessageBox.Show("Ricettario pieno!");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtNome.Text) ||
                string.IsNullOrWhiteSpace(txtTempo.Text) ||
                string.IsNullOrWhiteSpace(txtDiametro.Text))
            {
                MessageBox.Show("Compilare tutti i campi di testo.");
                return;
            }

            // Controllare che sia stata effettuata una selezione nelle ComboBox
            if (comboFrolla.SelectedIndex == -1 || comboMarmellata.SelectedIndex == -1)
            {
                MessageBox.Show("Selezionare frolla e marmellata dalle liste.");
                return;
            }

            bool tempoValido = int.TryParse(txtTempo.Text, out int tempoConvertito);
            bool diametroValido = float.TryParse(txtDiametro.Text, out float diametroConvertito);

            // Verificare che i numeri siano validi e positivi
            if (tempoValido && diametroValido && tempoConvertito > 0 && diametroConvertito > 0)
            {
                // Convertire i testi delle combo nei rispettivi tipi Enum
                TipoDiFrolla frollaScelta = (TipoDiFrolla)Enum.Parse(typeof(TipoDiFrolla), comboFrolla.Text);
                Marmellata marmellataScelta = (Marmellata)Enum.Parse(typeof(Marmellata), comboMarmellata.Text);

                bool Decorazione = radioDecorazione.Checked;

                // Inserire la nuova crostata nell'array
                ricette[pos] = new Crostata(
                    txtNome.Text.Trim(),
                    frollaScelta,
                    marmellataScelta,
                    tempoConvertito,
                    diametroConvertito,
                    Decorazione
                );

                // Scrivere i dati nel file CSV (Append: true)
                using (StreamWriter sw = new StreamWriter(path, true))
                {
                    sw.WriteLine($"{ricette[pos].nome};{ricette[pos].frolla};{ricette[pos].marmellata};{ricette[pos].tempo};{ricette[pos].diametro};{ricette[pos].decorazione}");
                }

                pos++;

                MostraArray();

                txtNome.Clear();
                txtTempo.Clear();
                txtDiametro.Clear();
                txtNome.Focus();

                MessageBox.Show("Ricetta salvata correttamente nel file");
            }
            else
            {
                MessageBox.Show("Inserire valori numerici validi");
            }
        }

        // Cercare per tipo di marmellata nell'array
        private void btnCerca_Click(object sender, EventArgs e)
        {
            string ricerca = Interaction.InputBox("Quale marmellata cerchi?", "Ricerca Ricetta", "");

            if (ricerca != "")
            {
                listBox1.Items.Clear();
                bool trovato = false;

                // Scorrere l'array fino alla posizione attuale
                for (int i = 0; i < pos; i++)
                {
                    // Convertire l'enum in testo
                    string marmellataPresente = ricette[i].marmellata.ToString().ToLower();
                    string marmellataCercata = ricerca.ToLower();

                    if (marmellataPresente == marmellataCercata)
                    {
                        listBox1.Items.Add(ricette[i].nome + " - Marmellata: " + ricette[i].marmellata);
                        trovato = true;
                    }
                }

                if (trovato == false)
                {
                    MessageBox.Show("Nessuna crostata trovata con marmellata di " + ricerca);
                    MostraArray();
                }
            }
        }
        private void btnOrdina_Click(object sender, EventArgs e)
        {
            if (pos > 1)
            {
                for (int i = 0; i < pos - 1; i++)
                {
                    for (int j = 0; j < pos - i - 1; j++)
                    {
                        // string.Compare restituisce un numero > 0 se il primo nome è alfabeticamente dopo il secondo
                        if (string.Compare(ricette[j].nome, ricette[j + 1].nome, StringComparison.OrdinalIgnoreCase) > 0)
                        {
                            // Effettuare lo scambio usando una variabile temporanea dello stesso tipo della struct
                            Crostata temp = ricette[j];
                            ricette[j] = ricette[j + 1];
                            ricette[j + 1] = temp;
                        }
                    }
                }
                MostraArray();

                MessageBox.Show("Ricette ordinate alfabeticamente");
            }
            else
            {
                MessageBox.Show("Inserire almeno due ricette");
            }
        }
    }
}

    