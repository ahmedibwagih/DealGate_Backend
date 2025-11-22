using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;



using Azure.Core;
using Core.DTOs;
//using Core.Entities;
using Core.Other;
using Core.Repositories;
using Core.UnitOfWork;
using Infrastructure.Data;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace Infrastructure.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        public void ExecuteRawSql(string sql)
        {
            context.Database.ExecuteSqlRaw(sql);
        }
        private readonly DBContext context;

        //##StartRepo##//
public ICustomersRepository Customers { get; }

public IDeliveryTimesRepository DeliveryTimes { get; }

public IOfferProductsRepository OfferProducts { get; }

public IOfferRegionsRepository OfferRegions { get; }

public IOffersRepository Offers { get; }

public IOrderItemsRepository OrderItems { get; }

public IOrdersRepository Orders { get; }

public IProductsRepository Products { get; }

public IRegionsRepository Regions { get; }
//##EndRepo##//


        public UnitOfWork(DBContext context
            //##StartParams##//
, ICustomersRepository  customers 

, IDeliveryTimesRepository  deliveryTimes 

, IOfferProductsRepository  offerProducts 

, IOfferRegionsRepository  offerRegions 

, IOffersRepository  offers 

, IOrderItemsRepository  orderItems 

, IOrdersRepository  orders 

, IProductsRepository  products 

, IRegionsRepository  regions 
//##EndParams##//
            )
        {
            this.context = context;
            //##StartAssingn##//
 Customers =   customers ;

 DeliveryTimes =   deliveryTimes ;

 OfferProducts =   offerProducts ;

 OfferRegions =   offerRegions ;

 Offers =   offers ;

 OrderItems =   orderItems ;

 Orders =   orders ;

 Products =   products ;

 Regions =   regions ;
//##EndAssingn##//

        }




        public async Task<int> CompleteAsync()
        {
            try
            {
                return await context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                RollbackTran();
                if(ex.InnerException != null)
                    throw new ExchangeException("خطا في حفظ البيانات");
                else
                    throw new ExchangeException("خطا في حفظ البيانات");
            }

        }

        public object GetRepositoryByName(string name)
        {
            var type = GetType();
            var info = type.GetProperty(name);
            if (info == null)
                throw new Exception(AppMessages.InternalError +  name + "." + type.FullName);

            return info.GetValue(this, null);
        }

        public async void BeginTran()
        {
            try
            {
                await context.Database.BeginTransactionAsync();
            }
            catch (Exception ex) 
            { 
            
            }
        }

        public async void CommitTran()
        {
            await context.Database.CommitTransactionAsync();
        }

        public async void RollbackTran()
        {
            var transaction = context.Database.CurrentTransaction;
            if (transaction != null)
                await context.Database.RollbackTransactionAsync();
        }





        public string GetPrimaryKeyName<TEntity>()
        {
          
            var entityType = context.Model.FindEntityType(typeof(TEntity));
            var primaryKey = entityType?.FindPrimaryKey();

            return primaryKey?.Properties.FirstOrDefault()?.Name;
        }

    }
}



//ng build --base-href /SecurityPermitsSite/
//Scaffold-DbContext "Data Source=HOITL-22837\SQLEXPRESS;Initial Catalog=SecurityPermits;User ID=ahmed;Password=123456;TrustServerCertificate=true;" Microsoft.EntityFrameworkCore.SqlServer -OutputDir Models
//Scaffold-DbContext "Data Source=150-237-205-92\SQL2022;Initial Catalog=iExchange_AlnatheerNew;User ID=ahmed;Password=123456;TrustServerCertificate=true;" Microsoft.EntityFrameworkCore.SqlServer -OutputDir Models


//nswag openapi2tsclient /input:https://localhost:7073/swagger/v1/swagger.json /output:src/app/services/SBapi.service.ts

//"Accept": "text/plain","Authorization": "Bearer " + localStorage.getItem('token')

//ng build --base-href /SecurityPermitsSite/
//21857

//_configuration["PhysicalUlrPath"]


//1 - SendDeliveryNotify in payment with confirm order
//2-all in transaction
//3- move ConfirmPendingOrder from payorder 

