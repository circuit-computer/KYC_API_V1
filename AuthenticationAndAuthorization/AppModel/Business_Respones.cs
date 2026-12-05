namespace AuthenticationAndAuthorization.AppModel
{
 
    public class Business_Respones
    {
        public Result results { get; set; }
    }
    public class Matches
    {
        public string qrCode { get; set; }
        public long version { get; set; }
        public string resourceUri { get; set; }
        public string resourceId { get; set; }
        public int score { get; set; }
        public string match { get; set; }
        public string name { get; set; }
        public List<string> countries { get; set; }
        public List<string> datasets { get; set; }
    }

    public class Result
    {
        public int matchCount { get; set; }
        public List<Match> matches { get; set; }
    }

  

}
