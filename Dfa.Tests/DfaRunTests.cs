using Xunit;
using Dfa.Core;
using System.Collections.Generic;

namespace Dfa.Tests
{
    public class DfaRunTests
    {
        [Fact]
        public void Test_NumarParDeA()
        {
            var automat = new Core.Dfa
            {
                Alphabet = new HashSet<char> { 'a', 'b' },
                States = new HashSet<string> { "q0", "q1" },
                InitialState = "q0",
                FinalStates = new HashSet<string> { "q0" },
                Transitions = new Dictionary<(string, char), string>
                {
                    { ("q0", 'a'), "q1" },
                    { ("q0", 'b'), "q0" },
                    { ("q1", 'a'), "q0" },
                    { ("q1", 'b'), "q1" }
                }
            };

            Assert.True(new DfaRun(automat, "").RunToEnd());
            Assert.True(new DfaRun(automat, "bb").RunToEnd());
            Assert.True(new DfaRun(automat, "abba").RunToEnd());

            Assert.False(new DfaRun(automat, "a").RunToEnd());
            Assert.False(new DfaRun(automat, "bab").RunToEnd());
        }
    }
}