namespace TechnoCurveAPI.Helper {
    public class Pagination<T> where T : class {
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalCount { get; set; } // that represent total number of current class info [ n of products or n of categories ...]
        public IEnumerable<T> Data { get; set; }

        public Pagination(IEnumerable<T> data, int totalCount, int pageSize, int pageNumber){
            this.Data = data;
            this.TotalCount = totalCount;
            this.PageNumber = pageNumber;
            this.PageSize = pageSize;
        }
    }
}