//add-migration edditt -context dbcontext
//Update-Database -context dbcontext

//{
//  "userName": "admin@admin.com",
//  "password": "Default@123"
//}

//npm install nswag -g

// nswag openapi2tsclient /input:https://localhost:7080/swagger/v1/swagger.json /output:src/app/services/api.service.ts

/*
 ملاحظات
العمله داخل المورد بيتكون بالكود curr code
في الفواتير عادي curr id

 */

//manually id
//ExLocallyWanted
//IsilList
//Suppliers

//ExWholeInvoice
//ExBranchTransfer
//ExInternalTransfer
//ExInvoice

//ExInvoiceDetails
//ExWholeInvoiceDetails

//--jv--from accountant
//--ind - invoice
//--whl - wholeinvoice method = 1 - i will use for all wholeinvoice
//--brw - wholeinvoice method <>1 bank -- not used
//currencybvr لا تسمع الا من خلال الفواتير
//الرصيد الاجمالي للفرع =currencybvr
//ارصده لدي الصرافين منفصله داخل internaltrans
//ارصده الصندوق =الرصيد الاجمالي - ارصده الصرافين
//
//
//--


//USE [iExchange_AlnatheerNew]
//GO
///****** Object:  StoredProcedure [dbo].[Exchange_Central_statment]    Script Date: 19/07/2025 11:49:57 م ******/
//SET ANSI_NULLS ON
//GO
//SET QUOTED_IDENTIFIER ON
//GO
//--drop table #r
//--drop table #allAccountId1
//--drop table #allAccountId
//ALTER Proc [dbo].[Exchange_Central_statment] 
//--declare
//@branchId as int =1,
//@Date as datetime ='2026-01-01 23:59:59',
//@AccountLevel as int =4,
//@onlythislevel int =1
//as


//--select 
//--case when A_Accounts.AccountID ='' then 1
//--when A_Accounts.AccountID ='' then 2
//--when A_Accounts.AccountID ='' then 3
//--when A_Accounts.AccountID ='' then 4
//--when A_Accounts.AccountID ='' then 5
//--when A_Accounts.AccountID ='' then 6
//--when A_Accounts.AccountID ='' then 7
//--when A_Accounts.AccountID ='' then 8
//--when A_Accounts.AccountID ='' then 9
//--when A_Accounts.AccountID ='' then 10
//--when A_Accounts.AccountID ='' then 11
//--when A_Accounts.AccountID ='' then 12
//--when A_Accounts.AccountID ='' then 13
//--A_Accounts.AccountID,isnull(ParentID,0)ParentID,AccountName,
//-- dbo.[Exchange_GetBalance](A_Accounts.AccountID,@Date,@branchId)  [Value], 
//-- 0   [Value1], 
//-- 0   [Value2], 
//-- 0   [Value3], 
//--  [Value4] 
//--into #r from A_Accounts  inner join #allAccountId dd on dd.AccountID = A_Accounts.AccountID
//----where A_Accounts.AccountID 
//----in 
//----(,,,,,,,,,,)

//set @onlythislevel = 0
//if @AccountLevel = null
//begin
//set @AccountLevel=2
//end

//select AccountID 
//,case when AccountID in(select aa.AccountID from A_Accounts aa where aa.ParentID is null) then 1
//when AccountID in (select tree.AccountID from A_Accounts tree where ParentID in(select aa.AccountID from A_Accounts aa where aa.ParentID is null)  )  then 2
//when AccountID in (select tree.AccountID from A_Accounts tree where tree.ParentID in (select tree2.AccountID from A_Accounts tree2 where tree2.ParentID in(select aa.AccountID from A_Accounts aa where aa.ParentID is null)  )  ) then 3
//when AccountID in (select tree.AccountID from A_Accounts tree where tree.ParentID in (select tree2.AccountID from A_Accounts tree2 where tree2.ParentID in (select tree3.AccountID from A_Accounts tree3 where tree3.ParentID  in(select aa.AccountID from A_Accounts aa where aa.ParentID is null)  )  )  ) then 4
//when AccountID in (select tree.AccountID from A_Accounts tree where tree.ParentID in (select tree2.AccountID from A_Accounts tree2 where tree2.ParentID in (select tree3.AccountID from A_Accounts tree3 where tree3.ParentID in (select tree4.AccountID from A_Accounts tree4 where tree4.ParentID in(select aa.AccountID from A_Accounts aa where aa.ParentID is null)  )  )  )  ) then 5
//end as level
//into #allAccountId1 from A_Accounts  where left( convert(nvarchar(50),AccountID),1) ='1' or left( convert(nvarchar(50),AccountID),1)  ='2'

