using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using Application.Core.DTOs;
using Application.Core.DTOs.Sec;
using AutoMapper;
using Core.DTOs;
using Core.Entities;
using Core.Other;
using Core.UnitOfWork;
using Infrastructure.Repositories;
using Infrastructure.UnitOfWork;
using MailKit.Net.Imap;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Identity.Client;
using NetTopologySuite;
using NetTopologySuite.Geometries;

namespace Application.Mapper
{
    public class MappingProfile : Profile
    {

        string getActionName(int id)
        {
            if (id == 0) return "مرفوض";
            else if (id == 1) return "موافقه";
            else if (id == 2) return "ملاحظه";
            else if (id == -1) return "تراجع";
            else return "";
        }


        public Point GetPoint(string longitude, string latitude)
        {
            var goemetryFactory = NtsGeometryServices.Instance.CreateGeometryFactory(srid: 4326);

            Point Location = null;
            try
            {
                Location = goemetryFactory.CreatePoint(new Coordinate(double.Parse(longitude), double.Parse(latitude)));
            }
            catch (System.Exception) { }
            return Location;
        }

        int getint(string d)
        {
            try
            {
                return int.Parse(d);
            }
            catch { }

            return 0;

        }

        decimal getdecimal(string d)
        {
            try
            {
                return decimal.Parse(d);
            }
            catch { }

            return 0;

        }






        public MappingProfile()
        {

            //CreateMap<WfUsers, SecUserDto>()
            //.ForMember(m => m.Id, op => op.MapFrom(mp => mp.UserId))
            //.ForMember(m => m.UserCode, op => op.MapFrom(mp => ExchangeEncrypt.Decryp(mp.UserCode)))
            //.ForMember(m => m.LoginName, op => op.MapFrom(mp => ExchangeEncrypt.Decryp(mp.LoginName)))
            //.ForMember(m => m.Password, op => op.MapFrom(mp => ExchangeEncrypt.Decryp(mp.Password)))
            //.ForMember(m => m.UserNameAr, op => op.MapFrom(mp => ExchangeEncrypt.Decryp(mp.UserNameAr)))
            //.ForMember(m => m.UserNameEn, op => op.MapFrom(mp => ExchangeEncrypt.Decryp(mp.UserNameEn)))
            //;

            //CreateMap<SecUserDto, WfUsers>()
            //.ForMember(m => m.UserCode, op => op.MapFrom(mp => ExchangeEncrypt.Encryp(mp.UserCode)))
            //.ForMember(m => m.LoginName, op => op.MapFrom(mp => ExchangeEncrypt.Encryp(mp.LoginName)))
            //.ForMember(m => m.Password, op => op.MapFrom(mp => ExchangeEncrypt.Encryp(mp.Password)))
            //.ForMember(m => m.UserNameAr, op => op.MapFrom(mp => ExchangeEncrypt.Encryp(mp.UserNameAr)))
            //.ForMember(m => m.UserNameEn, op => op.MapFrom(mp => ExchangeEncrypt.Encryp(mp.UserNameEn)))
            //;

            //CreateMap<WfUsers, SecUserCreateDto>()
            //.ForMember(m => m.Id, op => op.MapFrom(mp => mp.UserId))
            //.ForMember(m => m.UserCode, op => op.MapFrom(mp => ExchangeEncrypt.Decryp(mp.UserCode)))
            //.ForMember(m => m.LoginName, op => op.MapFrom(mp => ExchangeEncrypt.Decryp(mp.LoginName)))
            //.ForMember(m => m.Password, op => op.MapFrom(mp => ExchangeEncrypt.Decryp(mp.Password)))
            //.ForMember(m => m.UserNameAr, op => op.MapFrom(mp => ExchangeEncrypt.Decryp(mp.UserNameAr)))
            //.ForMember(m => m.UserNameEn, op => op.MapFrom(mp => ExchangeEncrypt.Decryp(mp.UserNameEn)))
            //;

            //CreateMap<SecUserCreateDto, WfUsers>()
            //.ForMember(m => m.UserCode, op => op.MapFrom(mp => ExchangeEncrypt.Encryp(mp.UserCode)))
            //.ForMember(m => m.LoginName, op => op.MapFrom(mp => ExchangeEncrypt.Encryp(mp.LoginName)))
            //.ForMember(m => m.Password, op => op.MapFrom(mp => ExchangeEncrypt.Encryp(mp.Password)))
            //.ForMember(m => m.UserNameAr, op => op.MapFrom(mp => ExchangeEncrypt.Encryp(mp.UserNameAr)))
            //.ForMember(m => m.UserNameEn, op => op.MapFrom(mp => ExchangeEncrypt.Encryp(mp.UserNameEn)))
            //;


            //##StartMapping##//
CreateMap<CustomersDto,  Customers >();

CreateMap<DeliveryTimesDto,  DeliveryTimes >();

CreateMap<OfferProductsDto,  OfferProducts >();

CreateMap<OfferRegionsDto,  OfferRegions >();

CreateMap<OffersDto,  Offers >();

CreateMap<OrderItemsDto,  OrderItems >();

CreateMap<OrdersDto,  Orders >();

CreateMap<ProductsDto,  Products >();

CreateMap<RegionsDto,  Regions >();
//##EndMapping##//




        }
    }
}
