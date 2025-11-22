
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.IO;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using Application.Core.DTOs;
using Application.Core.DTOs.Sec;
//using Application.Core.Services.LookUps;
using Application.Mapper;
using Core;
using Core.DTOs;
using Core.Entities;
using Core.Other;
using Core.UnitOfWork;
using Microsoft.AspNetCore.Http;
using Microsoft.IdentityModel.Tokens;
using Application.Core.Services;


namespace Application.Services
{
    public class OfferProductsService : BaseService<OfferProducts, OfferProductsDto, OfferProductsDto, OfferProductsDto, OfferProductsDto>, IOfferProductsService
    {

       
        private readonly AppSettings AppSettings;
        private readonly IUnitOfWork UnitOfWork;
        public OfferProductsService(IUnitOfWork unitOfWork, AppSettings appSettings, IHttpContextAccessor _httpContextAccessor) : base(unitOfWork, _httpContextAccessor)
        {
            this.AppSettings = appSettings;
            this.UnitOfWork = unitOfWork;
           
        }
}
}