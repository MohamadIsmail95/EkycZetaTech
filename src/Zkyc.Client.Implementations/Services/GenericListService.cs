using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using Zkyc.Client.Application.Interfaces;
using Zkyc.Client.Contracts.V1.DTOs.Generic;
using Zkyc.Client.Contracts.V1.DTOs.Shared;
using Zkyc.Client.Implementations.Helper;
using Zkyc.Infrastructure.Persistence;

namespace Zkyc.Client.Implementations.Services
{
    public class GenericListService : IGenericListService
    {
        private readonly ZkycDbContext _db;
        public GenericListService(ZkycDbContext db)
        {
            _db = db;
        }

        public async Task<PaginationResponseDto<CountryListResponse>> GetCountriesAsync(PaginationRequest request)
        {
            var query = _db.Countries.AsNoTracking();


            //  Filtering
            if (!string.IsNullOrWhiteSpace(request.SearchTerm))
            {
                var search = request.SearchTerm.ToLower();
                query = query.Where(x =>
                    x.Name.ToLower().Contains(search) ||
                    x.Code.ToLower().Contains(search));
            }

            // Dynamic Sorting
            query = query.ApplySorting(request.SortBy, request.SortOrder);

            // Default sorting if none provided
            if (string.IsNullOrWhiteSpace(request.SortBy))
                query = query.OrderBy(x => x.Name);

            var totalItems = await query.CountAsync();

         
            return await query.ToPaginatedAsync(request, x => new CountryListResponse
            {
                Id = x.Id,
                Name = x.Name,
                Code = x.Code,
                PhoneExtension = x.PhoneExtension,
                Icon = x.Icon
            });
        }


    }
}
