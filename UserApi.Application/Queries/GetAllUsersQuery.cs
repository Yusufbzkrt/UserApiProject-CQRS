using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserApi.Domain.Entities;

namespace UserApi.Application.Queries
{
    public class GetAllUsersQuery : IRequest<List<User>>
    {
    }
}
