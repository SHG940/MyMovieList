using Microsoft.VisualStudio.TestTools.UnitTesting;
using MyMovieList.Common.Entities;
using MyMovieList.Repository.Contracts;
using MyMovieList.Repository.Repositories;

namespace MyMovieList.Repository.Test.Repositories {
    // It's monday and I have to send the project
    // But as below, that's the idea, even using Moq library but well...
    [TestClass]
    public class UserRepositoryTest {
        private static readonly IUserRepository repository = new UserRepository();

        [TestMethod]
        public void InsertTest() {
            repository.Insert(new User {
                UserName = "santiago.9405@gmail.com",
                Password = "aaaa"
            });
        }
    }
}
