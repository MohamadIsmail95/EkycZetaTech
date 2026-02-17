using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;
using Zkyc.Client.Contracts.V1.DTOs.Shared;

namespace Zkyc.Client.Implementations.Helper
{
    public static class PaginationExtensions
    {
        public static async Task<PaginationResponseDto<TResult>> ToPaginatedAsync<TEntity, TResult>(
            this IQueryable<TEntity> query,
            PaginationRequest request,
            Expression<Func<TEntity, TResult>> selector)
        {
            var page = request.Page < 0 ? 0 : request.Page;
            var perPage = request.PerPage <= 0 ? 20 : request.PerPage;

            var totalItems = await query.CountAsync();

            var items = await query
                .Skip(page * perPage)   // zero-based pagination
                .Take(perPage)
                .Select(selector)
                .ToListAsync();

            return new PaginationResponseDto<TResult>
            {
                Data = items,
                Pagination = new PaginationDto
                {
                    Page = page,
                    PerPage = perPage,
                    TotalItems = totalItems
                }
            };
        }
    }


}
