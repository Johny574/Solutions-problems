public static class Program
{
    public static void Main(string[] args) {
        List<string> topics = new() {
            "10101",
            "11100",
            "11010",
            "00101",
        };

        acmTeam(topics);

        foreach (var t in acmTeam(topics))
           Console.WriteLine(t);
    }
    
    public static List<int> acmTeam(List<string> topic) {
        int maxtopics = 0;
        int teams = 0;

        for (int i = 0; i < topic.Count; i++) {
            for (int j = i + 1; j < topic.Count; j++) {
                int tc = 0;
                for (int k = 0; k < topic[0].Length; k++) {
                    if (topic[i][k] == '1' || topic[j][k] == '1')
                        tc++;
                }

                if (tc > maxtopics) {
                    maxtopics = tc;
                    teams = 1;
                }
                else if (tc == maxtopics)
                {
                    teams++;
                }
            }
        }

        return new List<int>(){ maxtopics, teams };
    }
}