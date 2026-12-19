using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectAutoschool.Entities.Enums
{
    [Flags]
    public enum ExamType
    {
        None = 0,
        Theory = 1,
        Drive = 2
    }
}
