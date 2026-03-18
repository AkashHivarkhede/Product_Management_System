

using Core;

public class UserRepository : IUserRepository
{

    private readonly ApplicationDbContext _context;

    public UserRepository(ApplicationDbContext Context)
    {
        _context = Context;
    }
    public void Register(User user)
    {
        _context.Users.Add(user);
        _context.SaveChanges();

        _context.UserRoles.Add(new UserRole
        {
            UserId = user.Id,
            RoleId = 2
        });
        _context.SaveChanges();
    }

    public User GetById(int id)
    {
        return (from u in _context.Users
                join ur in _context.UserRoles on u.Id equals ur.UserId
                join r in _context.Roles on ur.RoleId equals r.Id
                where u.Id == id
                select new User
                {
                    Id = u.Id,
                    Name = u.Name,
                    Email = u.Email,
                    RoleName = r.Name,
                    IsActive = u.IsActive
                }).FirstOrDefault();
    }

    public User Login(string email, string password)
    {
        var user = (from u in _context.Users
                    join ur in _context.UserRoles
                    on u.Id equals ur.UserId
                    join r in _context.Roles
                    on ur.RoleId equals r.Id
                    where u.Email == email && u.Password == password
                    select new User
                    {
                        Id = u.Id,
                        Name = u.Name,
                        Email = u.Email,
                        Password = u.Password,
                        Age = u.Age,
                        Gender = u.Gender,
                        DateOfBirth = u.DateOfBirth,
                        IsActive = u.IsActive,
                        RoleName = r.Name
                    }).FirstOrDefault();

        if (user == null)
        {
            return null;
        }
        return user;
    }


    public IEnumerable<User> GetAllUsers()
    {
        var users = (from u in _context.Users
                     join ur in _context.UserRoles
                     on u.Id equals ur.UserId
                     join r in _context.Roles
                     on ur.RoleId equals r.Id
                     select new User
                     {
                         Id = u.Id,
                         Name = u.Name,
                         Email = u.Email,
                         Password = u.Password,
                         Age = u.Age,
                         Gender = u.Gender,
                         DateOfBirth = u.DateOfBirth,
                         IsActive = u.IsActive,
                         RoleName = r.Name
                     }).ToList();

        return users;
    }

    public void UpdateUserRole(int userId, string roleName)
    {
        var role = _context.Roles.FirstOrDefault(r => r.Name == roleName);
        var userRole = _context.UserRoles.FirstOrDefault(ur => ur.UserId == userId);

        if (role != null && userRole != null)
        {
            userRole.RoleId = role.Id;
            _context.SaveChanges();
        }
    }
    public void ToggleUserStatus(int userId)
    {
        var user = _context.Users.Find(userId);
        if (user != null)
        {
            user.IsActive = !user.IsActive;
            _context.SaveChanges();
        }
    }

    public void Update(User user)
    {
        _context.Users.Add(user);
    }

    public void Delete(int id)
    {

        var user = _context.Users.Find(id);
        if (user != null)
        {
            var userRoles = _context.UserRoles.Where(ur => ur.UserId == id);
            _context.UserRoles.RemoveRange(userRoles);


            _context.Users.Remove(user);
            _context.SaveChanges();
        }
    }
}