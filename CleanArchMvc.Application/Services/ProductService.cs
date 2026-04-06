using AutoMapper;
using CleanArchMvc.Application.DTOs;
using CleanArchMvc.Application.Interfaces;
using CleanArchMvc.Application.Products.Commands;
using CleanArchMvc.Application.Products.Queries;
using CleanArchMvc.Domain.Entities;
using CleanArchMvc.Domain.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace CleanArchMvc.Application.Services
{
    public class ProductService : IProductService
    {
        //private IProductRepository _productRepository;
        private readonly IMapper _mapper;
        private readonly IMediator _mediator;
        public ProductService(/*IProductRepository productRepository,*/ IMapper mapper, IMediator mediator) 
        {
            /*_productRepository = productRepository ??
                throw new ArgumentNullException(nameof(productRepository));*/
            _mapper = mapper;
            _mediator = mediator;
        }

        public async Task Add(ProductDTO productDTO)
        {
            //var productsEntity = _mapper.Map<Product>(productDTO);
            //await _productRepository.CreateAsync(productsEntity);

            var productCreateCommand = _mapper.Map<ProductCreateCommand>( productDTO);
            await _mediator.Send(productCreateCommand);
        }

        public async Task DeleteById(int? id)
        {
            /*var productsEntity = _productRepository.GetByIdAsync(id).Result;
            await _productRepository.DeleteAsync(productsEntity);*/

            var productDeleteCommand = new ProductDeleteCommand(id.Value);
            if (productDeleteCommand == null)
            {
                throw new Exception($"Entity could not be loaded.");
            }

            await _mediator.Send(productDeleteCommand);
        }

        public async Task<ProductDTO> GetById(int? id)
        {
            /*var productsEntity = await _productRepository.GetByIdAsync(id);
            return _mapper.Map<ProductDTO>(productsEntity);*/

            var productsQuery = new GetProductByIdQuery(id.Value);

            if (productsQuery == null)
            {
                throw new Exception($"Entidade não pode ser carregada.");
            }

            var result = await _mediator.Send(productsQuery);
            return _mapper.Map<ProductDTO>(result);
        }

        /*public async Task<ProductDTO> GetProductCategory(int? id)
        {
            var productsEntity = await _productRepository.GetProductCategoryAsync(id);
            return _mapper.Map<ProductDTO>(productsEntity);

            var productsQuery = new GetProductByIdQuery(id.Value);

            if (productsQuery == null)
            {
                throw new Exception($"Entidade não pode ser carregada.");
            }

            var result = await _mediator.Send(productsQuery);
            return _mapper.Map<ProductDTO>(result);
        }*/

        public async Task<IEnumerable<ProductDTO>> GetProducts()
        {
            /*var productsEntity = await _productRepository.GetProductsAsync();
            return _mapper.Map<IEnumerable<ProductDTO>>(productsEntity);*/

            var productsQuery = new GetProductsQuery();

            if (productsQuery == null)
            {
                throw new Exception($"Entidade não pode ser carregada.");
            }

            var result = await _mediator.Send(productsQuery);
            return _mapper.Map<IEnumerable<ProductDTO>>(result);
        }

        public async Task Update(ProductDTO productDTO)
        {
            /*var productsEntity = _mapper.Map<Product>(productDTO);
            await _productRepository.UpdateAsync(productsEntity);*/

            var productUpdateCommand = _mapper.Map<ProductUpdateCommand>(productDTO);
            await _mediator.Send(productUpdateCommand);
        }
    }
}
