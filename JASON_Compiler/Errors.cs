using System.Collections.Generic;

namespace JASON_Compiler
{
    public static class Errors
    {
        public static List<string> Error_List = new List<string>();

        public static void Clear()
        {
            Error_List.Clear();
        }
    }
}