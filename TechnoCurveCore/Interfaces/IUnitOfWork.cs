using TechnoCurveCore.Entities;
using TechnoCurveInfrastructure;

namespace TechnoCurveCore.Interfaces {
    public interface IUnitOfWork {
        public ICategoryRepository CategoryRepository { get; }
        public IProductRepository ProductRepository { get; }
        public IPhotoRepository PhotoRepository { get; }
        public ICustomerBasketRepository CustomerBasket { get; }
        public IAuth Auth { get; }

    }
}
