using ForMidtermsExamination.Entities;
using ForMidtermsExamination.Interfaces;

namespace ForMidtermsExamination.Repositories
{
    public class InMemoryRepository : IGenresRepository
    {
        private List<Genres> _genresList;

        public InMemoryRepository()
        {
            _genresList = new List<Genres>
            {
                new Genres { Id = 1, Name = "Action" },
                new Genres { Id = 2, Name = "Comedy" }
            };
        }

        public List<Genres> GetAllGenres()
        {
            return _genresList;
        }

        public async Task<Genres?> GetGenreByIdAsync(int id)
        {
            await Task.Delay(TimeSpan.FromSeconds(1)); // Simulate async operation
            return _genresList.FirstOrDefault(g => g.Id == id);
        }

        public Genres? GetByName(string name)
        {
            return _genresList.FirstOrDefault(g => g.Name == name);
        }

        public bool Exists(string name)
        {
            return _genresList.Any(g => g.Name == name);
        }

        public void AddGenre(Genres genre)
        {
            genre.Id = _genresList.Any() ? _genresList.Max(g => g.Id) + 1 : 1;
            _genresList.Add(genre);
        }

    }
}
