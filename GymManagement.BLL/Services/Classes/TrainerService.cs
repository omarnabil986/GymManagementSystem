using GymManagement.BLL.Services.Interfaces;
using GymManagement.BLL.ViewModels.MemberViewModels;
using GymManagement.BLL.ViewModels.TrainerViewModels;
using GymManagement.DAL.Data.Models;
using GymManagement.DAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.BLL.Services.Classes
{
    public class TrainerService : ITrainerService
    {
        private readonly IGenericRepository<Trainer> _trainerRepository;

        public TrainerService(IGenericRepository<Trainer> trainerRepository)
        {
            _trainerRepository = trainerRepository;
        }

        public async Task<bool> CreateTrainerAsync(CreateTrainerViewModel model, CancellationToken ct)
        {
            // Check Email
            var emailExist = await _trainerRepository.AnyAsync(x => x.Email == model.Email, ct);
            // Check phone
            var phoneExist = await _trainerRepository.AnyAsync(x => x.Phone == model.Phone, ct);

            // Email or phone exist return false
            if (emailExist || phoneExist) return false;

            // Else return true add trainer
            var trainer = new Trainer()
            {
                Name = model.Name,
                Email = model.Email,
                Phone = model.Phone,
                Gender = model.Gender,
                DateOfBirth = model.DateOfBirth,
                Address = new Address()
                {
                    BuildingNumber = model.BuildingNumber,
                    City = model.City,
                    Street = model.Street,
                },
                Specialty = model.Specialty,
            };

            var result = await _trainerRepository.AddAsync(trainer);
            return result > 0;
        }

        public async Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(CancellationToken ct = default)
        {
            var trainers = await _trainerRepository.GetAllAsync(ct: ct);

            if (!trainers.Any()) return [];

            var trainersViewModel = trainers.Select(t => new TrainerViewModel()
            {
                Email = t.Email,
                Specialty = t.Specialty.ToString(),
                Id = t.Id,
                Name = t.Name,
                Phone = t.Phone,
            });

            return trainersViewModel;
        }
    }
}
