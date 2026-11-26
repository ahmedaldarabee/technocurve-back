namespace TechnoCurveCore.Entities {
    public class Category: BaseEntity<int> {
        public string Name { get; set; }
        public string Description { get; set; }

        //FK exist in many side
        //many products to one category
        public ICollection<Product> Products { get; set; } = new HashSet<Product>();

        //if there are no products that exist , it will return [] because this section as array : [ new HashSet<Product>() ]
        //if we set as: [  public ICollection<Product> Products { get; set; }  ] JUST -> it will return null not [] in result! 

        //we using HashSet data-structure for:
        //1- Implementing Uniqueness [ items can not be duplicated . ]
        //2- Search speed and Fix-up to the data
    }
}
