using System;
using System.Collections.Generic;
using System.Text;
using Zkyc.Client.Contracts.V1.DTOs.Generic;
using Zkyc.Client.Contracts.V1.DTOs.Shared;

namespace Zkyc.Client.Application.Interfaces
{
    public interface IGenericListService
    {
        Task<PaginationResponseDto<CountryListResponse>> GetCountriesAsync(PaginationRequest input);
    }
}
