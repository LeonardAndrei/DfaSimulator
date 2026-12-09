using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;
using Dfa.Core;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text.Json;
using Microsoft.Win32;

namespace Dfa.App
{
    public class RandExecutie
    {
        public int Pas { get; set; }
        public string Citit { get; set; } = "";
        public string Rest { get; set; } = "";
        public string Stare { get; set; } = "";
    }

    public partial class MainWindow : Window
    {
        private int numarStare = 0;
        private Ellipse? primaStareSelectata = null;
        private TextBlock? etichetaStart = null;
        private Core.Dfa automatLogic = new Core.Dfa();
        private Core.DfaRun? motorSimulare = null;
        private DispatcherTimer timerPlay = new DispatcherTimer();

        public MainWindow()
        {
            InitializeComponent();
            automatLogic.Alphabet = new HashSet<char> { 'a', 'b', 'c', 'd', '0', '1' };
            timerPlay.Interval = TimeSpan.FromMilliseconds(700);
            timerPlay.Tick += TimerPlay_Tick;
        }

        private void PanzaDesen_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (RadioAdaugaStare.IsChecked == true)
            {
                Point pozitieClick = e.GetPosition(PanzaDesen);
                string nume = "q" + numarStare;
                DeseneazaStare(nume, pozitieClick.X - 30, pozitieClick.Y - 30);
                automatLogic.States.Add(nume);
                numarStare++;
                ActualizeazaTabelTranzitii();
            }
        }

        private Ellipse DeseneazaStare(string nume, double x, double y)
        {
            Ellipse cerc = new Ellipse
            {
                Width = 60,
                Height = 60,
                Fill = Brushes.White,
                Stroke = Brushes.Black,
                StrokeThickness = 2,
                Tag = nume
            };
            cerc.MouseLeftButtonDown += Cerc_MouseLeftButtonDown;

            Canvas.SetLeft(cerc, x);
            Canvas.SetTop(cerc, y);

            TextBlock text = new TextBlock
            {
                Text = nume,
                FontSize = 16,
                FontWeight = FontWeights.Bold,
                IsHitTestVisible = false
            };
            Canvas.SetLeft(text, x + 20);
            Canvas.SetTop(text, y + 20);

            PanzaDesen.Children.Add(cerc);
            PanzaDesen.Children.Add(text);
            return cerc;
        }

        private void DeseneazaTranzitie(Ellipse sursa, Ellipse destinatie, char litera)
        {
            Line sageata = new Line { Stroke = Brushes.Black, StrokeThickness = 2 };
            sageata.X1 = Canvas.GetLeft(sursa) + 30;
            sageata.Y1 = Canvas.GetTop(sursa) + 30;
            sageata.X2 = Canvas.GetLeft(destinatie) + 30;
            sageata.Y2 = Canvas.GetTop(destinatie) + 30;
            PanzaDesen.Children.Insert(0, sageata);

            double midX = (sageata.X1 + sageata.X2) / 2;
            double midY = (sageata.Y1 + sageata.Y2) / 2 - 20;
            if (sursa == destinatie) midY = Canvas.GetTop(sursa) - 22;

            TextBlock literaSageata = new TextBlock
            {
                Text = litera.ToString(),
                FontSize = 16,
                FontWeight = FontWeights.Bold,
                Foreground = Brushes.Red,
                IsHitTestVisible = false
            };
            Canvas.SetLeft(literaSageata, midX);
            Canvas.SetTop(literaSageata, midY);
            PanzaDesen.Children.Add(literaSageata);
        }

        private void MarcheazaStartVizual(Ellipse cerc)
        {
            if (etichetaStart != null) PanzaDesen.Children.Remove(etichetaStart);

            etichetaStart = new TextBlock
            {
                Text = "START ->",
                FontSize = 14,
                FontWeight = FontWeights.Bold,
                Foreground = Brushes.Green,
                IsHitTestVisible = false
            };
            Canvas.SetLeft(etichetaStart, Canvas.GetLeft(cerc) - 70);
            Canvas.SetTop(etichetaStart, Canvas.GetTop(cerc) + 20);
            PanzaDesen.Children.Add(etichetaStart);
        }

        private void MarcheazaFinalVizual(Ellipse cerc)
        {
            Ellipse cercInterior = new Ellipse
            {
                Width = 50,
                Height = 50,
                Stroke = Brushes.Black,
                StrokeThickness = 2,
                IsHitTestVisible = false
            };
            Canvas.SetLeft(cercInterior, Canvas.GetLeft(cerc) + 5);
            Canvas.SetTop(cercInterior, Canvas.GetTop(cerc) + 5);
            PanzaDesen.Children.Add(cercInterior);
        }

