using EcommerceAPI.Data;
using EcommerceAPI.DTOs;
using EcommerceAPI.DTOs.AddressDTOs;
using EcommerceAPI.Models;
using EcommerceAPI.Services.Iservices;
using Microsoft.EntityFrameworkCore;

namespace EcommerceAPI.Services
{
    public class AddressService : IAddressService
    {
        private readonly ApplicationDbContext _context;
        public AddressService(ApplicationDbContext applicationDbContext) 
        {
            _context = applicationDbContext;
        }
        public async Task<ApiResponse<AddressResponseDTO>> CreateAddressAsync(AddressCreateDTO addressCreateDTO)
        {
            try
            {
                var CreateCutomerAddress = await _context.Addresses.FirstOrDefaultAsync(a => a.CustomerId == addressCreateDTO.CustomerId);
                if (CreateCutomerAddress != null)
                {
                    return new ApiResponse<AddressResponseDTO>(400, "Cutomer Already Exists..");

                }
                var newAddress = new Address
                {
                    CustomerId = addressCreateDTO.CustomerId,
                    AddressLine1 = addressCreateDTO.AddressLine1,
                    AddressLine2 = addressCreateDTO.AddressLine2,
                    City = addressCreateDTO.City,
                    State = addressCreateDTO.state,
                    PostalCode = addressCreateDTO.PostalCode,
                    Country = addressCreateDTO.Country
                };
                _context.Addresses.Add(newAddress);
                await _context.SaveChangesAsync();

                var AddressResponse = new AddressResponseDTO
                {
                    Id = newAddress.Id,
                    CutomerId = newAddress.CustomerId,
                    AddressLine1 = newAddress.AddressLine1,
                    AddressLine2 = newAddress.AddressLine2,
                    City = newAddress.City,
                    state = newAddress.State,
                    PostalCode = newAddress.PostalCode,
                    Country = newAddress.Country
                };

                return new ApiResponse<AddressResponseDTO>(200, AddressResponse);
            }
            catch (Exception ex)
            {
                return new ApiResponse<AddressResponseDTO>(500, $"An unexpected error occurred while processing your request, Error: {ex.Message}");

            }
        }
        public async Task<ApiResponse<AddressResponseDTO>> GetAddressByIdAsync(int AddressId)
        {
            try
            {
                var _address = await _context.Addresses.AsNoTracking().FirstOrDefaultAsync(add => add.Id == AddressId);
                if (_address == null)
                {
                    return new ApiResponse<AddressResponseDTO>(404, "Address Not Found..");

                }



                var AddressResponse = new AddressResponseDTO
                {
                    Id = _address.Id,
                    CutomerId = _address.CustomerId,
                    AddressLine1 = _address.AddressLine1,
                    AddressLine2 = _address.AddressLine2,
                    City = _address.City,
                    state = _address.State,
                    PostalCode = _address.PostalCode,
                    Country = _address.Country
                };

                return new ApiResponse<AddressResponseDTO>(200, AddressResponse);
            }
            catch (Exception ex)
            {
                return new ApiResponse<AddressResponseDTO>(500, $"An unexpected error occurred while processing your request, Error: {ex.Message}");

            }
        }
        public async Task<ApiResponse<ConfirmationResponseDTO>> UpdateAddressAsync(AddressUpdateDTO addressUpdateDTO)
        {
            try
            {
                var IsExistsAddress = await _context.Addresses.FirstOrDefaultAsync(a => a.Id == addressUpdateDTO.AddressId && a.CustomerId == addressUpdateDTO.CutomerId);

                if (IsExistsAddress == null)
                {
                    return new ApiResponse<ConfirmationResponseDTO>(404, "Address Not Found..");
                }
                var _UpdatedAddress = new Address
                {
                    Id = addressUpdateDTO.AddressId,
                    CustomerId = addressUpdateDTO.CutomerId,
                    AddressLine1 = addressUpdateDTO.AddressLine1,
                    AddressLine2 = addressUpdateDTO.AddressLine2,
                    City = addressUpdateDTO.city,
                    State = addressUpdateDTO.state,
                    PostalCode = addressUpdateDTO.PostalCode,
                    Country = addressUpdateDTO.Country
                };

                _context.Addresses.Update(_UpdatedAddress);
                await _context.SaveChangesAsync();

                return new ApiResponse<ConfirmationResponseDTO>(200, "Address Updated Successfully..");
            } catch (Exception ex)
            {
                return new ApiResponse<ConfirmationResponseDTO>(500, $"An unexpected error occurred while processing your request, Error: {ex.Message}");
            }

        }
        public  async Task<ApiResponse<ConfirmationResponseDTO>> DeleteAddressAsync(AddressDeleteDTO addressDeleteDTO)
        {
            try
            {
                var _Iscutomerexists =  await _context.Addresses.FirstOrDefaultAsync(a => a.Id == addressDeleteDTO.AddressId && a.CustomerId == addressDeleteDTO.CutomerId);
                if (_Iscutomerexists == null)
                {
                    return new ApiResponse<ConfirmationResponseDTO>(404, "Address Not Found..");
                }

                _context.Addresses.Remove(_Iscutomerexists);
                await _context.SaveChangesAsync();

                return new ApiResponse<ConfirmationResponseDTO>(200, $"Address  {_Iscutomerexists.Id} Deleted Successfully..");
            }
            catch (Exception ex)
            {
                return new ApiResponse<ConfirmationResponseDTO>(500, $"An unexpected error occurred while processing your request, Error: {ex.Message}");
            }
        }

        public async Task<ApiResponse<List<AddressResponseDTO>>> GetAddressByCustomerAsync(int customerId)
        {
            try
            {
                var customer = await _context.Customers
                                        .AsNoTracking()
                                        .Include(C => C.Addresses)
                                        .FirstOrDefaultAsync(add => add.Id == customerId);
                if (customer == null)
                {
                    return new ApiResponse<List<AddressResponseDTO>>(404, "Address Not Found..");
                }

               var addressList = customer.Addresses.Select(a => new AddressResponseDTO
               {
                   Id = a.Id,
                   CutomerId = a.CustomerId,
                   AddressLine1 = a.AddressLine1,
                   AddressLine2 = a.AddressLine2,
                   City = a.City,
                   state = a.State,
                   PostalCode = a.PostalCode,
                   Country = a.Country
               }).ToList();

              
                    return new ApiResponse<List<AddressResponseDTO>>(200, addressList); 
              
            }
            catch (Exception ex)
            {
                return new ApiResponse<List<AddressResponseDTO>>(500, $"An unexpected error occurred while processing your request, Error: {ex.Message}");

            }


        }
        
    }
}
