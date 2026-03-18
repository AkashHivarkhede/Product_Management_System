

public class UserServices : IUserService
{
    private readonly IUserRepository _userRepository;
    public UserServices(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }
    public void Register(User user)
    {
        _userRepository.Register(user);
    }
    public User GetById(int id)
    {
        return _userRepository.GetById(id);
    }
    public User Login(string email, string password)
    {
        return _userRepository.Login(email, password);
    }


    public IEnumerable<User> GetAllUsers()
    {
        return _userRepository.GetAllUsers();
    }


    public void UpdateUserRole(int userId, string roleName)
    {
        _userRepository.UpdateUserRole(userId, roleName);
    }
    public  void ToggleUserStatus(int userId)
    {
        _userRepository.ToggleUserStatus(userId);
    }

    public void Update(User user)
    {
        _userRepository.Update(user);
    }
    public void Delete(int id)
    {
        _userRepository.Delete(id);
    }
}