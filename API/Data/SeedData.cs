using Application.Abstract;
using Domain.Models;
using Infrastructure.Repositories;

namespace API.Data
{
    public static class SeedData
    {
        public static void Initialize(IConferenceRepository repo)
        {
            if (repo.GetRooms().Any()) return;

            var projector = new RoomService { Id = Guid.NewGuid(), Name = "Проєктор", Price = 500M };
            var wifi = new RoomService { Id = Guid.NewGuid(), Name = "Wi-Fi", Price = 300M };
            var sound = new RoomService { Id = Guid.NewGuid(), Name = "Звук", Price = 700M };

            var roomA = new Room
            {
                Id = Guid.NewGuid(),
                Name = "Зал A",
                Capacity = 50,
                HourlyRate = 2000M,
                Services = new List<RoomService> { projector, wifi }
            };

            var roomB = new Room
            {
                Id = Guid.NewGuid(),
                Name = "Зal B",
                Capacity = 100,
                HourlyRate = 3500M,
                Services = new List<RoomService> { projector, wifi, sound }
            };

            var roomC = new Room
            {
                Id = Guid.NewGuid(),
                Name = "Зал C",
                Capacity = 30,
                HourlyRate = 1500M,
                Services = new List<RoomService> { wifi }
            };

            repo.AddService(projector);
            repo.AddService(wifi);
            repo.AddService(sound);

            repo.AddRoom(roomA);
            repo.AddRoom(roomB);
            repo.AddRoom(roomC);
        }
    }
}
