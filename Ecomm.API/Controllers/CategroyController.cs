using AutoMapper;
using Ecomm.API.Helper;
using Ecomm.Core.DTO;
using Ecomm.Core.Entites.Product;
using Ecomm.Core.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace Ecomm.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategroyController : BaseController
    {
        public CategroyController(IUnitOfWork work, IMapper mapper) : base(work, mapper)
        {
        }

        [HttpGet("Get-All")]
        public async Task<IActionResult> GetAllCategroy()
        {
            try
            {
                var data = await _work.CategroyRepositray.GetAllAsync();
                if(data == null)
                    return BadRequest(new ResponsAPI( 400));
                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpGet("GettbyId")]
        public async Task<IActionResult> GetByid(int Id)
        {
            try
            {
                var data = await _work.CategroyRepositray.GetByIdAsync(Id);
                if (data is null)
                    return BadRequest("No Data Found is Id");
                return Ok(data);

            }
            catch (Exception ex )
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPost("Add-Category")]
        public async Task<IActionResult> AddCategory(CategoryDTO categoryDto)
        {
            try
            {
                var category = _mapper.Map<Category>(categoryDto);
                await _work.CategroyRepositray.AddAsync(category);
                return Ok(new {message="Item has been Item"});
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }

        }
        [HttpPut("Update-Category")]
        public async Task<IActionResult> UpdateCategory( UpdateCategoryDTO categoryDto)
        {
            try
            {
              var Category = _mapper.Map<Category>(categoryDto);
                await _work.CategroyRepositray.UpdateAsync(Category);

                return Ok(new { message = "Item has been Updated" });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpDelete("Delete-Category")]
        public async Task<IActionResult> DeleteCategory(int Id)
        {
            try
            {
                await _work.CategroyRepositray.DeleteAsync(Id);
                return Ok(new { message = "Item has been Deleted" });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
