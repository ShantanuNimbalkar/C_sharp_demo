using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Acellere.Corona.CSharp.Testing.Tests.TestSources
{
    public class CommentKeywordNoteRuleTest
    {
        // EMB-ISSUE: CommentKeywordNoteRule
        // NOTE: This is a flagged comment and should trigger the rule.
        public void PositiveCase()
        {
            // NOTE: Please address this comment.
        }

        // EMB-ISSUE: CommentKeywordNoteRule/no-detect
        // This comment does not contain the keyword.
        public void NegativeCase()
        {
            // This is a regular comment.
        }
    }
}
