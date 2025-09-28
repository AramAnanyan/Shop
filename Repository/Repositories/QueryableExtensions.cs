using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Repositories
{
    public static class QueryableExtensions
    {
        public static async Task<PagedResult<T>> GetPagedAsync<T>(this IQueryable<T> query, int pageSize,int pageNumber,CancellationToken cancellationToken=default)
        {
            var totalCount=await query.CountAsync(cancellationToken);

            var items = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);
            return new PagedResult<T>
            {
                TotalCount = query.Count(),
                PageNumber = pageNumber,
                PageSize = pageSize,
                Items = items
            };
            
        }
    }
}
