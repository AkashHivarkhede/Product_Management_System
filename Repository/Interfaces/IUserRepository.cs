


public interface IUserRepository
{
    void Register(User user);

    User Login (string email ,  string password);

    User GetById (int id);  

    IEnumerable<User> GetAllUsers();

    void Update(User user);

    void Delete(int id);

    void UpdateUserRole(int userId, string roleName);
    void ToggleUserStatus(int userId);

}