using DQM.Api.Models;

namespace DQM.Api.Business.Repository
{
    public interface IMaxStatRepository
    {
        Task<ChildMonster> GetMonsterMaxStatById(int id);
        Task<List<ChildMonster>> GetAllMonsters();
        Task<ChildMonster> GetMonsterMaxStatByName(string name);
    }
}