//select * into #allAccountId from #allAccountId1
//where 1 = 2

//if (@onlythislevel = 0)
//begin
//insert into #allAccountId
//select *  from #allAccountId1
//--where level <= @AccountLevel 
//end
//else
//begin
//insert into #allAccountId
//select * from #allAccountId1
//--where level = @AccountLevel 
//end

//select  A_Accounts.AccountID,isnull(ParentID,0)ParentID, case when level = 1 then 'اجماليات '  when level =2 then 'مجموع ' else '' end+ AccountName as AccountName,
//-- dbo.[Exchange_GetBalance](A_Accounts.AccountID,@Date,@branchId) 
// --case when level in (1,2) then 0 else dbo.[Exchange_GetBalance](A_Accounts.AccountID,@Date,@branchId)  end [Value],
// --case when level not in (1,2) then 0 else dbo.[Exchange_GetBalance](A_Accounts.AccountID,@Date,@branchId) end [Value1], 
// --0   [Value2], 
// --0   [Value3], 
// dbo.[Exchange_GetBalance](A_Accounts.AccountID,@Date,@branchId)   [Value], 
//case when level =1 then dbo.[Exchange_GetBalance](A_Accounts.AccountID,@Date,@branchId) else 0  end [Value1], 
//case when level =2 then dbo.[Exchange_GetBalance](A_Accounts.AccountID,@Date,@branchId) else 0  end [Value2], 
//case when level >=3 then dbo.[Exchange_GetBalance](A_Accounts.AccountID,@Date,@branchId) else 0  end [Value3], 
//case when level = 2 then 1.0 when level =1 then 2.0 else 0 end  [Value4] 
//,level
//, case when level  =1 then RIGHT(REPLICATE('9', 6) + CAST(A_Accounts.AccountID AS VARCHAR(6)), 6) +'999999' +'999999'
//when level  =2 then RIGHT(REPLICATE('9', 6) + CAST(isnull(A_Accounts.parentid,'9') AS VARCHAR(6)), 6) + RIGHT(REPLICATE('9', 6) + CAST(A_Accounts.AccountID AS VARCHAR(6)), 6) + '999999'
//when level  >=3 then 
// RIGHT(REPLICATE('9', 6) + CAST(isnull((select max(aaa.parentid) from A_Accounts aaa where aaa.AccountID =A_Accounts.parentid ),'9') AS VARCHAR(6)), 6)
//+ RIGHT(REPLICATE('9', 6) + CAST(isnull(A_Accounts.parentid,'9') AS VARCHAR(6)), 6) +
//RIGHT(REPLICATE('9', 6) + CAST(A_Accounts.AccountID AS VARCHAR(6)), 6) 
//end
//forsort
//into #r from A_Accounts  inner join #allAccountId dd on dd.AccountID = A_Accounts.AccountID
//where level <=3

//insert into #r
//select AccountID	,'' ParentID	, replace (AccountName, 'اجماليات ','') AccountName,0	Value	, -1 Value1	,0 Value2,0	Value3	,0 Value4,level ,
//RIGHT(REPLICATE('9', 6) + CAST(AccountID AS VARCHAR(6)), 6) +'000000' +'000000' forsort from #r
//where level =1 


//insert into #r
//select AccountID	,'' ParentID	, replace (AccountName, 'مجموع ','') AccountName,0	Value	, -1 Value1	,0 Value2,0	Value3	,0 Value4,level ,
//RIGHT(REPLICATE('9', 6) + CAST(isnull(parentid,'9') AS VARCHAR(6)), 6) + RIGHT(REPLICATE('9', 6) + CAST(AccountID AS VARCHAR(6)), 6) + '000000' 
//from #r
//where level =2

