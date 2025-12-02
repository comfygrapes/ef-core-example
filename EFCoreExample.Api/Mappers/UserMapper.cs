using EFCoreExample.Api.DTOs.User;
using EFCoreExample.Api.Entities;

namespace EFCoreExample.Api.Mappers
{
    public static class UserMapper
    {
        public static User ToEntity(this UserRequestDto userRequest)
        {
            var user = new User
            {
                Username = userRequest.Username,
            };

            return user;
        }

        public static UserResponseDto ToResponseDto(this User user)
        {
            var userResponse = new UserResponseDto
            {
                Id = user.Id,
                Username = user.Username,
                CreatedAt = user.CreatedAt,
            };

            return userResponse;
        }
    }
}
