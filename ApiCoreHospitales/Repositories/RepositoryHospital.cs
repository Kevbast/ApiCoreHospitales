using ApiCoreHospitales.Data;
using ApiCoreHospitales.Models;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace ApiCoreHospitales.Repositories
{
    public class RepositoryHospital
    {
        private HospitalContext context;
        public RepositoryHospital(HospitalContext context)
        {
            this.context = context;
        }

        public async Task<List<Hospital>> GetAllHospitalesAsync()
        {
            return await this.context.Hospitales.ToListAsync();
        }
        public async Task<Hospital> FindHospitalById(int hospitalcod)
        {
            return await this.context.Hospitales.FirstOrDefaultAsync(h=>h.IdHospital==hospitalcod);
        }


    }
}
