using AutoMapper;
using Microsoft.AspNetCore.Identity;
using StackExchange.Redis;
using TechnoCurveCore.Entities;
using TechnoCurveCore.Interfaces;
using TechnoCurveCore.Services;
using TechnoCurveInfrastructure.Data;
using TechnoCurveInfrastructure.Repositories.Services;

namespace TechnoCurveInfrastructure.Repositories {
    public class UnitOfWork : IUnitOfWork {

        private readonly AppDbContext _context;
        private readonly IMapper _mapper;
        private readonly IImageManagementService _imageService;
        private readonly IConnectionMultiplexer _redis;
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly IEmailService _emailService;
        private readonly IGenerateToken _token;



        //Entities part:
        public ICategoryRepository CategoryRepository { get; }

        public IProductRepository ProductRepository { get; }

        public IPhotoRepository PhotoRepository { get; }

        public ICustomerBasketRepository CustomerBasket { get; }

        public IAuth Auth {get;}

        public UnitOfWork(
            AppDbContext context,
            IMapper mapper,
            IImageManagementService imageService,
            IConnectionMultiplexer redis,
            UserManager<AppUser> userManager,
            SignInManager<AppUser> signInManager,
            IEmailService emailService,
            IGenerateToken token
            )
        {

            this._redis = redis;
            this._context = context;
            this._mapper = mapper;
            this._imageService = imageService;
            this._userManager = userManager;
            this._signInManager = signInManager;
            this._emailService = emailService;
            this._token = token;

            CategoryRepository = new CategoryRepository(_context);
            ProductRepository = new ProductRepository(_context, _mapper, _imageService);
            PhotoRepository = new PhotoRepository(_context);
            CustomerBasket = new CustomerBasketRepository(_redis);
            Auth = new AuthRepository(_userManager, _emailService, _signInManager,_token,_context);
        }
    }
}
