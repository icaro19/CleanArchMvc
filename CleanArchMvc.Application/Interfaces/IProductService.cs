using CleanArchMvc.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace CleanArchMvc.Application.Interfaces
{
    public interface IProductService
    {
        Task<IEnumerable<ProductDTO>> GetProducts();
        //Task<ProductDTO> GetProductCategory(int? id);
        Task<ProductDTO> GetById(int? id);
        Task Add(ProductDTO productDTO);
        Task Update(ProductDTO productDTO);
        Task DeleteById(int? id);
    }
}
