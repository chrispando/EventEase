using Microsoft.AspNetCore.Components;
using static EventEase.Pages.Registration;

namespace EventEase.Services
{
    public class UserService
    {
        private readonly NavigationManager _nav;
        public List<UserModel> _users = new();

        public UserService(NavigationManager nav)
        {
            _nav = nav;
        }

        public List<UserModel> GetUsers()
        {
            return _users;
        }

        public void AddUser(UserModel newUser)
        {
            newUser.Id = GetNextId();
            _users.Add(newUser);
        }

        public void EditUser(int id)
        {
            _nav.NavigateTo($"/user/{id}");
        }

        public void DeleteUser(UserModel item)
        {
            _users.Remove(item);
        }

        private int GetNextId()
        {
            return _users.Count == 0 ? 1 : _users.Max(u => u.Id) + 1;
        }
    }
}
