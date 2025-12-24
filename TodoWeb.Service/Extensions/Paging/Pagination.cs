namespace ToDoApp.Application.Paging
{
    public class Pagination
    {
        public (int skip, int take) GetWithPagination(int pageIndex, int pageSize)
        {
            return ((pageIndex - 1) * pageSize, pageSize);
        }
    }
}
