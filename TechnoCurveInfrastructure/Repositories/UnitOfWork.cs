using AutoMapper;
using Microsoft.Extensions.Logging;
using StackExchange.Redis;
using TechnoCurveCore.Entities;
using TechnoCurveCore.Interfaces;
using TechnoCurveCore.Services;
using TechnoCurveInfrastructure.Data;

namespace TechnoCurveInfrastructure.Repositories {
    public class UnitOfWork : IUnitOfWork {

        private readonly AppDbContext _context;
        private readonly IMapper _mapper;
        private readonly IImageManagementService _imageService;
        private readonly IConnectionMultiplexer _redis;

        public ICategoryRepository CategoryRepository { get; }

        public IProductRepository ProductRepository { get; }

        public IPhotoRepository PhotoRepository { get; }

        public ICustomerBasketRepository CustomerBasket { get; }

        public UnitOfWork(AppDbContext context, IMapper mapper, IImageManagementService imageService, IConnectionMultiplexer redis)
        {
            this._redis = redis;
            this._context = context;
            this._mapper = mapper;
            this._imageService = imageService;

            CategoryRepository = new CategoryRepository(_context);
            ProductRepository  = new ProductRepository(_context, _mapper,_imageService );
            PhotoRepository    = new PhotoRepository(_context);
            CustomerBasket = new CustomerBasketRepository(_redis);
        }
    }
}