        private void Cerc_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            Ellipse cerculApasat = (Ellipse)sender;
            string numeStare = cerculApasat.Tag.ToString()!;

            if (RadioAdaugaTranzitie.IsChecked == true)
            {
                if (primaStareSelectata == null)
                {
                    primaStareSelectata = cerculApasat;
                    primaStareSelectata.Stroke = Brushes.Red;
                }
                else
                {
                    if (string.IsNullOrEmpty(InputSimbol.Text)) return;
                    string numeSursa = primaStareSelectata.Tag.ToString()!;
                    char litera = InputSimbol.Text[0];

                    if (automatLogic.Transitions.ContainsKey((numeSursa, litera)))
                    {
                        MessageBox.Show($"Nu poti pune doua sageti cu '{litera}' din starea {numeSursa}!");
                        primaStareSelectata.Stroke = Brushes.Black;
                        primaStareSelectata = null;
                        e.Handled = true;
                        return;
                    }

                    automatLogic.Transitions.Add((numeSursa, litera), numeStare);
                    DeseneazaTranzitie(primaStareSelectata, cerculApasat, litera);

                    primaStareSelectata.Stroke = Brushes.Black;
                    primaStareSelectata = null;
                    ActualizeazaTabelTranzitii();
                }
            }
            else if (RadioStareStart.IsChecked == true)
            {
                MarcheazaStartVizual(cerculApasat);
                automatLogic.InitialState = numeStare;
                ActualizeazaTabelTranzitii();
            }
            else if (RadioStareFinala.IsChecked == true)
            {
                if (!automatLogic.FinalStates.Contains(numeStare))
                {
                    MarcheazaFinalVizual(cerculApasat);
                    automatLogic.FinalStates.Add(numeStare);
                    ActualizeazaTabelTranzitii();
                }
            }
            e.Handled = true;
        }


        private void ActualizeazaTabelTranzitii()
        {
            var dt = new DataTable();
            dt.Columns.Add("Stare");

            var simboluriFolosite = automatLogic.Transitions.Keys.Select(k => k.Item2).Distinct().OrderBy(c => c).ToList();
            if (simboluriFolosite.Count == 0) { simboluriFolosite.Add('a'); simboluriFolosite.Add('b'); }

            foreach (char s in simboluriFolosite) dt.Columns.Add(s.ToString());

            foreach (string st in automatLogic.States.OrderBy(x => x))
            {
                var row = dt.NewRow();
                string prefix = "";
                if (st == automatLogic.InitialState) prefix += "-> ";
                if (automatLogic.FinalStates.Contains(st)) prefix += "* ";
                row["Stare"] = prefix + st;

                foreach (char s in simboluriFolosite)
                {
                    row[s.ToString()] = automatLogic.Transitions.TryGetValue((st, s), out string? dest) ? dest : "-";
                }
                dt.Rows.Add(row);
            }

            TabelTranzitii.ItemsSource = dt.DefaultView;
        }

        private void ActualizeazaTabelExecutie()
        {
            if (motorSimulare == null)
            {
                TabelExecutie.ItemsSource = null;
                return;
            }

            var lista = new List<RandExecutie>();
            for (int i = 0; i <= motorSimulare.PasCurent; i++)
            {
                string citit = i == 0 ? "-" : motorSimulare.Word[i - 1].ToString();
                string rest = i < motorSimulare.Word.Length ? motorSimulare.Word.Substring(i) : "vid";
                lista.Add(new RandExecutie
                {
                    Pas = i,
                    Citit = citit,
                    Rest = rest,
                    Stare = motorSimulare.IstoricStari[i]
                });
            }

            TabelExecutie.ItemsSource = lista;
        }

        // salvare si incarcare json si exemple

        private void ButonSalveaza_Click(object sender, RoutedEventArgs e)
        {
            var doc = new DfaDocument
            {
                InitialState = automatLogic.InitialState ?? "",
                FinalStates = new List<string>(automatLogic.FinalStates)
            };

            foreach (var element in PanzaDesen.Children)
            {
                if (element is Ellipse cerc && cerc.Tag != null)
                {
                    doc.States.Add(new StateVisual
                    {
                        Name = cerc.Tag.ToString()!,
                        X = Canvas.GetLeft(cerc),
                        Y = Canvas.GetTop(cerc)
                    });
                }
            }

            foreach (var tr in automatLogic.Transitions)
            {
                doc.Transitions.Add(new TransitionData
                {
                    From = tr.Key.Item1,
                    Symbol = tr.Key.Item2,
                    To = tr.Value
                });
            }

            SaveFileDialog dlg = new SaveFileDialog { Filter = "Fisier AFD (*.dfa.json)|*.dfa.json" };
            if (dlg.ShowDialog() == true)
            {
                string json = JsonSerializer.Serialize(doc, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(dlg.FileName, json);
                MessageBox.Show("Salvat cu succes!");
            }
        }

        private void ButonIncarca_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog { Filter = "Fisier AFD (*.dfa.json)|*.dfa.json|Toate (*.*)|*.*" };
            if (dlg.ShowDialog() == true)
            {
                try
                {
                    string json = File.ReadAllText(dlg.FileName);
                    var doc = JsonSerializer.Deserialize<DfaDocument>(json);
                    if (doc != null) IncarcaDinDocument(doc);
                }
                catch
                {
                    MessageBox.Show("Eroare: fisierul JSON este invalid sau corupt.");
                }
            }
        }

        private void ButonExemplu_Click(object sender, RoutedEventArgs e)
        {
            var doc = new DfaDocument
            {
                InitialState = "q0",
                FinalStates = new List<string> { "q0" },
                States = new List<StateVisual>
                {
                    new StateVisual { Name = "q0", X = 150, Y = 150 },
                    new StateVisual { Name = "q1", X = 380, Y = 150 }
                },
                Transitions = new List<TransitionData>
                {
                    new TransitionData { From = "q0", Symbol = 'a', To = "q1" },
                    new TransitionData { From = "q1", Symbol = 'a', To = "q0" },
                    new TransitionData { From = "q0", Symbol = 'b', To = "q0" },
                    new TransitionData { From = "q1", Symbol = 'b', To = "q1" }
                }
            };
            IncarcaDinDocument(doc);
        }

        private void IncarcaDinDocument(DfaDocument doc)
        {
            ButonStergeTot_Click(this, new RoutedEventArgs());

            var cercuri = new Dictionary<string, Ellipse>();
            foreach (var st in doc.States)
            {
                var cerc = DeseneazaStare(st.Name, st.X, st.Y);
                cercuri[st.Name] = cerc;
                automatLogic.States.Add(st.Name);
            }
            numarStare = doc.States.Count;

            if (!string.IsNullOrEmpty(doc.InitialState) && cercuri.ContainsKey(doc.InitialState))
            {
                automatLogic.InitialState = doc.InitialState;
                MarcheazaStartVizual(cercuri[doc.InitialState]);
            }

            foreach (var f in doc.FinalStates)
            {
                if (cercuri.ContainsKey(f))
                {
                    automatLogic.FinalStates.Add(f);
                    MarcheazaFinalVizual(cercuri[f]);
                }
            }

            foreach (var tr in doc.Transitions)
            {
                if (cercuri.ContainsKey(tr.From) && cercuri.ContainsKey(tr.To))
                {
                    automatLogic.Transitions[(tr.From, tr.Symbol)] = tr.To;
                    DeseneazaTranzitie(cercuri[tr.From], cercuri[tr.To], tr.Symbol);
                }
            }
            ActualizeazaTabelTranzitii();
        }


        private void ButonStergeTot_Click(object sender, RoutedEventArgs e)
        {
            OprestePlay();
            PanzaDesen.Children.Clear();
            numarStare = 0;
            primaStareSelectata = null;
            etichetaStart = null;
            motorSimulare = null;
            automatLogic = new Core.Dfa();
            automatLogic.Alphabet = new HashSet<char> { 'a', 'b', 'c', 'd', '0', '1' };
            TextVerdict.Text = "";
            TabelTranzitii.ItemsSource = null;
            TabelExecutie.ItemsSource = null;
        }

        private void InputCuvant_GotFocus(object sender, RoutedEventArgs e)
        {
            if (InputCuvant.Text == "Introdu un cuvant...") { InputCuvant.Text = ""; InputCuvant.Foreground = Brushes.Black; }
        }

        private void InputCuvant_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(InputCuvant.Text)) { InputCuvant.Text = "Introdu un cuvant..."; InputCuvant.Foreground = Brushes.Gray; }
        }

        private void ColoreazaStareCurenta(string numeStare)
        {
            foreach (var element in PanzaDesen.Children)
            {
                if (element is Ellipse cerc && cerc.Tag != null) cerc.Fill = Brushes.White;
            }
            foreach (var element in PanzaDesen.Children)
            {
                if (element is Ellipse cerc && cerc.Tag != null && cerc.Tag.ToString() == numeStare)
                {
                    cerc.Fill = Brushes.Orange;
                    break;
                }
            }
        }

        private void ButonIncepe_Click(object sender, RoutedEventArgs e)
        {
            OprestePlay();
            string cuvant = InputCuvant.Text;
            if (cuvant == "Introdu un cuvant...") cuvant = "";

            var validator = new DfaValidator();
            var erori = validator.Validate(automatLogic);
            if (erori.Count > 0)
            {
                MessageBox.Show(string.Join("\n", erori));
                return;
            }

            motorSimulare = new DfaRun(automatLogic, cuvant);
            TextVerdict.Text = $"Pas 0 din {cuvant.Length}";
            TextVerdict.Foreground = Brushes.Black;
            ColoreazaStareCurenta(motorSimulare.GetStareCurenta());
            ActualizeazaTabelExecutie();
        }

        private void ButonInainte_Click(object sender, RoutedEventArgs e)
        {
            ExecutaUnPas();
        }

        private bool ExecutaUnPas()
        {
            if (motorSimulare == null) return false;

            bool aReusit = motorSimulare.StepForward();
            ColoreazaStareCurenta(motorSimulare.GetStareCurenta());
            ActualizeazaTabelExecutie();

            if (!aReusit && motorSimulare.PasCurent < motorSimulare.Word.Length)
            {
                TextVerdict.Text = "RESPINS: Nu exista sageata";
                TextVerdict.Foreground = Brushes.Red;
                OprestePlay();
                return false;
            }
            else if (motorSimulare.PasCurent == motorSimulare.Word.Length)
            {
                if (motorSimulare.IsAcceptat())
                {
                    TextVerdict.Text = "ACCEPTAT: S-a oprit in stare finala";
                    TextVerdict.Foreground = Brushes.Green;
                }
                else
                {
                    TextVerdict.Text = "RESPINS: Nu s-a oprit in stare finala";
                    TextVerdict.Foreground = Brushes.Red;
                }
                OprestePlay();
                return false;
            }
            else
            {
                TextVerdict.Text = $"Pas {motorSimulare.PasCurent} din {motorSimulare.Word.Length}";
                return true;
            }
        }

        private void ButonInapoi_Click(object sender, RoutedEventArgs e)
        {
            OprestePlay();
            if (motorSimulare != null)
            {
                motorSimulare.StepBack();
                ColoreazaStareCurenta(motorSimulare.GetStareCurenta());
                ActualizeazaTabelExecutie();
                TextVerdict.Text = $"Pas {motorSimulare.PasCurent} din {motorSimulare.Word.Length}";
                TextVerdict.Foreground = Brushes.Black;
            }
        }

        private void ButonReset_Click(object sender, RoutedEventArgs e)
        {
            OprestePlay();
            if (motorSimulare != null)
            {
                motorSimulare.Reset();
                ColoreazaStareCurenta(motorSimulare.GetStareCurenta());
                ActualizeazaTabelExecutie();
                TextVerdict.Text = $"Pas 0 din {motorSimulare.Word.Length}";
                TextVerdict.Foreground = Brushes.Black;
            }
        }

        private void ButonPlay_Click(object sender, RoutedEventArgs e)
        {
            if (motorSimulare == null) ButonIncepe_Click(sender, e);
            if (motorSimulare == null) return;

            if (timerPlay.IsEnabled)
            {
                OprestePlay();
            }
            else
            {
                timerPlay.Start();
                ButonPlay.Content = "Pauza";
            }
        }

        private void TimerPlay_Tick(object? sender, EventArgs e)
        {
            ExecutaUnPas();
        }

        private void OprestePlay()
        {
            timerPlay.Stop();
            ButonPlay.Content = "Play";
        }

        private void ButonFinal_Click(object sender, RoutedEventArgs e)
        {
            OprestePlay();
            if (motorSimulare == null) ButonIncepe_Click(sender, e);
            if (motorSimulare == null) return;

            while (ExecutaUnPas()) { }
        }

        private void ButonValidatorAuto_Click(object sender, RoutedEventArgs e)
        {
            var fereastra = new ValidatorAutoWindow();
            fereastra.Show();
        }
    }
}