using DapperFinalProject.DTOs;
using DapperFinalProject.Entities;
using DapperFinalProject.Repositoris;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;

namespace DapperFinalProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ServicesController : ControllerBase
    {
        private readonly IServiceRepository serviceRepository;
        private readonly IReviewsRepository reviewsRepository;

        public ServicesController(IServiceRepository serviceRepository, IReviewsRepository reviewsRepository)
        {
            this.serviceRepository = serviceRepository;
            this.reviewsRepository = reviewsRepository;
        }


        [HttpGet]
        public async Task<IActionResult> Get([Required] int? page, [Required] int? pageSize, string? category, int? minRating, [Required] string sort)
        {
            if (category == "all")
                category = null;
            var res = await serviceRepository.search(page.Value, pageSize.Value, category, minRating, sort);

            return Ok(res);
        }
        [HttpPost]
        public async Task<IActionResult> Post(NewServiceDTO dto)
        {
            var service = new Service()
            {
                Category = dto.Category,
                CreatedAt = DateTime.Now,
                Description = dto.Description,
                RatingAvg = 0,
                RatingCount = 0,
                Title = dto.Title
            };
            var res = await serviceRepository.Add(service);

            return Ok(res);
        }


        [HttpGet("{Id}/reviews")]
        public async Task<IActionResult> PostReview([FromRoute] int Id, [Required][FromQuery] int? page, [Required][FromQuery] int? pageSize)
        {
            var res = await reviewsRepository.getServiceReviws(Id, page.Value, pageSize.Value);

            return Ok(res);
        }

        [HttpPost("{Id}/reviews")]
        public async Task<IActionResult> PostReview([FromRoute] int Id, [Required][FromBody] NewReviewDTO dto)
        {

            var review = new Review()
            {
                Author = dto.author,
                Comment = dto.comment,
                CreatedAt = DateTime.Now,
                Rating = dto.rating,
                ServiceId = Id
            };
            var res = await reviewsRepository.Add(review);

            return Ok(res);
        }


    }
}
