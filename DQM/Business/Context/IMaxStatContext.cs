using DQM.Api.Models.Enum;
using DQM.Api.Models;

namespace DQM.Api.Business.Context
{
    public interface IMaxStatContext
    {
        Task<ChildMonster> GetMonsterMaxStatById(int id);
        Task<List<ChildMonster>> GetAllMonsters();
        Task<ChildMonster> GetMonsterMaxStatByName(string name, Parent parent, int size, string talent);
    }
}
