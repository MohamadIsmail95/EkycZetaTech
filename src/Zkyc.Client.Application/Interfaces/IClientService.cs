using System;
using System.Collections.Generic;
using System.Text;
using Zkyc.Client.Contracts.V1.DTOs.Client;
using Zkyc.Client.Contracts.V1.DTOs.Shared;

namespace Zkyc.Client.Application.Interfaces
{
    public interface IClientService
    {
        Task<GeneralResponse> GetClientProfileAsync(string clientId);
        Task<GeneralResponse> UpdateClientProfileAsync(string Id, UpdateClientRequest input);
    }
}
