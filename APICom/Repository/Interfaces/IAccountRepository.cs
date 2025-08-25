

using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using APICom.Model;
namespace APICom.Repository.Interfaces
{
    public interface IAccountRepository
    {
        Task<bool> UpdateProfileAsync(Profile profile, string currentUserId);
    }
}