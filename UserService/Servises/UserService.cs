using UserService.Interfaces;
using UserService.Models;

namespace UserService.Servises
{
    public class UserService
    {

        private readonly IPasswordHasher _passwordHasher;
        private readonly IUserRepository _userRepository;
        private readonly IJwtProvider _jwtProvider;

        public UserService(IUserRepository userRepository, IPasswordHasher passwordHasher, IJwtProvider jwtProvider)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
            _jwtProvider = jwtProvider;

        }
        public async Task<User> Register(string userName, string email, string password)
        {
            var passwordHash = _passwordHasher.GenerateHash(password);

            var user = User.Create(Guid.NewGuid(), userName, email, passwordHash);

            await _userRepository.AddUserAsync(user);

            return user;
        }

        public async Task<string> Login(string email, string password)
        {
            var user = await _userRepository.GetUserByEmailAsync(email);


            var result = _passwordHasher.VerifyHash(password, user.PasswordHash); 
            if (result == false )
            {
                throw new Exception("Faild in loggin");
            }
            var token = _jwtProvider.GenerateToken(user);

            return token;
        }
    }
}
