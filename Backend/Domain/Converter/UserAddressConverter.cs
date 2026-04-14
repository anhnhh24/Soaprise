using Domain.Models;
using Domain.ResponseDTO;

namespace Domain.Converter
{
    public class UserAddressConverter : IConverter<UserAddress, UserAddressDTO>
    {
        public UserAddressDTO ToDTO(UserAddress model)
        {
            if (model == null) throw new ArgumentNullException(nameof(model));

            return new UserAddressDTO
            {
                Id = model.Id,
                AddressLine = model.AddressLine,
                Province = new ProvinceDTO
                {
                    Code = model.ProvinceCodeNavigation?.Code,
                    Name = model.ProvinceCodeNavigation?.Name
                },
                Ward = new WardDTO
                {
                    Code = model.WardCodeNavigation?.Code,
                    Name = model.WardCodeNavigation?.Name
                },
                RecipientName = model.RecipientName,
                RecipientPhone = model.RecipientPhone,
                IsDefault = model.IsDefault,
                CreatedAt = model.CreatedAt,
                UpdatedAt = model.UpdatedAt
            };
        }


        public IEnumerable<UserAddressDTO> ToListDTO(IEnumerable<UserAddress> models)
        {
            return models?.Select(model => ToDTO(model)).ToList() ?? new List<UserAddressDTO>();
        }

        public IEnumerable<UserAddress> ToListModel(IEnumerable<UserAddressDTO> dtos)
        {
            throw new NotImplementedException();
        }

        public UserAddress ToModel(UserAddressDTO dto)
        {
            throw new NotImplementedException();
        }
    }
}