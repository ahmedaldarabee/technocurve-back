using System.ComponentModel.DataAnnotations.Schema;

namespace TechnoCurveCore.Entities {
    public class Product : BaseEntity<int>{
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal NewPrice { get; set; }
        public decimal OldPrice { get; set; }


        public int CategoryId { get; set; }

        // Navigation Property (Single Category per product)

        //The basic idea of ​​a Navigation Property is to enable navigation and access between related entities in the code(such as accessing class properties through a product, or accessing products through a class) without having to manually write a JOIN each time.

        [ForeignKey(nameof(CategoryId))]
        public virtual Category Category { get; set; }

        public virtual List<Photo> Photos { get; set; }
    }
}
