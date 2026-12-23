using System.Threading.Tasks;
using SLib23T1080025.DataLayer.Interfaces;
using SLib23T1080025.Models.DTOs;

namespace SLib23T1080025.BusinessLayer
{
    public class HomeDashboardService
    {
        private readonly IHomeDashboardRepository _repository;
        public HomeDashboardService(IHomeDashboardRepository repository) => _repository = repository;
        public Task<HomeDashboardDTO> GetDashboardAsync() => _repository.GetDashboardAsync();
    }
}
