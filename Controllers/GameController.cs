using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Modul10_103022400087.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GameController : ControllerBase
    {

        private static List<Game> gameList = new List<Game>
        {
            new Game(1,"Valorant", "Riot Games", 2020, "FPS", 8.5, new string[]{"PC"}, new string[] {"Multiplayer" }, true, 0),
            new Game(2,"GTA V", "Rockstar Games", 2013, "Open World", 9.5, new string[]{"PC", "PS4", "PS5", "XBOX"}, new string[] {"SinglePlayer", "Multiplayer" }, true, 300000),
            new Game(3,"The Witcher 3", "CD Projekt Red", 2015, "RPG", 9.7, new string[]{"PC", "PS4", "PS5", "XBOX", "Switch"}, new string[] {"SinglePlayer"}, false, 250000)

        };
        // GET all
        [HttpGet]
        public ActionResult<List<Game>> GetAll()
        {
            return gameList;
        }

        // GET by id
        [HttpGet("{id}")]
        public ActionResult<Game> GetById(int id)
        {
            if (id < 1 || id >= gameList.Count)
            {
                return NotFound("Game tidak ditemukan");
            }
            return gameList[id-1];
        }

        // POST 
        [HttpPost]
        public ActionResult AddGame([FromBody] Game newGame)
        {
            gameList.Add(newGame);
            return Ok();
        }

        // PUT 
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] Game updateGame)
        {
            gameList[id-1] = updateGame;
        }

        // DELETE 
        [HttpDelete("{id}")]
        public ActionResult DeleteGame(int id)
        {
            if (id < 1 || id >= gameList.Count)
                return NotFound("Game tidak ditemukan");

            gameList.RemoveAt(id-1);
            return Ok("Game berhasil dihapus");
        }
    }
}
