using APIProjectNew_Core.Interface.IServices;
using APIProjectNew_Model.Model;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Data;

namespace APIProjectNew.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class AllProductController : Controller
	{
		private readonly IMasterProductService _masterProductService;
		private readonly IHttpContextAccessor _httpContextAccessor;
		BasicResponse _basicResponse = new BasicResponse();
		private readonly SaveUpdateRequestLog _saveUpdateRequestLog;
		public AllProductController(IMasterProductService masterProductService, SaveUpdateRequestLog saveUpdateRequestLog)
		{
			_masterProductService = masterProductService;
			_saveUpdateRequestLog = saveUpdateRequestLog;
		}
		[HttpGet("GetCategoryList")]
		public async Task<IActionResult> GetCategoryList()
		{
			try
			{
				await _saveUpdateRequestLog.ApiRequestLog("APP-login Request Hit", "", 0);
				DataTable result = await _masterProductService.GetCategoryList();
				if (result != null && result.Rows.Count > 0)
				{
					return Ok(new BasicResponse
					{
						ResponseCode = "200",
						Message = "Category List Fetched Successfully",
						Status = "SUCCESS",
						data = result
					});
				}
				else
				{
					return BadRequest(new BasicResponse
					{
						ResponseCode = "204",
						Message = "No Content",
						Status = "ERR",
						data = "No Category Found"
					});
				}
			}
			catch (Exception ex)
			{
				await _saveUpdateRequestLog.ApiRequestLog("Exception in GetCategory", ex.ToString(), 0);
				return BadRequest(new BasicResponse
				{
					ResponseCode = "501",
					Message = "Exception",
					Status = "Failed",
					data = ex.Message

				});

			}
		}

		[HttpPost("GetProductByCategory")]
		public async Task<IActionResult> GetProductByCategory([FromBody] ProductImage productImage)
		{
			try
			{
				string requestJson = JsonConvert.SerializeObject(productImage);
				await _saveUpdateRequestLog.ApiRequestLog("APP-login Request Hit", requestJson?? "", 0);
				DataTable result = await _masterProductService.GetProductDetailsbyCetgory(productImage.CategoryId);
				if (result != null && result.Rows.Count > 0)
				{
					return Ok(new BasicResponse
					{
						ResponseCode = "200",
						Message = "Product List Fetched Successfully",
						Status = "SUCCESS",
						data = result
					});
				}
				else
				{
					return BadRequest(new BasicResponse
					{
						ResponseCode = "204",
						Message = "No Content",
						Status = "ERR",
						data = "No Product Found"
					});
				}
			}
			catch (Exception ex)
			{
				await _saveUpdateRequestLog.ApiRequestLog("Exception in GetProductByCategory", ex.ToString(), 0);
				return BadRequest(new BasicResponse
				{
					ResponseCode = "501",
					Message = "Exception",
					Status = "Failed",
					data = ex.Message
				});
			}
		}
	}
}
