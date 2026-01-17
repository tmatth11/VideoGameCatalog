using Humanizer;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using VideoGameCatalog.Data;
using VideoGameCatalog.DTOs;
using VideoGameCatalog.Models;

namespace VideoGameCatalog.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VideoGamesController : ControllerBase
    {
        private readonly CatalogContext _context;

        public VideoGamesController(CatalogContext context)
        {
            _context = context;
        }

        // GET: api/VideoGames
        [HttpGet]
        public async Task<IResult> GetVideoGames()
            => TypedResults.Ok(await _context.VideoGames.ToListAsync());

        // GET: api/VideoGames/5
        [HttpGet("{id}")]
        public async Task<IResult> GetVideoGame([FromRoute] int id)
            => await _context.VideoGames.FindAsync(id) is VideoGame videoGame ? TypedResults.Ok(videoGame) : TypedResults.NotFound();

        // PUT: api/VideoGames/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IResult> PutVideoGame(int id, VideoGameDTO videoGameDTO)
        {
            var videoGame = await _context.VideoGames.FindAsync(id);
            if (videoGame is null)  return TypedResults.NotFound();

            videoGame.Title = videoGameDTO.Title;
            videoGame.Platform = videoGameDTO.Platform;
            videoGame.Price = videoGameDTO.Price;
            videoGame.Status = videoGameDTO.Status;

            await _context.SaveChangesAsync();

            return TypedResults.NoContent();
        }

        // POST: api/VideoGames
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<IResult> PostVideoGame(VideoGameDTO videoGameDTO)
        {
            var videoGame = new VideoGame
            {
                Title = videoGameDTO.Title,
                Platform = videoGameDTO.Platform,
                Price = videoGameDTO.Price,
                Status = videoGameDTO.Status
            };

            _context.VideoGames.Add(videoGame);
            await _context.SaveChangesAsync();

            return TypedResults.Created($"/api/VideoGames/{videoGame.Id}", videoGame);
        }

        // DELETE: api/VideoGames/5
        [HttpDelete("{id}")]
        public async Task<IResult> DeleteVideoGame(int id)
        {
            if (await _context.VideoGames.FindAsync(id) is VideoGame videoGame)
            {
                _context.VideoGames.Remove(videoGame);
                await _context.SaveChangesAsync();
                return TypedResults.NoContent();
            }

            return TypedResults.NotFound();
        }

        // GET: /api/status/{status}
        [HttpGet("status/{status}")]
        public async Task<IResult> GetStatus(PlayStatus status)
        {
            var videoGames = await _context.VideoGames.Where(i => i.Status == status).ToListAsync();

            return videoGames.Count > 0 ? TypedResults.Ok(videoGames) : TypedResults.NotFound();
        }

        // PATCH: /api/change-status/{id}
        [HttpPatch("change-status/{id}")]
        public async Task<IResult> ChangeStatus(int id, VideoGameStatusDTO videoGameStatusDTO)
        {
            var videoGame = await _context.VideoGames.FindAsync(id);
            if (videoGame is null) return TypedResults.NotFound();

            videoGame.Status = videoGameStatusDTO.Status;
            await _context.SaveChangesAsync();

            return TypedResults.Ok(videoGame);
        }
    }
}
