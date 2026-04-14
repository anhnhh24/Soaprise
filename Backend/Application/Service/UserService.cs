using Application.Cloudinary;
using Application.IService;
using CloudinaryDotNet.Core;
using Domain.Converter;
using Domain.Models;
using Domain.RequestDTO;
using Domain.ResponseDTO;
using Infrastructure.Repository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using File = Domain.Models.File;

namespace Application.Service
{
    public class UserService : IUserService
    {
        private IConfiguration _configuration;
        private IRepository<User> _userRepository;
        private IRepository<Role> _roleRepository;
        private IRepository<File> _fileRepository;
        private IConverter<User, UserResponseDTO> _converter;
        private UserConverter _userDtoConverter;
        private IFileService _fileService;
        public UserService(IRepository<User> userRepository, IConverter<User, UserResponseDTO> converter, IFileService fileService, IRepository<File> fileRepository, IRepository<Role> roleRepository, IConfiguration configuration)
        {
            _userRepository = userRepository;
            _converter = converter;
            _fileService = fileService;
            _fileRepository = fileRepository;
            _roleRepository = roleRepository;
            _configuration = configuration;
        }
        public async Task<BaseResponseDTO<bool>> UpdateAsync(UserUpdateRequestDTO request)
        {
            try
            {
                var user = await _userRepository.GetOneAsyncUntracked<User>(filter: f => f.Id == request.UserId);
                if (user == null)
                {
                    return new BaseResponseDTO<bool>
                    {
                        Status = 404,
                        Message = "User not found.",
                        Data = false
                    };
                }

                var dtoProps = request.GetType().GetProperties();
                var entityProps = user.GetType().GetProperties();

                foreach (var dtoProp in dtoProps)
                {
                    var entityProp = entityProps.FirstOrDefault(p => p.Name == dtoProp.Name && p.CanWrite);
                    if (entityProp != null)
                    {
                        var dtoValue = dtoProp.GetValue(request);
                        entityProp.SetValue(user, dtoValue);
                    }
                }

                await _userRepository.UpdateAsync(user);
                await _userRepository.SaveChangesAsync();
                return new BaseResponseDTO<bool>
                {
                    Status = 200,
                    Message = "User profile updated successfully.",
                    Data = true
                };
            }
            catch (Exception ex)
            {
                return new BaseResponseDTO<bool>
                {
                    Status = 500,
                    Message = $"An error occurred while updating the user profile: {ex.Message}",
                    Data = false
                };
            }
        }
        public async Task<BaseResponseDTO<UserResponseDTO>> GetByIdAsync(Guid Id)
        {
            try
            {
                var user = await _userRepository.GetOneAsyncUntracked<User>(filter: f => f.Id == Id);
                if (user == null)
                {
                    return new BaseResponseDTO<UserResponseDTO>
                    {
                        Status = 404,
                        Message = "User not found.",
                        Data = null
                    };
                }
                else
                {
                    var userDto = _converter.ToDTO(user);
                    return new BaseResponseDTO<UserResponseDTO>
                    {
                        Status = 200,
                        Message = "User profile retrieved successfully.",
                        Data = userDto
                    };
                }

            }
            catch (Exception ex)
            {
                return new BaseResponseDTO<UserResponseDTO>
                {
                    Status = 500,
                    Message = $"An error occurred while retrieving the user profile: {ex.Message}",
                    Data = null
                };
            }
        }
        public async Task<BaseResponseDTO<bool>> DeleteAsync(Guid Id)
        {
            try
            {
                var user = await _userRepository.GetOneAsyncUntracked<User>(filter: f => f.Id == Id);
                if (user == null)
                {
                    return new BaseResponseDTO<bool>
                    {
                        Status = 404,
                        Message = "User not found.",
                        Data = false
                    };
                }
                _userRepository.DeleteAsync(user);
                _userRepository.SaveChangesAsync();
                return new BaseResponseDTO<bool>
                {
                    Status = 200,
                    Message = "User deleted successfully.",
                    Data = false
                };
            }
            catch (Exception ex)
            {
                return new BaseResponseDTO<bool>
                {
                    Status = 500,
                    Message = $"An error occurred while deleting the user: {ex.Message}",
                    Data = false
                };
            }
        }
        public async Task<BaseResponseDTO<UsersWithTotalCountDTO>> GetAllAsync(PageRequestDto page)
        {
            try
            {
                var count = await _userRepository.GetCount();

                var entities = await _userRepository.GetListAsyncUntracked<User>(
                    orderBy: u => u.OrderByDescending(q => q.CreatedAt), 
                    pageNumber: page.PageNumber,
                    pageSize: page.PageSize
                    );
                var dtos = _converter.ToListDTO(entities);

                var result = new UsersWithTotalCountDTO
                {
                    Users = dtos,
                    TotalCounts = count
                };

                return new BaseResponseDTO<UsersWithTotalCountDTO>
                {
                    Status = 200,
                    Message = "Success",
                    Data = result
                };
            }
            catch (Exception ex)
            {
                return new BaseResponseDTO<UsersWithTotalCountDTO>
                {
                    Status = 500,
                    Message = ex.Message,
                    Data = null
                };
            }
        }
        public async Task<BaseResponseDTO<bool>> UploadAvartar(Guid Id, IFormFile Image)
        {
            try
            {
                var user = await _userRepository.GetOneAsyncUntracked<User>(filter: f => f.Id == Id);
                if (user == null)
                {
                    return new BaseResponseDTO<bool>
                    {
                        Status = 404,
                        Message = "User not found.",
                        Data = false
                    };
                }
                var avt = await _fileRepository.GetOneAsyncUntracked<File>(filter: f => f.Id == user.Id);
                if (avt != null)
                {
                    await _fileService.DeleteImageAsync(avt.FilePath, user.Id);
                }
                var imageUrl = await _fileService.UploadImageAsync(Image, user.Id);
                if (imageUrl != null)
                {
                    user.AvartarUrl = imageUrl;
                    _userRepository.UpdateAsync(user);
                    _userRepository.SaveChangesAsync();

                    return new BaseResponseDTO<bool>
                    {
                        Status = 200,
                        Message = "User avatar uploaded successfully.",
                        Data = false
                    };
                }
                else
                {
                    return new BaseResponseDTO<bool>
                    {
                        Status = 500,
                        Message = "Failed to upload avatar.",
                        Data = false
                    };
                }
            }
            catch (Exception ex)
            {
                return new BaseResponseDTO<bool>
                {
                    Status = 500,
                    Message = $"An error occurred while retrieving the user profile: {ex.Message}",
                    Data = false
                };
            }
        }
        public async Task<BaseResponseDTO<bool>> AddAsync(RegisterRequestDTO userDto)
        {
            try
            {
                var defaultAvartarUrl = _configuration["AvartarSetting:DefaultAvatarUrl"];

                var userRole = await _roleRepository.GetOneAsyncUntracked<Role>(filter: f => f.RoleName == "Customer");
                if (userRole == null)
                {
                    return new BaseResponseDTO<bool>
                    {
                        Status = 500,
                        Message = "Role 'Customer' not found in the system.",
                        Data = false
                    };
                }
                var passwordHasher = new PasswordHasher<User>();
                var newUser = new User
                {
                    Id = Guid.NewGuid(),
                    Email = userDto.Email,
                    UserName = userDto.UserName,
                    FullName = userDto.FullName,
                    Gender = userDto.Gender,
                    Phone = userDto.Phone,
                    RoleId = userRole.Id,
                    CreatedAt = DateTime.UtcNow,
                    IsActive = false,
                    EmailVerified = false,
                    DateOfBirth = DateOnly.FromDateTime(userDto.DateOfBirth),
                };
                newUser.PasswordHash = passwordHasher.HashPassword(newUser, userDto.Password);
                await _userRepository.AddAsync(newUser);
                await _userRepository.SaveChangesAsync();
                return new BaseResponseDTO<bool>
                {
                    Status = 200,
                    Message = "User added successfully.",
                    Data = true
                };
            }
            catch (Exception ex)
            {
                return new BaseResponseDTO<bool>
                {
                    Status = 500,
                    Message = $"An error occurred while adding the user: {ex.Message}",
                    Data = false
                };
            }
        }
    }
}
