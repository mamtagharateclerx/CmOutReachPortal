using Microsoft.AspNetCore.Http;
using System;
using System.Linq;

namespace CmOutReachPortal.Domain.Models
{
    public class Pagination
    {
        public Pagination(IQueryCollection collection)
        {
            string[] q = collection["search"];
            SearchKeyword = q != null ? q.FirstOrDefault() : "";

            q = collection["sort"];
            SortColumn = q != null ? q.FirstOrDefault() : "";

            q = collection["order"];
            SortDirection = q != null ? q.FirstOrDefault() : "ASC";

            q = collection["offset"];
            Offset = q != null ? Convert.ToInt32(q.FirstOrDefault()) : 0;

            q = collection["limit"];
            Limit = q != null ? Convert.ToInt32(q.FirstOrDefault()) : 10;

            TotalRecords = 0;
        }

        public string SearchKeyword { get; set; }
        public string SortColumn { get; set; }
        public string SortDirection { get; set; }
        public int Offset { get; set; }
        public int Limit { get; set; }
        public int TotalRecords { get; set; }
    }
}
