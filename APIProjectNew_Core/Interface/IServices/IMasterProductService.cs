using System.Data;

namespace APIProjectNew_Core.Interface.IServices
{
    public interface IMasterProductService
    {
        Task<DataTable> GetCategoryList();
        Task<DataTable> GetProductDetailsbyCetgory(int categoryId);

	}
}
