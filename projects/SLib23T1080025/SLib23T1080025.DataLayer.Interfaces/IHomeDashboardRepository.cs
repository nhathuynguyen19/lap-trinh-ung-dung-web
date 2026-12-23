using System.Threading.Tasks;
using SLib23T1080025.Models.DTOs;

namespace SLib23T1080025.DataLayer.Interfaces
{
    public interface IHomeDashboardRepository
    {
        Task<HomeDashboardDTO> GetDashboardAsync();
    }
}
