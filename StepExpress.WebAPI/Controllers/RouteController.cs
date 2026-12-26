using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using StepExpress.Application.Services.Interfaces;
using StepExpress.Domain.Models.DTOs.RouteDTOs;
using StepExpress.Domain.Models.Entities;
using System.Security.Claims;

namespace StepExpress.WebAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class RouteController : ControllerBase
    {
        private readonly IRouteService _routeService;
        private readonly IMapper _mapper;
        //private readonly UserManager<ApplicationUser> _userManager;

        public RouteController(IRouteService routeService, IMapper mapper)
        {
            _routeService = routeService;
            _mapper = mapper;
            //_userManager = userManager;
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> GetAllRoutes()
        {
            var routes = await _routeService.GetAllRoutesAsync();
            return Ok(routes);
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> GetRouteById(int id)
        {
            var route = await _routeService.GetRouteByIdAsync(id);
            if (route == null)
            {
                return NotFound();
            }
            return Ok(route);
        }

        [HttpPost]
        public async Task<IActionResult> CreateRoute([FromBody] CreateRouteDTO createRouteDTO)
        {
            await _routeService.CreateRouteAsync(createRouteDTO);
            return Created();
        }



        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateRoute(int id, [FromBody] UpdateRouteDTO updateRouteDTO)
        {
            await _routeService.UpdateRouteAsync(id, updateRouteDTO);
            return NoContent();
        }

        [Authorize(Roles = "SuperAdmin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> CompletedRouteByAdmin(int id)
        {
            await _routeService.CompleteRouteAsync(id);
            return NoContent();
        }



        [Authorize(Roles = "Driver")]
        [HttpPut("{id}")]
        public async Task<IActionResult> CompleteRouteByDriver(int id)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            await _routeService.CompleteRouteByDriverAsync(id, userId);
            return NoContent();
        }



        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRoute(int id)
        {
            await _routeService.DeleteRouteAsync(id);
            return NoContent();
        }




    }
}
