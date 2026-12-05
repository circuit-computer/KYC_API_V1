namespace AuthenticationAndAuthorization.AppModel
{
    public class Individual_Response
    {
        public Results results { get; set; }
    }

    public class Results
    {
        public int matchCount { get; set; }
        public List<Match> matches { get; set; }
    }
    public class Match
        {
            public string qrCode { get; set; }
            public long version { get; set; }
            public string resourceUri { get; set; }
            public string resourceId { get; set; }
            public int score { get; set; }
            public string match { get; set; }
            public string name { get; set; }
            public List<string> countries { get; set; }
            public List<string> datesOfBirth { get; set; }
            public string gender { get; set; }
            public string profileImage { get; set; }
            public List<string> datasets { get; set; }
            public string pepTier { get; set; }
        }

      

      
    
}
