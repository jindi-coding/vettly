// <copyright file="IVehicleService.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Interface.Services
{
    using Vettly.Dto;
    using Vettly.Dto.Requests;
    using Vettly.Dto.Response;

    public interface IVehicleService
    {
        Task<ResponseDto<VehicleResponseDto>> AddVehicle(AddVehicleRequestDto model, CancellationToken cancellationToken = default);

        Task<ResponseDto<List<VehicleResponseDto>>> GetEmployerVehicles(CancellationToken cancellationToken = default);

        Task<ResponseDto<VehicleResponseDto>> GetVehicle(int vehicleId, CancellationToken cancellationToken = default);

        Task<ResponseDto<VehicleResponseDto>> UpdateVehicle(int vehicleId, UpdateVehicleRequestDto model, CancellationToken cancellationToken = default);

        Task<ResponseDto<VehicleResponseDto>> DeleteVehicle(int vehicleId, CancellationToken cancellationToken = default);
    }
}
