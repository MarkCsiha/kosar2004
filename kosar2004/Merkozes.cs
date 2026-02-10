
    class Merkozes
    {

        public string HazaiCsapat { get; set; }
        public string IdegenCsapat { get; set; }
        public int HazaiPont { get; set; }

        public int IdegenPont { get; set; }
        public string Helyszin { get; set; }
        public DateOnly Idopont { get; set; }

        public override string ToString()
        =>
             $"{HazaiCsapat} - {IdegenCsapat} ({HazaiPont}:{IdegenPont})";

        public Merkozes(string[] splts)
        {
            HazaiCsapat = splts[0];
            IdegenCsapat = splts[1];
            HazaiPont = int.Parse(splts[2]);
            IdegenPont = int.Parse(splts[3]);
            Helyszin = splts[4];
            Idopont = DateOnly.Parse(splts[5]);
        }
    }

