using Microsoft.AspNetCore.Mvc;
using webApi.Models;

namespace webApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class VideoGameController : ControllerBase
    {
        private static List<VideoGame> videoGames = new List<VideoGame>
        {
            new VideoGame
            {
                Id = 1,
                Title = "Spider-Man 2",
                Genre = "Action",
                ReleaseDate = " 20/10/2023",
                Platform = "Sony Interactive Entertainment"
            },
            new VideoGame
            {
                Id = 2,
                Title = "The Legend of Zelda: Breath of the Wild",
                Genre = "Adventure",
                ReleaseDate = " 03/03/2017",
                Platform = "Nintendo"
            }
        };

        [HttpGet]
        public ActionResult<List<VideoGame>> GetVideoGames()
        {
            return Ok(videoGames);
        }

        [HttpGet("{id}")]
        public ActionResult<VideoGame> GetVideoGameById(int id)
        {
            var videoGame = videoGames.FirstOrDefault(g => g.Id == id);
            if (videoGame == null)
            {
                return NotFound();
            }
            return Ok(videoGame);
        }

        [HttpPost]
        public ActionResult<VideoGame> CreateVideoGame(VideoGame videoGame)
        {
            videoGame.Id = videoGames.Max(g => g.Id) + 1;
            videoGames.Add(videoGame);
            return CreatedAtAction(nameof(GetVideoGameById), new { id = videoGame.Id }, videoGame);
        }

        [HttpPut("{id}")]
        public ActionResult<VideoGame> UpdateVideoGame(int id, VideoGame videoGame)
        {
            var existingGame = videoGames.FirstOrDefault(g => g.Id == id);
            if (existingGame == null)
            {
                return NotFound();
            }
            existingGame.Title = videoGame.Title;
            existingGame.Genre = videoGame.Genre;
            existingGame.ReleaseDate = videoGame.ReleaseDate;
            existingGame.Platform = videoGame.Platform;
            return Ok(existingGame);
        }

        [HttpDelete("{id}")]
        public ActionResult DeleteVideoGame(int id)
        {
            var videoGame = videoGames.FirstOrDefault(g => g.Id == id);
            if (videoGame == null)
            {
                return NotFound();
            }
            videoGames.Remove(videoGame);
            return NoContent();
        }
    }
}