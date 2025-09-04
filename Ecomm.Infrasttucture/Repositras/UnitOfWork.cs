using AutoMapper;
using Ecomm.Core.Interfaces;
using Ecomm.Core.Services;
using Ecomm.Infrasttucture.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecomm.Infrasttucture.Repositras
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;
        private readonly IImageManagementService _imageManagementService;
        private readonly IMapper _mapper;
        public ICategroyRepositray CategroyRepositray { get; }

        public IProductRepositray ProductRepositray { get; }

        public IPhotoRepositray PhotoRepositray { get; }
        public UnitOfWork(ApplicationDbContext context, IImageManagementService imageManagementService, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
            _imageManagementService = imageManagementService;

            CategroyRepositray = new CategroyRepositray(_context);
            ProductRepositray = new ProductRepositray(_context, _mapper, _imageManagementService);
            PhotoRepositray = new PhotoRepositray(_context);
        }
    }
}
