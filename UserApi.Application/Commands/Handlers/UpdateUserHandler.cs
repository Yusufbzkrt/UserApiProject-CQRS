using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserApi.Domain.Interface;

namespace UserApi.Application.Commands.Handlers
{
    public class UpdateUserHandler : IRequestHandler<UpdateUserCommand, bool>
    {
        private readonly IUserRepository _userRepository;

        public UpdateUserHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<bool> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
        {
            var existingUser = await _userRepository.GetUserByIdAsync(request.Id, cancellationToken);
            if (existingUser == null)
                return false;

            existingUser.FirstName = request.FirstName;
            existingUser.LastName = request.FirstName;
            existingUser.Email = request.Email;

            return await _userRepository.UpdateUserAsync(existingUser, cancellationToken);
        }
    }
}
