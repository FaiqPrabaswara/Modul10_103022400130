using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Modul10_103022400130.Models;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace Modul10_103022400130.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GameController : ControllerBase
    {
        private static List<Game> gamesList = new List<Game>
 {
 new Game { Id= 1, Nama = "Valorant", Developer = "Riot Games", TahunRilis = 2020, Genre = "FPS",
Rating= 8.5, Platform= ["PC"], Mode= ["Multiplayer"], IsOnline= true, Harga= 0 },

 new Game { Id= 2, Nama= "GTA V", Developer= "Rockstar Games", TahunRilis= 2013, Genre= "Open World",
     Rating= 9.5, Platform= ["PC", "PS4", "PS5", "Xbox"], Mode= ["Singleplayer",
"Multiplayer"], IsOnline= true, Harga= 300000 },

 new Game { Id= 3, Nama= "The Witcher 3", Developer= "CD Projekt Red", TahunRilis= 2015, Genre=
"RPG", Rating= 9.7, Platform= ["PC", "PS4", "PS5", "Xbox", "Switch"], Mode=
["Singleplayer"], IsOnline= false, Harga= 250000 },
 };

        [HttpGet]
        public ActionResult<List<Game>> GetAll()
        {
            return Ok(gamesList);
        }

        [HttpGet(" { id } ")]
        public ActionResult<Game> GetById(int id)
        {
            if (id < 0 || id >= gamesList.Count)
                return NotFound("Index tidak ditemukan");
            return gamesList[id];
        }
        [HttpPost]
        public ActionResult AddGame([FromBody] Game game)
        {
            gamesList.Add(game);
            return Ok("game berhasil ditambahkan");
        }
        [HttpPut]
        public ActionResult UpdateGame (int id, Game game)
        {
            var index = gamesList.FindIndex(g  => g.Id == id);
            if (index == -1)
            {
                return NotFound();
            }
            gamesList[index] = game;
            return Ok("game berhasil ditambahkan");
        }
        [HttpDelete(" { id } ")]
        public ActionResult DeleteFilm(int id)
        {
            var game = gamesList.FirstOrDefault(g  => g.Id == id);
            if (id < 0 || id >= gamesList.Count)
                return NotFound("Index tidak ditemukan");
            gamesList.RemoveAt(id);
            return Ok("Game berhasil dihapus");

        }
    }
}
