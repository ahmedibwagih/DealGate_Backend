using System.Collections.Generic;
using System.Threading.Tasks;
using Core.DTOs;


//using Core.Entities;
using Core.Repositories;

using Microsoft.EntityFrameworkCore;

namespace Core.UnitOfWork
{
    public interface IUnitOfWork
    {
        /// <summary>
        /// public readonly DbContext context;
        /// </summary>
        /// <param name="sql"></param>
        /// public string GetPrimaryKeyName<TEntity>()
        public string GetPrimaryKeyName<TEntity>();
        void ExecuteRawSql(string sql);

        //##StartRepo##//
ICustomersRepository Customers { get; }

IDeliveryTimesRepository DeliveryTimes { get; }

IOfferProductsRepository OfferProducts { get; }

IOfferRegionsRepository OfferRegions { get; }

IOffersRepository Offers { get; }

IOrderItemsRepository OrderItems { get; }

IOrdersRepository Orders { get; }

IProductsRepository Products { get; }

IRegionsRepository Regions { get; }
//##EndRepo##//



        Task<int> CompleteAsync();

        void BeginTran();

        void CommitTran();

        void RollbackTran();

        object GetRepositoryByName(string name);
    }
}
