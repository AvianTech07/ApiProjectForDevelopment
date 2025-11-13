using System.Data;

namespace APIProjectNew_Core.Interface.IRepositories
{
    public interface IMasterProductRepository
    {
        Task<DataTable> GetCategoryList();
		Task<DataTable> GetProductDetailsbyCetgory(int categoryId);
	}
}
