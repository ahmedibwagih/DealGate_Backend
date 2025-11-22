
using Core.Entities;
using Core.Repositories;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System;
using System.Threading.Tasks;
using System.Linq;
using System.Linq.Dynamic.Core;
using Core.DTOs;
namespace Infrastructure.Repositories
{
    public class OfferRegionsRepository : BaseRepository<OfferRegions>, IOfferRegionsRepository
    {
        public OfferRegionsRepository(DBContext context) : base(context)
        {

        }
    }
}