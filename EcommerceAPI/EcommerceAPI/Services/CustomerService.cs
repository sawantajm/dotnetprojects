using System.Linq.Expressions;
using EcommerceAPI.Data;
using EcommerceAPI.DTOs;
using EcommerceAPI.DTOs.CustomerDTOs;
using EcommerceAPI.Logging;
using EcommerceAPI.Models;
using EcommerceAPI.Services.Iservices;
using Microsoft.EntityFrameworkCore;

namespace EcommerceAPI.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly ApplicationDbContext _context;

        public CustomerService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<ApiResponse<CustomerResponseDTO>> RegisterCustomersAsync(CustomerRegistrationDTO customerRegistration)
        {
            try
            {
                if (await _context.Customers.AnyAsync(c => c.Email == customerRegistration.Email.ToLower()))
                {
                    return new ApiResponse<CustomerResponseDTO>(400, "Email already exists");
                }

                var newCustomer = new Customer
                {
                    FirstName = customerRegistration.FirstName,
                    LastName = customerRegistration.LastName,
                    Email = customerRegistration.Email.ToLower(),
                    PhoneNumber = customerRegistration.PhoneNumber,
                    DateOfBirth = customerRegistration.DateOfBirth,

                    IsActive = true,
                    Password = BCrypt.Net.BCrypt.HashPassword(customerRegistration.Password)
                };

                _context.Customers.Add(newCustomer);
                await _context.SaveChangesAsync();
               
                return new ApiResponse<CustomerResponseDTO>(200, "Cutomer registered successfully");
            }
            catch (Exception ex)
            {
                // Log the exception (not implemented here)
                return new ApiResponse<CustomerResponseDTO>(500, $"An error occurred while processing your request.{ex.Message}");
            }

        }

        public async Task<ApiResponse<LoginResponseDTO>> LoginAsync(LoginDTO loginDTO)
        {
            try
            {
                var IsCustomerExist = await _context.Customers.AsNoTracking().FirstOrDefaultAsync(c => c.Email == loginDTO.Email);

                if (IsCustomerExist == null)
                {
                    return new ApiResponse<LoginResponseDTO>(404, "Customer not found.");
                }

                bool isPasswordValid = BCrypt.Net.BCrypt.Verify(loginDTO.Password, IsCustomerExist.Password);
                if (!isPasswordValid)
                {
                    return new ApiResponse<LoginResponseDTO>(401, "Invalid password.");
                }

                var LoginResponse = new LoginResponseDTO
                {
                    CustomerId = IsCustomerExist.Id,
                    Message = "Login successful.",
                    CustomerName = $"{IsCustomerExist.FirstName} {IsCustomerExist.LastName}"

                };

                return new ApiResponse<LoginResponseDTO>(200, LoginResponse);

            }


            catch (Exception ex)
            {
                // Log the exception (not implemented here)
                return new ApiResponse<LoginResponseDTO>(500, $"An error occurred while processing your request. {ex.Message}");
            }
        }

        public async Task<ApiResponse<CustomerResponseDTO>> GetCustomerByIDAsync(int id)
        {
            try
            {
                var GetCustomer = await _context.Customers.FirstOrDefaultAsync(C => C.Id == id);
                if (GetCustomer == null)
                {
                    return new ApiResponse<CustomerResponseDTO>(404, "Customer not found.");
                }

                var CustomerResponse = new CustomerResponseDTO
                {
                    Id = GetCustomer.Id,
                    FirstName = GetCustomer.FirstName,
                    LastName = GetCustomer.LastName,
                    Email = GetCustomer.Email,
                    PhoneNumber = GetCustomer.PhoneNumber,
                    DateOfBirth = GetCustomer.DateOfBirth
                };
                return new ApiResponse<CustomerResponseDTO>(200, CustomerResponse);
            }
            catch

            (Exception ex)
            {
                return new ApiResponse<CustomerResponseDTO>(500, $"An error occurred while processing your request. {ex.Message}");
            }
        }
        public async Task<ApiResponse<ConfirmationResponseDTO>> UpdateCutomerByAsync(CustomerUpdateDTO customerUpdateDTO)
        {
            try
            {
                var Customerexists = await _context.Customers.FirstOrDefaultAsync(c => c.Id == customerUpdateDTO.CustomerId);
                if (Customerexists == null)
                {
                    return new ApiResponse<ConfirmationResponseDTO>(404, "Customer not found.");
                }

                if(Customerexists.Email != customerUpdateDTO.Email && await _context.Customers.AnyAsync(c => c.Email == customerUpdateDTO.Email))
                {
                    return new ApiResponse<ConfirmationResponseDTO>(400, "Email already exists");
                }

                var CutomerDto = new Customer
                {
                    FirstName = customerUpdateDTO.FirstName,
                    LastName = customerUpdateDTO.LastName,
                    Email = customerUpdateDTO.Email.ToLower(),
                    PhoneNumber = customerUpdateDTO.PhoneNumber,
                    DateOfBirth = customerUpdateDTO.DateOfBirth
                    

                };

                _context.Customers.Update(CutomerDto);
                await _context.SaveChangesAsync();

                return new ApiResponse<ConfirmationResponseDTO>(200, new ConfirmationResponseDTO
                {
                    Message = $"Customer with Id {customerUpdateDTO.CustomerId} updated successfully."
                });
            }
            catch (Exception ex)
            {
                return new ApiResponse<ConfirmationResponseDTO>(500, $"An error occurred while processing your request. {ex.Message}");
            }
        }

        public async Task<ApiResponse<ConfirmationResponseDTO>> DeactivateCustomerAsync(int customerId)
        {
            try
            {
                var customer = await _context.Customers.FirstOrDefaultAsync(c => c.Id == customerId);
                if (customer == null)
                {
                    return new ApiResponse<ConfirmationResponseDTO>(404, "Customer not found.");
                }
                customer.IsActive = false;
                _context.Customers.Update(customer);
                await _context.SaveChangesAsync();
                return new ApiResponse<ConfirmationResponseDTO>(200, new ConfirmationResponseDTO
                {
                    Message = $"Customer with Id {customerId} deactivated successfully."
                });
            }
            catch(Exception ex)
            {
                return new ApiResponse<ConfirmationResponseDTO>(500, $"An error occurred while processing your request. {ex.Message}");
            }

        }

        public async Task<ApiResponse<ConfirmationResponseDTO>> ActivateCustomerAsync(int customerId)
        {
            try
            {
                var customer = await _context.Customers.FirstOrDefaultAsync(c => c.Id == customerId);
                if (customer == null)
                {
                    return new ApiResponse<ConfirmationResponseDTO>(404, "Customer not found.");
                }
                customer.IsActive = true;
                _context.Customers.Update(customer);
                await _context.SaveChangesAsync();
                return new ApiResponse<ConfirmationResponseDTO>(200, new ConfirmationResponseDTO
                {
                    Message = $"Customer with Id {customerId} activated successfully."
                });
            }
            catch (Exception ex)
            {
                return new ApiResponse<ConfirmationResponseDTO>(500, $"An error occurred while processing your request. {ex.Message}");
            }
        }

        public async Task<ApiResponse<ConfirmationResponseDTO>> ChangePasswordAsync(ChangePasswordDTO changePasswordDTO)
        {
            try
            {
                var customer = await _context.Customers.FirstOrDefaultAsync(c => c.Id == changePasswordDTO.CustomerId);

                if (customer == null || !customer.IsActive)
                {
                    return new ApiResponse<ConfirmationResponseDTO>(404, "Customer not found or inactive.");
                }
                bool _iSCurrentPassword = BCrypt.Net.BCrypt.Verify(changePasswordDTO.CurrentPassword, customer.Password);
                if (!_iSCurrentPassword)
                {
                    return new ApiResponse<ConfirmationResponseDTO>(401, "Current password is incorrect.");
                }
                customer.Password = BCrypt.Net.BCrypt.HashPassword(changePasswordDTO.NewPassword);
                await _context.SaveChangesAsync();

                var confirmationMessage = new ConfirmationResponseDTO
                {
                    Message = "Password changed successfully."
                };
                return new ApiResponse<ConfirmationResponseDTO>(200, confirmationMessage);
            }
            catch (Exception ex)
            {
                return new ApiResponse<ConfirmationResponseDTO>(500, $"An unexpected error occurred while processing your request, Error: {ex.Message}");
            }
            
        }
        
    }
}

