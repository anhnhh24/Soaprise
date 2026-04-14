
using Domain.Models;
using Domain.RequestDTO;
using Domain.ResponseDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Converter
{
    public class UserConverter : IConverter<User, UserResponseDTO>
    {
        public UserResponseDTO ToDTO(User model)
        {
            if (model == null) throw new ArgumentNullException(nameof(model));

            return new UserResponseDTO
            {
                UserId = model.Id,
                FullName = model.FullName,
                Phone = model.Phone,
                Email = model.Email,
                UserAddresses = model.UserAddresses != null
                    ? model.UserAddresses.Select(a => new UserAddressDTO
                    {
                        Id = a.Id,
                        AddressLine = a.AddressLine,
                        Province = new ProvinceDTO 
                        {
                            Code = a.ProvinceCodeNavigation?.Code,
                            Name = a.ProvinceCodeNavigation?.Name
                        },
                        Ward = new WardDTO
                        {
                            Code = a.WardCodeNavigation?.Code,
                            Name = a.WardCodeNavigation?.Name
                        },
                        RecipientName = a.RecipientName,
                        RecipientPhone = a.RecipientPhone,
                        IsDefault = a.IsDefault,
                        CreatedAt = a.CreatedAt,
                        UpdatedAt = a.UpdatedAt
                    }).ToList()
                    : new List<UserAddressDTO>(),
                Gender = model.Gender,
                DateOfBirth = model.DateOfBirth,
                AvartarUrl = model?.AvartarUrl
            };
        }

        public IEnumerable<UserResponseDTO> ToListDTO(IEnumerable<User> models)
        {
            return models?.Select(ToDTO).ToList() ?? new List<UserResponseDTO>();
        }

        public IEnumerable<User> ToListModel(IEnumerable<UserResponseDTO> dtos)
        {
            throw new NotImplementedException();
        }

        public User ToModel(UserResponseDTO dto)
        {
            throw new NotImplementedException();
        }
    }
}