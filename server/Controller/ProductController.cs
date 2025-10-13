using API.Models;
using API.ProjectData;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly DataContext _context;

        public ProductController(DataContext context)
        {
            _context = context;
        }

        [HttpGet]
        [Route("productlist")]
        public async Task<ActionResult> GetProductList()
        {
            try {
                var pl = await _context.product.
                    OrderBy(p=> p.CatId).
                    ThenBy(n=>n.Name).
                    ToListAsync();
                return Ok(pl);
            }
            catch
            {
                throw;
            }
        }
        [HttpGet]
        [Route("productlistbycat")]
        public async Task<ActionResult> GetProductListCat(long id)
        {
            try
            {
                var pl = await _context.product.
                    Where(x=>x.CatId==id).OrderBy(p => p.Name).
                    ToListAsync();
                return Ok(pl);
            }
            catch
            {
                throw;
            }
        }
        [HttpGet]
        [Route("productlistbyId")]
        public async Task<ActionResult> GetProductListId(long id)
        {
            try
            {
                var pl = await _context.product.
                    Where(x => x.Id == id).
                    ToListAsync();
                return Ok(pl);
            }
            catch
            {
                throw;
            }
        }

        [HttpPost]
        [Route("addproduct")]
        [Authorize]
        public async Task<ActionResult> AddProduct(product np)
        {
            try
            {
                if (string.IsNullOrEmpty(np.Name)
                    || np.CatId <= 0
                    || np.Price <= 0
                    || string.IsNullOrEmpty(np.Description))
                {
                    return BadRequest("Please enter complete details");
                }
                var exists = await _context.product
             .AnyAsync(x => x.Name == np.Name && x.CatId == np.CatId);

                if (exists)
                {
                    return BadRequest("Product already exists");
                }
                product newproduct= new product()
                {
                    Name = np.Name,
                    CatId = np.CatId,
                    Description = np.Description,
                    ImageUrl = np.ImageUrl,
                    Price = np.Price
                };

                mcutrack cpnp = new mcutrack()
                {
                    product = newproduct,
                    Createdby = 1,
                    Created = DateTime.Now,
                    Updated = null

                };

                await _context.product.AddAsync(newproduct);
                await _context.mcutrack.AddAsync(cpnp);
                await _context.SaveChangesAsync();

                return Ok(newproduct);

            }

            catch
            {
                throw;
            }
        }
    }
}
