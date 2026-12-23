using System.ComponentModel.DataAnnotations;

namespace TechnoCurveCore.DTOs {
    public record OrderDTO{
        
        //the target is to get all information about delivery from sender id!
        public int deliveryId { get; set; }
        public string basketId { get; set; }

        public ShippingAddressDTO shippingAddress { get; set; }

    }

    public record ShippingAddressDTO {
        [Required]
        public string FirstName { get; set; }
        
        [Required]
        public string LastName { get; set; }
        
        [Required]
        public string City { get; set; }
        
        [Required]
        public string ZipCode { get; set; }

        [Required]
        public string Street { get; set; }
        
        [Required]
        public string State { get; set; }
    }
}
