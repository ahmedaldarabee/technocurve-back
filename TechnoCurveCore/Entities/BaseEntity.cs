using System.ComponentModel.DataAnnotations;

namespace TechnoCurveCore.Entities {
    
    public class BaseEntity<T> {
        //common between attributes
        public T Id { get; set; }
    }
}
