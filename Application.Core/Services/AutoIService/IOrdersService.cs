
using Application.Core.DTOs;
using Application.Core.DTOs.Sec;
using Core.DTOs;
using Core.Entities;

namespace Application.Core.Services
{
    public interface IOrdersService : IService<Orders, OrdersDto, OrdersDto, OrdersDto, OrdersDto>
    {
    }
}