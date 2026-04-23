using Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
    public class JwtService
    {
        private readonly IJwtRepository _jwtRepository;

        public JwtService(IJwtRepository jwtRepository)
        {
            _jwtRepository = jwtRepository;
        }

        public string Handle(string usuario, string password)
        {
            return _jwtRepository.GenerarToken(usuario, "admin");
        }
    }
}
