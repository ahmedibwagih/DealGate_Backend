using System;

namespace Core.DTOs
{
    public class PagingInputDto
    {
        private int pageNumber;
        private int pageSize;
        private string orderByField;
        private string orderType;

        public int PageNumber { get => pageNumber == 0 ? 1 : pageNumber; set => pageNumber = value; }
        public int PageSize { get => pageSize == 0 ? 10 : pageSize; set => pageSize = value; }
        public string OrderByField { get; set; }// { get => string.IsNullOrEmpty(orderByField) ? "Id" : orderByField; set => orderByField = value; }
        public string OrderType { get; set; }// { get => string.IsNullOrEmpty(orderType) ? "asc" : orderType; set => orderType = value; }
        public string Filter { get; set; }
        public string HiddenFilter { get; set; }
        public string TypeFilter { get; set; }
    }


    public class FilterPagingInputDto
    {
        private int pageNumber;
        private int pageSize;
        public int PageNumber { get => pageNumber == 0 ? 1 : pageNumber; set => pageNumber = value; }
        public int PageSize { get => pageSize == 0 ? 10 : pageSize; set => pageSize = value; }
        public string Filter { get; set; }

    }

    public class PagingInputFromToDto
    {
        private int pageNumber;
        private int pageSize;
        private string orderByField;
        private string orderType;

        public int PageNumber { get => pageNumber == 0 ? 1 : pageNumber; set => pageNumber = value; }
        public int PageSize { get => pageSize == 0 ? 10 : pageSize; set => pageSize = value; }
        public string OrderByField { get; set; }// { get => string.IsNullOrEmpty(orderByField) ? "Id" : orderByField; set => orderByField = value; }
        public string OrderType { get; set; }// { get => string.IsNullOrEmpty(orderType) ? "asc" : orderType; set => orderType = value; }
        public string Filter { get; set; }
        public string HiddenFilter { get; set; }

        public DateTime? from { get; set; }

        public DateTime? to { get; set; }

        public int? branchId { get; set; }
        public int? UserId { get; set; }
        public string TypeFilter { get; set; }
    } 


}

