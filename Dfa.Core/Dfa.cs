using System.Collections.Generic;

namespace Dfa.Core
{
    public class Dfa
    {
        public HashSet<char> Alphabet { get; set; } = new HashSet<char>();
        public HashSet<string> States { get; set; } = new HashSet<string>();
        public string InitialState { get; set; }
        public HashSet<string> FinalStates { get; set; } = new HashSet<string>();
        public Dictionary<(string, char), string> Transitions { get; set; } = new Dictionary<(string, char), string>();
    }
}