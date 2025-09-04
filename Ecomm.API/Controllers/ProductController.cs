using AutoMapper;
using Ecomm.API.Helper;
using Ecomm.Core.DTO;
using Ecomm.Core.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Ecomm.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : BaseController
    {
        public ProductController(IUnitOfWork work, IMapper mapper) : base(work, mapper)
        {
        }
        [HttpGet("Get-all")]
         public async Task<IActionResult> Get()
        {
            try
            {
                var products = await _work.ProductRepositray.
               GetAllAsync(x => x.Category, x => x.Photos);
                var result = _mapper.Map<List<ProductDTO>>(products);
                if (products is null)
                {
                    return BadRequest(new ResponsAPI(400));
                }
                return Ok(result);

            }
            catch (Exception)
            {

                return BadRequest(new ResponsAPI(400));
            }
        }
        [HttpGet("Get-byId")]
        public async Task<IActionResult>Get(int Id)
        {
            try
            {
                var product = await _work.ProductRepositray.GetByIdAsync(Id,x=>x.Category,X=>X.Photos);
                    if(product is null)
                {
                    return BadRequest(new ResponsAPI(400));
                }
                    var reslt = _mapper.Map<ProductDTO>(product);
               return Ok(reslt);
            }
            catch (Exception)
            {

                return BadRequest(new ResponsAPI(400));
            }
        }
        [HttpPost("Add-product")]
        public async Task <IActionResult> add(AddProductDTO productDTO)
        {
            try
            {
                await _work.ProductRepositray.AddAsync(productDTO);
                return Ok(new ResponsAPI(200));
            }
            catch (Exception ex)
            {

                return BadRequest ( new ResponsAPI(400,ex.Message));
            }
        }
        [HttpPut("Update-product")]
        public async Task<IActionResult> update(UpdateProductDTO updateProductDTO)
        {
            try
            {
                 await _work.ProductRepositray.UpdateAsync(updateProductDTO);
                return Ok(new ResponsAPI(200));
            }
            catch (Exception ex)
            {
                return BadRequest(new ResponsAPI(400, ex.Message));
            }
        }
    }
}
