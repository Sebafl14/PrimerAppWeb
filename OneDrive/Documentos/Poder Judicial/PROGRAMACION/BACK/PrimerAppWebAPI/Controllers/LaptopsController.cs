using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PrimerAppWebAPI.Context;
using PrimerAppWebAPI.Entities;

namespace PrimerAppWebAPI.Controllers
{
    [Route("api/[controller]")]
    public class LaptopsController : ControllerBase
    {
        private readonly AppDbContext context;

        public LaptopsController(AppDbContext context)
        {
            this.context = context;
        }

        [HttpGet]
        public async Task<List<Laptop>> Get()
        {
            return await context.Laptops.ToListAsync();
        }

        [HttpGet("{id:int}", Name = "ObtenerLaptopPorId")]
        public async Task<ActionResult<Laptop>> Get(int id)
        {
            var laptop = await context.Laptops.FirstOrDefaultAsync(lap => lap.Id == id);
            if (laptop is null)
            {
                return NotFound();
            }
            return laptop;
        }
        [HttpPost]
        public async Task<CreatedAtRouteResult> Post([FromBody] Laptop laptop)
        {
            context.Add(laptop);
            await context.SaveChangesAsync();
            return CreatedAtRoute("ObtenerLaptopPorId", new { id = laptop.Id }, laptop);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult> Put(int id, [FromBody] Laptop laptop)
        {
            var existe = await context.Laptops.AnyAsync(lap => lap.Id == id);
            if (!existe)
            {
                return NotFound();
            }
            context.Update(laptop);
            await context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult> Delete(int id)
        {
            var filasBorradas = await context.Laptops.Where(lap => lap.Id == id)
                                                     .ExecuteDeleteAsync();

            if (filasBorradas == 0)
            {
                return NotFound();
            }
            return NoContent();
        }
    }
}
