namespace Modul10_103022400087
{
    public class Game
    {
        public int id {  get; set; }
        public string name { get; set; }   
        public string Developer { get; set; }
        public int TahunRilis { get; set; }
        public string Genre {  get; set; }
        public double Rating {  get; set; }
        public string[] Platform {  get; set; }
        public string[] Mode { get; set; }
        public Boolean isOnline {  get; set; }
        public int harga {  get; set; }

        public Game()
        {

        }

        public Game(int id, string name, string developer, int tahunRilis, string genre, double rating, string[] platform, string[] mode, bool isOnline, int harga)
        {
            this.id = id;
            this.name = name;
            Developer = developer;
            TahunRilis = tahunRilis;
            Genre = genre;
            Rating = rating;
            Platform = platform;
            Mode = mode;
            this.isOnline = isOnline;
            this.harga = harga;
        }
    }
}
