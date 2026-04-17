using MyMovieList.Business.Contracts;
using MyMovieList.Business.Exceptions;
using MyMovieList.Common.Entities;
using MyMovieList.Repository.Contracts;
using System;
using System.Linq;

namespace MyMovieList.Business.Services {
    public class UserService : IUserService {
        public readonly IUserRepository repository;

        public UserService(IUserRepository repository) => this.repository = repository;

        public User Authenticate(string userName, string password) {
            User current = (from u in repository.GetAll()
                           where u.UserName.Equals(userName, StringComparison.InvariantCultureIgnoreCase) && u.Password.Equals(password)
                           select u).FirstOrDefault();

            return current;
        }

        Guid IUserService.RegisterUser(User user) {
            User current = repository.GetAll().FirstOrDefault(u => u.UserName.Equals(user.UserName, StringComparison.InvariantCultureIgnoreCase));

            if (current == default)
                return repository.Insert(user);

            throw new AlreadyExistingUserException($"User with username {user.UserName} already exists");
        }
    }
}
