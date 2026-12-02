using System.Collections.Generic;

namespace Cortis
{
    public class FirebaseDevice
    {
        public string Name { get; set; } = "";

        public Dictionary<string, FirebaseError> Errors { get; set; }
            = new Dictionary<string, FirebaseError>();
    }

    public class FirebaseError
    {
        public string ErrorName { get; set; } = "";

        public string Situation { get; set; } = "";

        public string Solution { get; set; } = "";
    }
}