//select AccountID	,ParentID	,AccountName,	Value	,Value1	,Value2,	Value3	,Value4  from #r where value <> 0  or value1 = -1--or value1 <> 0 or value2 <> 0 or value3 <> 0 or value4 <> 0  or level in (1,2)
//order by forsort  --left(convert(nvarchar(50),accountid),100), 


//--convert(nvarchar(50),accountid),parentid 


//USE [iExchange_AlnatheerNew]
//GO
///****** Object:  StoredProcedure [dbo].[Exchange_Central_statment]    Script Date: 19/07/2025 11:49:57 م ******/
//SET ANSI_NULLS ON
//GO
//SET QUOTED_IDENTIFIER ON
//GO
//--drop table #r
//--drop table #allAccountId1
//--drop table #allAccountId
//ALTER Proc [dbo].[Exchange_Central_statment] 
//--declare
//@branchId as int =1,
//@Date as datetime ='2026-01-01 23:59:59',
//@AccountLevel as int =4,
//@onlythislevel int =1
//as


//--select 
//--case when A_Accounts.AccountID ='' then 1
//--when A_Accounts.AccountID ='' then 2
//--when A_Accounts.AccountID ='' then 3
//--when A_Accounts.AccountID ='' then 4
//--when A_Accounts.AccountID ='' then 5
//--when A_Accounts.AccountID ='' then 6
//--when A_Accounts.AccountID ='' then 7
//--when A_Accounts.AccountID ='' then 8
//--when A_Accounts.AccountID ='' then 9
//--when A_Accounts.AccountID ='' then 10
//--when A_Accounts.AccountID ='' then 11
//--when A_Accounts.AccountID ='' then 12
//--when A_Accounts.AccountID ='' then 13
//--A_Accounts.AccountID,isnull(ParentID,0)ParentID,AccountName,
//-- dbo.[Exchange_GetBalance](A_Accounts.AccountID,@Date,@branchId)  [Value], 
//-- 0   [Value1], 
//-- 0   [Value2], 
//-- 0   [Value3], 
//--  [Value4] 
//--into #r from A_Accounts  inner join #allAccountId dd on dd.AccountID = A_Accounts.AccountID
//----where A_Accounts.AccountID 
//----in 
//----(,,,,,,,,,,)

//set @onlythislevel = 0
//if @AccountLevel = null
//begin
//set @AccountLevel=2
//end

//select AccountID 
//,case when AccountID in(select aa.AccountID from A_Accounts aa where aa.ParentID is null) then 1
//when AccountID in (select tree.AccountID from A_Accounts tree where ParentID in(select aa.AccountID from A_Accounts aa where aa.ParentID is null)  )  then 2
//when AccountID in (select tree.AccountID from A_Accounts tree where tree.ParentID in (select tree2.AccountID from A_Accounts tree2 where tree2.ParentID in(select aa.AccountID from A_Accounts aa where aa.ParentID is null)  )  ) then 3
//when AccountID in (select tree.AccountID from A_Accounts tree where tree.ParentID in (select tree2.AccountID from A_Accounts tree2 where tree2.ParentID in (select tree3.AccountID from A_Accounts tree3 where tree3.ParentID  in(select aa.AccountID from A_Accounts aa where aa.ParentID is null)  )  )  ) then 4
//when AccountID in (select tree.AccountID from A_Accounts tree where tree.ParentID in (select tree2.AccountID from A_Accounts tree2 where tree2.ParentID in (select tree3.AccountID from A_Accounts tree3 where tree3.ParentID in (select tree4.AccountID from A_Accounts tree4 where tree4.ParentID in(select aa.AccountID from A_Accounts aa where aa.ParentID is null)  )  )  )  ) then 5
//end as level
//into #allAccountId1 from A_Accounts  where left( convert(nvarchar(50),AccountID),1) ='1' or left( convert(nvarchar(50),AccountID),1)  ='2'

