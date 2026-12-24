using StepExpress.Domain.Models.Entities;
using StepExpress.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using StepExpress.Domain.Interfaces;
namespace StepExpress.Infrastructure.Repositories
{
    public class RouteRepository : IRouteRepository
    {

        private readonly StepExpressDbContext _context;

        public RouteRepository(StepExpressDbContext context)
        {
            _context = context;
        }


        public async Task<ICollection<Route>> GetAllRoutesAsync()
        {
            return await _context.Routes
                         .Include(x => x.Driver)
                         .Include(x => x.Truck)
                         .ToListAsync();
        }


        public async Task<Route> GetRouteByIdAsync(int id)
        {
            return await _context.Routes
                         .Include(x => x.Driver)
                         .Include(x => x.Truck)
                         .FirstOrDefaultAsync(x => x.Id == id);
        }



        public async Task CreateRouteAsync(Route route)
        {
            await _context.Routes.AddAsync(route);
        }


        public void UpdateRoute(Route route)
        {
            _context.Routes.Update(route);
        }


        public void DeleteRoute(Route route)
        {
            route.Complated = false;
            _context.Routes.Update(route);
        }




        public void CompleteRoute(Route route)
        {
            
            _context.Routes.Update(route);
        }



    }
}
