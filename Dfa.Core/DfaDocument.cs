using System.Collections.Generic;

namespace Dfa.Core
{
    public class StateVisual
    {
        public string Name { get; set; } = "";
        public double X { get; set; }
        public double Y { get; set; }
    }

    public class TransitionData
    {
        public string From { get; set; } = "";
        public char Symbol { get; set; }
        public string To { get; set; } = "";
    }

    public class DfaDocument
    {
        public List<StateVisual> States { get; set; } = new List<StateVisual>();
        public string InitialState { get; set; } = "";
        public List<string> FinalStates { get; set; } = new List<string>();
        public List<TransitionData> Transitions { get; set; } = new List<TransitionData>();
    }
}