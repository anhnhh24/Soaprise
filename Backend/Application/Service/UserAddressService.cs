using Application.IService;
using Domain.Converter;
using Domain.Models;
using Domain.RequestDTO;
using Domain.ResponseDTO;
using Infrastructure.Repository;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Service
{
    public class UserAddressService : IUserAddressService
    {
        private readonly IRepository<UserAddress> _userAddressRepository;
        private readonly IConverter<UserAddress, UserAddressDTO> _converter;    
        public UserAddressService(IRepository<UserAddress> userAddressRepository, IConverter<UserAddress, UserAddressDTO> converter)
        {
            _userAddressRepository = userAddressRepository;
            _converter = converter;
        }
        public async Task<BaseResponseDTO<bool>> CreateUserAddressAsync(UserAddressCreateDTO request)
        {
            try
            {
                var addresses = _userAddressRepository.GetListAsync(a => a.UserId == request.UserId && !a.IsDelete).Result;
                UserAddress newAddress = new UserAddress
                {
                    Id = Guid.NewGuid(),
                    UserId = request.UserId,
                    AddressLine = request.AddressLine,
                    ProvinceCode = request.ProvinceCode,
                    WardCode = request.WardCode,
                    IsDelete = false,
                    RecipientName = request.RecipientName,
                    RecipientPhone = request.RecipientPhone,
                    IsDefault = false,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };
                if(addresses.Count() == 0)
                {
                    newAddress.IsDefault = true;
                }
                await _userAddressRepository.AddAsync(newAddress);
                _userAddressRepository.SaveChangesAsync();
                return new BaseResponseDTO<bool>
                {
                    Status = 201,
                    Message = "User address created successfully.",
                    Data = true
                };
            }
            catch (Exception ex)
            {
                return new BaseResponseDTO<bool>
                {
                    Status = 500,
                    Message = ex.Message,
                    Data = false
                };
            }
        }

        public Task<BaseResponseDTO<bool>> DeleteUserAddressAsync(Guid addressId)
        {
            try
            {
                var address =  _userAddressRepository.GetByIdAsync(addressId).Result;
                address.IsDelete = true;
                _userAddressRepository.UpdateAsync(address);
                _userAddressRepository.SaveChangesAsync();
                return Task.FromResult(new BaseResponseDTO<bool>
                {
                    Status = 200,
                    Message = "User address deleted successfully.",
                    Data = true
                });
            }
            catch (Exception ex)
            {
                return Task.FromResult(new BaseResponseDTO<bool>
                {
                    Status = 500,
                    Message = ex.Message,
                    Data = false
                });
            }
        }

        public async Task<BaseResponseDTO<UserAddressDTO>> GetUserAddressByIdAsync(Guid userId, Guid addressId)
        {
            try
            {
                var address = await _userAddressRepository.GetByIdAsync(addressId, include: a => a.Include(b => b.WardCodeNavigation).Include(b => b.ProvinceCodeNavigation));
                if(address == null || address.IsDelete || address.UserId != userId)
                {
                    return new BaseResponseDTO<UserAddressDTO>
                    {
                        Status = 404,
                        Message = "User address not found.",
                        Data = null
                    };
                }
                return new BaseResponseDTO<UserAddressDTO>
                {
                    Status = 200,
                    Message = "Success",
                    Data = new UserAddressDTO
                    {
                        Id = address.Id,
                        AddressLine = address.AddressLine,
                        Province = new ProvinceDTO
                        {
                            Code = address.ProvinceCodeNavigation.Code,
                            Name = address.ProvinceCodeNavigation.Name
                        },
                        Ward = new WardDTO
                        {
                            Code = address.WardCodeNavigation.Code,
                            Name = address.WardCodeNavigation.Name
                        },
                        RecipientName = address.RecipientName,
                        RecipientPhone = address.RecipientPhone,
                        IsDefault = address.IsDefault,
                        CreatedAt = address.CreatedAt,
                        UpdatedAt = address.UpdatedAt
                    }
                };
            }
            catch (Exception ex)
            {
                return new BaseResponseDTO<UserAddressDTO>
                {
                    Status = 500,
                    Message = ex.Message,
                    Data = null
                };
            }

        }

        public Task<BaseResponseDTO<IEnumerable<UserAddressDTO>>> GetUserAddressesAsync(Guid userId)
        {
            try
            {
                var addresses = _userAddressRepository.GetListAsync(a => a.UserId == userId && !a.IsDelete, include: a => a.Include(b => b.WardCodeNavigation).Include(b => b.ProvinceCodeNavigation), orderBy: q => q.OrderByDescending(p => p.IsDefault)).Result;
                if (addresses.Count() != 0)
                {
                    var addressDTOs = _converter.ToListDTO(addresses);
                    return Task.FromResult(new BaseResponseDTO<IEnumerable<UserAddressDTO>>
                    {
                        Status = 200,
                        Message = "Success",
                        Data = addressDTOs
                    });
                }
                return Task.FromResult(new BaseResponseDTO<IEnumerable<UserAddressDTO>>
                {
                    Status = 500,
                    Message = "No data",
                    Data = null
                });
            }
            catch (Exception ex)
            {
                return Task.FromResult(new BaseResponseDTO<IEnumerable<UserAddressDTO>>
                {
                    Status = 500,
                    Message = ex.Message,
                    Data = null
                });
            }
        }

        public async Task<BaseResponseDTO<bool>> SetDefaultAddressAsync(Guid userId, Guid addressId)
        {
            try
            {
                var addresses = await _userAddressRepository.GetListAsync(a => a.UserId == userId && !a.IsDelete);
                var currentDefault = addresses.FirstOrDefault(a => a.IsDefault);
                if (currentDefault != null)
                {
                    currentDefault.IsDefault = false;
                    await _userAddressRepository.UpdateAsync(currentDefault);
                }
                var newDefault = addresses.FirstOrDefault(a => a.Id == addressId);
                if(newDefault == null)
                {
                    return new BaseResponseDTO<bool>
                    {
                        Status = 500,
                        Message = "Default address set failed.",
                        Data = false
                    };
                }
               else
                {
                    newDefault.IsDefault = true;
                    await _userAddressRepository.UpdateAsync(newDefault);
                }
                _userAddressRepository.SaveChangesAsync();
                return new BaseResponseDTO<bool>
                {
                    Status = 200,
                    Message = "Default address set successfully.",
                    Data = true
                };
            }
            catch (Exception ex)
            {
                return new BaseResponseDTO<bool>
                {
                    Status = 500,
                    Message = ex.Message,
                    Data = false
                };
            }
        }

        public async Task<BaseResponseDTO<bool>> UpdateUserAddressAsync(Guid userId, Guid addressId, UserAddressCreateDTO request)
        {
            try
            {
                var address = await _userAddressRepository.GetByIdAsync(addressId);
                if (address != null)
                {
                    address.AddressLine = request.AddressLine;
                    address.UpdatedAt = DateTime.UtcNow;
                    address.ProvinceCode = request.ProvinceCode;
                    address.WardCode = request.WardCode;
                    address.RecipientName = request.RecipientName;
                    address.RecipientPhone = request.RecipientPhone;

                    await _userAddressRepository.UpdateAsync(address);
                    _userAddressRepository.SaveChangesAsync();
                    return new BaseResponseDTO<bool>
                    {
                        Status = 200,
                        Message = "User address updated successfully.",
                        Data = true
                    };
                }
                return new BaseResponseDTO<bool>
                {
                    Status = 404,
                    Message = "User address not found.",
                    Data = false
                };
            }
            catch (Exception ex)
            {
                return new BaseResponseDTO<bool>
                {
                    Status = 500,
                    Message = ex.Message,
                    Data = false
                };
            }
        }
    }
}
