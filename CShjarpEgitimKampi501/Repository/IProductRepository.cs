using CShjarpEgitimKampi501.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CShjarpEgitimKampi501.Repository
{
    public interface IProductRepository
    {
        Task<List<ResultProductDto>> GetResultProductAsync();

        Task CreateProductAsync(CreateProductDto createProductDto);

        Task UpdateProductAsync(UpdateProductDto updateProductDto);

        Task DeleteProductAsync(int id);

        Task GetByProductAsync(int id);

    }
}
