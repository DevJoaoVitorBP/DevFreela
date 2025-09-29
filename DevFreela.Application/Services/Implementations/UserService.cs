using DevFreela.Application.InputModels;
using DevFreela.Application.Services.Interfaces;
using DevFreela.Core.Entitites;
using DevFreela.Infraestructure.Persistence;

namespace DevFreela.Application.Services.Implementations
{
    public class UserService : IUserService
    {
        readonly private DevFreelaDBContext _dbContext;
        
        public UserService(DevFreelaDBContext dbContext)
        {
            _dbContext = dbContext;
        }

        public int Create(CreateUserInputModel inputModel)
        {
            User user = new User(inputModel.FullName, inputModel.Email, inputModel.BirthDate);
            _dbContext.Users.Add(user);
           // _dbContext.SaveChanges();

            return user.id;
        }
        public void Update(UpdateUserInputModel inputModel)
        {
            User? user = _dbContext.Users.SingleOrDefault(U => U.id == inputModel.Id);
            if(user is not null)
            {
                user.Update(inputModel.FullName, inputModel.Email, inputModel.BirthDate);
            }
            else{
                throw new InvalidOperationException("The user Id not found");
            }
        }
    }
}
