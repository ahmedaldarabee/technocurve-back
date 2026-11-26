using System.ComponentModel.DataAnnotations.Schema;

namespace TechnoCurveCore.Entities {
    public class Photo: BaseEntity<int> {

        public string ImgName { get; set; }
        public int productId { get; set; }

        [ForeignKey(nameof(productId))]
        public virtual Product Product { get; set; }
    }
}
