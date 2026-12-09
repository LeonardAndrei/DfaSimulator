using System.Collections.Generic;

namespace Dfa.Core
{
    public class DfaValidator
    {
        public List<string> Validate(Dfa automaton)
        {
            var issues = new List<string>();

            if (string.IsNullOrEmpty(automaton.InitialState))
            {
                issues.Add("Eroare: Automatul nu are o stare initiala definita.");
            }
            else if (!automaton.States.Contains(automaton.InitialState))
            {
                issues.Add($"Eroare: Starea initiala '{automaton.InitialState}' nu exista în lista de stari.");
            }

            foreach (var transition in automaton.Transitions)
            {
                string fromState = transition.Key.Item1;
                char symbol = transition.Key.Item2;
                string toState = transition.Value;

                if (!automaton.Alphabet.Contains(symbol))
                {
                    issues.Add($"Eroare: Simbolul '{symbol}' din tranzitia {fromState} -> {toState} nu este în alfabet.");
                }

                if (!automaton.States.Contains(fromState) || !automaton.States.Contains(toState))
                {
                    issues.Add($"Eroare: O tranzitie foloseste stari care nu au fost definite.");
                }
            }

            return issues;
        }
    }
}