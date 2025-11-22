//using Application.Core.DTOs;


//using Core.DTOs;


//using Core.Other;

//namespace Application.Core.Services.LookUps
//{
//    public interface IProcService : IService<ExBank, ExBankDto, ExBankDto, ExBankDto, ExBankDto>
//    {
//        Task<ExchangeResponse<List<Exchange_CurrenciesBalanceOutput>>> Sp_Exchange_CurrenciesBalance(Exchange_CurrenciesBalanceInput input);
//        Task<ExchangeResponse<List<Exchange_MovementOutput>>> Sp_Exchange_Movement(Exchange_MovementInput input);
//        Task<ExchangeResponse<List<Exchange_WholeMovementOutput>>> Sp_Exchange_WholeMovement(Exchange_WholeMovementInput input);
//        Task<ExchangeResponse<List<Exchange_CurrencyMovementOutput>>> Sp_Exchange_CurrencyMovement(Exchange_CurrencyMovementInput input);
//        Task<ExchangeResponse<List<ProfitOutput>>> Sp_Exchange_Profit(ProfitInput input);
//        Task<ExchangeResponse<List<SalesBuysOutput>>> Sp_Exchange_SalesBuys(SalesBuysInput input);
//        Task<ExchangeResponse<List<DialyKoyodOutput>>> Sp_Exchange_DialyKoyod(DialyKoyodInput input);
//        Task<ExchangeResponse<List<TreasutyMonementOutput>>> Sp_Exchange_TreasutyMonement(TreasutyMonementInput input);
//        Task<ExchangeResponse<List<KashfHesabOutput>>> Sp_Exchange_KashfHesab(KashfHesabInput input);
//        Task<ExchangeResponse<AssetBalanceOutPut>> Sp_Exchange_AssetBalance(AssetBalanceInput input);
//     Task<ExchangeResponse<List<Central_statmentOutPut>>> Sp_Exchange_Central_statment(Central_statmentInput input);

//       Task<ExchangeResponse<List<Income_StOutPut>>> Sp_Exchange_Income_St(Income_StInput input);

//        Task<ExchangeResponse<List<mezanOutPut>>> Sp_Exchange_mezan(mezanInput input);

//       Task<ExchangeResponse<Kashf_TahlelyOutPut>> Sp_Exchange_Kashf_Tahlely(Kashf_TahlelyInput input);

//        Task<ExchangeResponse<List<Income_StOutPut_compare>>> Sp_Exchange_Income_St_compare(Income_StInput_compare input);
//        Task<ExchangeResponse<List<Central_statmentOutPut_compare>>> Sp_Exchange_Central_statment_compare(Central_statmentInput_compare input);

//        Task<ExchangeResponse<List<Exchange_POS_reportOutput>>> POS_report(Exchange_POS_reportInput input);
//        Task<ExchangeResponse<List<Exchange_ForeignFollowOutput>>> ForeignFollow(Exchange_ForeignFollowInput input);
//        Task<ExchangeResponse<Exchange_AllStaticOutput>> AllStatic(Exchange_AllStaticInput input);
//        Task<ExchangeResponse<Exchange_Month_Total_S_POutput>> Month_Total_S_P(Exchange_Month_Total_S_PInput input);
//        Task<ExchangeResponse<List<Exchange_Month_Currency_Export_ImportOutput>>> Month_Currency_Export_Import(Exchange_Month_Currency_Export_ImportInput input);
//        Task<ExchangeResponse<List<Exchange_Month_BanksSalesPurchasesOutput>>> Month_BanksSalesPurchases(Exchange_Month_BanksSalesPurchasesInput input);
//        Task<ExchangeResponse<List<Exchange_Month_MoneyExchangersS_POutput>>> Month_MoneyExchangersS_P(Exchange_Month_MoneyExchangersS_PInput input);
//        Task<ExchangeResponse<List<Exchange_Month_IndividualsSalesPurchasesOutput>>> Month_IndividualsSalesPurchases(Exchange_Month_IndividualsSalesPurchasesInput input);
//        Task<ExchangeResponse<List<Exchange_Month_OthersSalesPurchasesOutput>>> Month_OthersSalesPurchases(Exchange_Month_OthersSalesPurchasesInput input);
//        Task<ExchangeResponse<List<Exchange_Qrt_Total_S_POutput>>> Qrt_Total_S_P(Exchange_Qrt_Total_S_PInput input);
//        Task<ExchangeResponse<List<Exchange_Qrt_Top100IndividualsOutput>>> Qrt_Top100Individuals(Exchange_Qrt_Top100IndividualsInput input);
//        Task<ExchangeResponse<List<Exchange_Qrt_Top100EntitiesOutput>>> Qrt_Top100Entities(Exchange_Qrt_Top100EntitiesInput input);
//        Task<ExchangeResponse<List<Exchange_Qrt_CurrencyCounterfeitOutput>>> Qrt_CurrencyCounterfeit(Exchange_Qrt_CurrencyCounterfeitInput input);
//        Task<ExchangeResponse<List<Exchange_Qrt_AmountTransactionsOutput>>> Qrt_AmountTransactions(Exchange_Qrt_AmountTransactionsInput input);
//        Task<ExchangeResponse<List<Exchange_OwnersDetailsOutput>>> OwnersDetails(Exchange_OwnersDetailsInput input);
//        Task<ExchangeResponse<List<Exchange_EmployeesDetailsOutput>>> EmployeesDetails(Exchange_EmployeesDetailsInput input);

//    }
//}
