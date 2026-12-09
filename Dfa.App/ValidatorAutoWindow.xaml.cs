using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Dfa.Core;

namespace Dfa.App
{
    public partial class ValidatorAutoWindow : Window
    {
        private Core.Dfa automatAuto = new Core.Dfa();
        private Dictionary<string, string> mesajeStari = new Dictionary<string, string>();

        public ValidatorAutoWindow()
        {
            InitializeComponent();
            ConstruiesteAutomat();
        }

        private void ConstruiesteAutomat()
        {
            automatAuto.Alphabet = new HashSet<char> { 'B', 'L', 'C', '_' };
            automatAuto.InitialState = "q0";
            automatAuto.FinalStates = new HashSet<string> { "qFinal" };

            string[] stari = { "q0", "qB", "qL1", "qL2", "qB_sp", "qJ_sp", "qBC1", "qBC2", "qBC3", "qJC1", "qJC2", "qSp2", "qF1", "qF2", "qFinal" };
            foreach (var s in stari) automatAuto.States.Add(s);

            var t = automatAuto.Transitions;
            // judet: bucuresti sau 2 litere
            t[("q0", 'B')] = "qB";
            t[("q0", 'L')] = "qL1";

            t[("qB", '_')] = "qB_sp";
            t[("qB", 'L')] = "qL2";
            t[("qB", 'B')] = "qL2";

            t[("qL1", 'L')] = "qL2";
            t[("qL1", 'B')] = "qL2";

            t[("qL2", '_')] = "qJ_sp";

            // 2 sau 3 cifre bucuresti
            t[("qB_sp", 'C')] = "qBC1";
            t[("qBC1", 'C')] = "qBC2";
            t[("qBC2", 'C')] = "qBC3";
            t[("qBC2", '_')] = "qSp2";
            t[("qBC3", '_')] = "qSp2";

            // exact 2 cifre alte judete 
            t[("qJ_sp", 'C')] = "qJC1";
            t[("qJC1", 'C')] = "qJC2";
            t[("qJC2", '_')] = "qSp2";

            // ultimele 3 litere
            t[("qSp2", 'L')] = "qF1"; t[("qSp2", 'B')] = "qF1";
            t[("qF1", 'L')] = "qF2"; t[("qF1", 'B')] = "qF2";
            t[("qF2", 'L')] = "qFinal"; t[("qF2", 'B')] = "qFinal";

            mesajeStari["q0"] = "Astept codul de judet (ex: B, BV, CJ)...";
            mesajeStari["qB"] = "Astept spatiu (Bucuresti) sau a doua litera de judet.";
            mesajeStari["qL1"] = "Astept a doua litera a judetului.";
            mesajeStari["qL2"] = "Astept spatiu dupa codul de judet.";
            mesajeStari["qB_sp"] = "Astept 2 sau 3 cifre.";
            mesajeStari["qJ_sp"] = "Astept exact 2 cifre.";
            mesajeStari["qBC1"] = "Astept inca o cifra (sau doua).";
            mesajeStari["qBC2"] = "Astept a 3-a cifra sau spatiu.";
            mesajeStari["qBC3"] = "Astept spatiu dupa cifre.";
            mesajeStari["qJC1"] = "Astept a 2-a cifra.";
            mesajeStari["qJC2"] = "Astept spatiu dupa cifre.";
            mesajeStari["qSp2"] = "Astept 3 litere la final.";
            mesajeStari["qF1"] = "Astept inca 2 litere.";
            mesajeStari["qF2"] = "Astept ultima litera.";
            mesajeStari["qFinal"] = "VALID: Numar de inmatriculare corect!";
        }

        private string MapeazaLaClase(string text)
        {
            char[] rez = new char[text.Length];
            for (int i = 0; i < text.Length; i++)
            {
                char c = text[i];
                if (c == 'B') rez[i] = 'B';
                else if (c >= 'A' && c <= 'Z') rez[i] = 'L';
                else if (c >= '0' && c <= '9') rez[i] = 'C';
                else if (c == ' ') rez[i] = '_';
                else rez[i] = '?';
            }
            return new string(rez);
        }

        private void InputPlaca_TextChanged(object sender, TextChangedEventArgs e)
        {
            string raw = InputPlaca.Text.ToUpper();
            if (string.IsNullOrEmpty(raw))
            {
                BannerStatus.Background = new SolidColorBrush(Color.FromRgb(238, 238, 238));
                TextStatus.Text = mesajeStari["q0"];
                TextStatus.Foreground = Brushes.Black;
                TextStareAFD.Text = "Stare curenta AFD: q0";
                return;
            }

            string codificat = MapeazaLaClase(raw);
            var run = new DfaRun(automatAuto, codificat);

            bool blocat = false;
            for (int i = 0; i < codificat.Length; i++)
            {
                if (!run.StepForward())
                {
                    blocat = true;
                    break;
                }
            }

            string stare = run.GetStareCurenta();
            TextStareAFD.Text = $"Stare curenta AFD: {stare} | Clase citite: {codificat}";

            if (blocat)
            {
                BannerStatus.Background = new SolidColorBrush(Color.FromRgb(253, 232, 232));
                TextStatus.Text = "INVALID: Format gresit!";
                TextStatus.Foreground = Brushes.DarkRed;
            }
            else if (run.IsAcceptat())
            {
                BannerStatus.Background = new SolidColorBrush(Color.FromRgb(227, 244, 234));
                TextStatus.Text = mesajeStari["qFinal"];
                TextStatus.Foreground = Brushes.DarkGreen;
            }
            else
            {
                BannerStatus.Background = new SolidColorBrush(Color.FromRgb(253, 241, 220));
                TextStatus.Text = "Incomplet: " + mesajeStari[stare];
                TextStatus.Foreground = Brushes.DarkGoldenrod;
            }
        }
    }
}