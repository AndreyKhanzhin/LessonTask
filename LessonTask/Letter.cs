using System;
using System.Collections.Generic;
using System.Text;

namespace LessonTask
{
    internal class Letter
    {
        public string? Sender;
        public string? Subject;
        public bool IsImportant;

        public Letter(string se, string su, bool II)
        {
            Sender = se;
            Subject = su;
            IsImportant = II;
        }
    }
}
