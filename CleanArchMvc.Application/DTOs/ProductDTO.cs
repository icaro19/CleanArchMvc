using CleanArchMvc.Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using System.Text.Json.Serialization;

namespace CleanArchMvc.Application.DTOs
{
    public class ProductDTO
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Name is Required")]
        [MinLength(3)]
        [MaxLength(50)]
        [DisplayName("Name")]
        public string? Name { get; set; }
        [Required(ErrorMessage = "Description is Required")]
        [MinLength(3)]
        [MaxLength(50)]
        [DisplayName("Description")]
        public string? Description { get; set; }
        [Required(ErrorMessage = "Price is Required")]
        [Column(TypeName = "decimal(18,2)")]
        [DisplayFormat(DataFormatString = "{0:C2}")]
        [DataType(DataType.Currency)]
        [DisplayName("Price")]
        public decimal Price { get; set; }
        [Required(ErrorMessage = "Stock is Required")]
        [Range(1, 9999)]
        [DisplayName("Stock")]
        public int Stock { get; set; }
        public string? Image { get; set; }
        public int CategoryId { get; set; }
        [DisplayName("Categories")]

        [JsonIgnore]
        public Category? Category { get; set; }
    }
}