//select * into #allAccountId from #allAccountId1
//where 1 = 2

//if (@onlythislevel = 0)
//begin
//insert into #allAccountId
//select *  from #allAccountId1
//--where level <= @AccountLevel 
//end
//else
//begin
//insert into #allAccountId
//select * from #allAccountId1
//--where level = @AccountLevel 
//end

//select  A_Accounts.AccountID,isnull(ParentID,0)ParentID, case when level = 1 then 'اجماليات '  when level =2 then 'مجموع ' else '' end+ AccountName as AccountName,
//-- dbo.[Exchange_GetBalance](A_Accounts.AccountID,@Date,@branchId) 
// --case when level in (1,2) then 0 else dbo.[Exchange_GetBalance](A_Accounts.AccountID,@Date,@branchId)  end [Value],
// --case when level not in (1,2) then 0 else dbo.[Exchange_GetBalance](A_Accounts.AccountID,@Date,@branchId) end [Value1], 
// --0   [Value2], 
// --0   [Value3], 
// dbo.[Exchange_GetBalance](A_Accounts.AccountID,@Date,@branchId)   [Value], 
//case when level =1 then dbo.[Exchange_GetBalance](A_Accounts.AccountID,@Date,@branchId) else 0  end [Value1], 
//case when level =2 then dbo.[Exchange_GetBalance](A_Accounts.AccountID,@Date,@branchId) else 0  end [Value2], 
//case when level >=3 then dbo.[Exchange_GetBalance](A_Accounts.AccountID,@Date,@branchId) else 0  end [Value3], 
//case when level = 2 then 1.0 when level =1 then 2.0 else 0 end  [Value4] 
//,level
//, case when level  =1 then RIGHT(REPLICATE('9', 6) + CAST(A_Accounts.AccountID AS VARCHAR(6)), 6) +'999999' +'999999'
//when level  =2 then RIGHT(REPLICATE('9', 6) + CAST(isnull(A_Accounts.parentid,'9') AS VARCHAR(6)), 6) + RIGHT(REPLICATE('9', 6) + CAST(A_Accounts.AccountID AS VARCHAR(6)), 6) + '999999'
//when level  >=3 then 
// RIGHT(REPLICATE('9', 6) + CAST(isnull((select max(aaa.parentid) from A_Accounts aaa where aaa.AccountID =A_Accounts.parentid ),'9') AS VARCHAR(6)), 6)
//+ RIGHT(REPLICATE('9', 6) + CAST(isnull(A_Accounts.parentid,'9') AS VARCHAR(6)), 6) +
//RIGHT(REPLICATE('9', 6) + CAST(A_Accounts.AccountID AS VARCHAR(6)), 6) 
//end
//forsort
//into #r from A_Accounts  inner join #allAccountId dd on dd.AccountID = A_Accounts.AccountID
//where level <=3

//insert into #r
//select AccountID	,'' ParentID	, replace (AccountName, 'اجماليات ','') AccountName,0	Value	, -1 Value1	,0 Value2,0	Value3	,0 Value4,level ,
//RIGHT(REPLICATE('9', 6) + CAST(AccountID AS VARCHAR(6)), 6) +'000000' +'000000' forsort from #r
//where level =1 


//insert into #r
//select AccountID	,'' ParentID	, replace (AccountName, 'مجموع ','') AccountName,0	Value	, -1 Value1	,0 Value2,0	Value3	,0 Value4,level ,
//RIGHT(REPLICATE('9', 6) + CAST(isnull(parentid,'9') AS VARCHAR(6)), 6) + RIGHT(REPLICATE('9', 6) + CAST(AccountID AS VARCHAR(6)), 6) + '000000' 
//from #r
//where level =2

//select AccountID	,ParentID	,AccountName,	Value	,Value1	,Value2,	Value3	,Value4  from #r where value <> 0  or value1 = -1--or value1 <> 0 or value2 <> 0 or value3 <> 0 or value4 <> 0  or level in (1,2)
//order by forsort  --left(convert(nvarchar(50),accountid),100), 


//--convert(nvarchar(50),accountid),parentid 


