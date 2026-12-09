using System.Collections.Generic;

namespace Dfa.Core
{
    public class DfaRun
    {
        public Dfa Automaton { get; }
        public string Word { get; }
        public List<string> IstoricStari { get; } = new List<string>();
        public int PasCurent { get; private set; }

        public DfaRun(Dfa automaton, string word)
        {
            Automaton = automaton;
            Word = word ?? "";
            Reset();
        }

        public void Reset()
        {
            IstoricStari.Clear();
            IstoricStari.Add(Automaton.InitialState);
            PasCurent = 0;
        }

        public bool StepForward()
        {
            if (PasCurent >= Word.Length) return false;

            string stareCurenta = IstoricStari[PasCurent];
            char litera = Word[PasCurent];
            var cheie = (stareCurenta, litera);

            if (Automaton.Transitions.ContainsKey(cheie))
            {
                IstoricStari.Add(Automaton.Transitions[cheie]);
                PasCurent++;
                return true;
            }
            return false;
        }

        public bool StepBack()
        {
            if (PasCurent > 0)
            {
                IstoricStari.RemoveAt(PasCurent);
                PasCurent--;
                return true;
            }
            return false;
        }

        public string GetStareCurenta()
        {
            return IstoricStari[PasCurent];
        }

        public bool IsAcceptat()
        {
            return PasCurent == Word.Length && Automaton.FinalStates.Contains(GetStareCurenta());
        }

        public bool RunToEnd()
        {
            Reset();
            while (PasCurent < Word.Length)
            {
                if (!StepForward()) return false;
            }
            return IsAcceptat();
        }
    }
}